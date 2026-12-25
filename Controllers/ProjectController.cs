using InventoryProduction.DbContext;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

[Route("api/[controller]")]
[ApiController]
public class ProjectController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProjectController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet("search")]
    public async Task<IActionResult> SearchProjects(string? term, int max = 20)
    {
        var query = _context.Projects.AsQueryable();

        if (!string.IsNullOrEmpty(term))
        {
            string normalizedTerm = term!.ToLower();
            query = query.Where(p =>
                p.ProjectModel.ToLower().Contains(normalizedTerm) ||
                p.Description.ToLower().Contains(normalizedTerm));
        }

        var results = await query
            .OrderBy(p => p.ProjectModel)
            .Take(max)
            .Select(p => new
            {
                id = p.ProjectModel.Trim(),
                text = p.ProjectModel.Trim(),
                projectModel = p.ProjectModel.Trim()
            })
            .ToListAsync();

        return Ok(new { results = results });
    }
    [HttpPost("simulation")]
    public async Task<IActionResult> Simulation([FromBody] SimulationRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        string normalizedProjectModel = request.ProjectModel.ToLower().Trim();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.ProjectModel.ToLower().Trim() == normalizedProjectModel);

        if (project == null)
        {
            return NotFound(new { message = $"Project Model '{request.ProjectModel}' not found." });
        }
        var bom = await _context.ProjectComponents
            .Where(pc => pc.ProjectID == project.ProjectID)
            .Include(pc => pc.Component)
                .ThenInclude(c => c.ComponentMPNs)
            .Select(pc => new
            {
                pc.ComponentID,
                pc.MinimumQty,
                ComponentName = pc.Component.ComponentName,
                ComponentMPNs = pc.Component.ComponentMPNs
            })
            .ToListAsync();

        if (!bom.Any())
        {
            return Ok(new SimulationResultDTO
            {
                ProjectModel = request.ProjectModel,
                BuildQuantity = request.BuildQuantity,
                IsBuildable = true,
                Message = "This Project's BOM is empty. Assumed to be buildable.",
                Components = new List<ComponentSimulationDetail>()
            });
        }
        var componentIds = bom.Select(b => b.ComponentID).Distinct().ToList();
        var mpnIds = await _context.ComponentMPNs
            .Where(mpn => componentIds.Contains(mpn.ComponentID))
            .Select(mpn => mpn.MPNID)
            .ToListAsync();
        var currentStocks = await _context.ComponentMPNLocation
            .Where(clmpn => mpnIds.Contains(clmpn.MPNID))
            .Include(clmpn => clmpn.ComponentMPN)
            .GroupBy(clmpn => clmpn.ComponentMPN.ComponentID)
            .Select(g => new
            {
                ComponentID = g.Key,
                TotalStock = g.Sum(clmpn => (int?)clmpn.Quantity) ?? 0
            })
            .ToDictionaryAsync(x => x.ComponentID, x => x.TotalStock);
        var simulationDetails = new List<ComponentSimulationDetail>();
        bool isBuildable = true;

        foreach (var bomItem in bom)
        {
            int requiredQtyTotal = bomItem.MinimumQty * request.BuildQuantity;
            int currentStock = currentStocks.GetValueOrDefault(bomItem.ComponentID, 0);
            int remainingQty = currentStock - requiredQtyTotal;
            bool isSufficient = remainingQty >= 0;

            if (!isSufficient)
            {
                isBuildable = false;
            }

            var primaryMpn = bomItem.ComponentMPNs.OrderBy(m => m.MPNID).FirstOrDefault()?.MPN?.Trim() ?? "N/A";

            simulationDetails.Add(new ComponentSimulationDetail
            {
                ComponentName = bomItem.ComponentName,
                MPN = primaryMpn,
                MinimumQtyPerUnit = bomItem.MinimumQty,
                RequiredQtyTotal = requiredQtyTotal,
                CurrentStockTotal = currentStock,
                RemainingQty = remainingQty,
                IsSufficient = isSufficient
            });
        }
        string message = isBuildable
            ? $"SUCCESS! Stock is sufficient to produce {request.BuildQuantity} units of Project Model '{request.ProjectModel}'."
            : $"FAILED! Stock is NOT sufficient to produce {request.BuildQuantity} units of Project Model '{request.ProjectModel}'.";

        var result = new SimulationResultDTO
        {
            ProjectModel = request.ProjectModel,
            BuildQuantity = request.BuildQuantity,
            IsBuildable = isBuildable,
            Message = message,
            Components = simulationDetails.OrderBy(d => d.IsSufficient).ThenBy(d => d.ComponentName).ToList()
        };

        return Ok(result);
    }
}
