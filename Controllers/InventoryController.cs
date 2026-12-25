using InventoryProduction.DbContext;
using InventoryProduction.Models;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System;

namespace InventoryProduction.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InventoryController> _logger;

        public InventoryController(ApplicationDbContext context, ILogger<InventoryController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var projectComponents = await _context.ProjectComponents
                    .Include(pc => pc.Project)
                    .Include(pc => pc.Component)
                        .ThenInclude(c => c.ComponentMPNs)
                    .ToListAsync();
                var allMpnLocations = await _context.ComponentMPNLocation
                    .Include(clmpn => clmpn.Rack)
                    .Include(clmpn => clmpn.ComponentMPN)
                    .ToListAsync();

                var projectData = projectComponents
                    .GroupBy(pc => pc.Project.ProjectModel)
                    .Select(g => new ProjectModelSummary
                    {
                        ProjectModel = g.Key,
                        TotalComponentsUsed = allMpnLocations.Sum(clmpn => (int?)clmpn.Quantity) ?? 0,

                        Components = g.SelectMany(pc => pc.Component.ComponentMPNs)
                            .GroupBy(mpn => mpn.MPNID)
                            .Select(mpnGroup =>
                            {
                                var mpnEntry = mpnGroup.First();
                                var component = mpnEntry.Component;
                                var currentStock = allMpnLocations
                                    .Where(clmpn => clmpn.MPNID == mpnEntry.MPNID)
                                    .Sum(clmpn => (int?)clmpn.Quantity) ?? 0;
                                var locations = allMpnLocations
                                    .Where(clmpn => clmpn.MPNID == mpnEntry.MPNID && clmpn.Quantity > 0 && clmpn.Rack != null)
                                    .Select(clmpn => $"{clmpn.Rack.Line}-{clmpn.Rack.RackNumber}-{clmpn.Rack.SlotNumber}")
                                    .ToList();

                                return new ComponentMPNDetailDTO
                                {
                                    ComponentID = component.ComponentID,
                                    ComponentName = component.ComponentName,
                                    Description = component.Description,
                                    ManufacturerCode = mpnEntry.ManufacturerCode ?? "N/A",
                                    MPNNumber = mpnEntry.MPN,
                                    Remarks = mpnEntry.Remarks ?? "N/A",
                                    TotalQuantityUsed = currentStock,
                                    StorageLocation = locations.Any() ? string.Join("; ", locations) : "N/A"
                                };
                            })
                            .OrderBy(c => c.ComponentName)
                            .ThenBy(c => c.MPNNumber)
                            .ToList()
                    })
                    .OrderBy(p => p.ProjectModel)
                    .ToList();

                _logger.LogInformation("Successfully retrieved {Count} Project Model summaries for Index view.", projectData.Count);
                return View(projectData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Project Model data for Index view.");
                return View(new List<ProjectModelSummary>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var component = await _context.Components
                .Include(c => c.ComponentMPNs)
                    .ThenInclude(mpn => mpn.Locations)
                        .ThenInclude(clmpn => clmpn.Rack)
                .FirstOrDefaultAsync(c => c.ComponentID == id);

            if (component == null)
            {
                return NotFound();
            }
            return View(component);
        }

        public IActionResult RecordIn()
        {
            return View();
        }
        public IActionResult RecordOut()
        {
            return View();
        }
        public IActionResult Upload()
        {
            return View();
        }
    }
}
