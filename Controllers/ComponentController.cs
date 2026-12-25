using InventoryProduction.DbContext;
using InventoryProduction.Models;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Dapper;
using Microsoft.Data.SqlClient;

namespace InventoryProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ComponentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("mpns")]
        public async Task<ActionResult<IEnumerable<ComponentMPN>>> GetAllMPNs()
        {
            return await _context.ComponentMPNs.Include(m => m.Component).ToListAsync();
        }
        [HttpGet("racks")]
        public async Task<ActionResult<IEnumerable<Rack>>> GetAllRacks()
        {
            return await _context.Racks.ToListAsync();
        }
        [HttpGet("search/name")]
        public async Task<IActionResult> SearchComponentNames(string term)
        {
            var query = _context.Components.AsQueryable();

            if (!string.IsNullOrEmpty(term))
            {
                string normalizedTerm = term.ToLower();
                query = query.Where(c => c.ComponentName.ToLower().Contains(normalizedTerm));
            }
            else
            {
                query = query.OrderBy(c => c.ComponentName).Take(100);
            }

            var results = await query.Select(c => new
            {
                id = c.ComponentID,
                text = c.ComponentName,
                description = c.Description
            }).ToListAsync();

            return Ok(new { results = results });
        }
        [HttpGet("mpnbycomponent")]
        public async Task<IActionResult> GetMpnsByComponentId(int componentId, [FromQuery] string? term)
        {
            var query = _context.ComponentMPNs
                .Where(m => m.ComponentID == componentId)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(term))
            {
                string normalizedTerm = term.ToLower().Trim();
                query = query.Where(m => m.MPN.ToLower().Contains(normalizedTerm) ||
                                         m.ManufacturerCode.ToLower().Contains(normalizedTerm));
            }
            var mpnResults = await query
                .Select(m => new
                {
                    id = m.MPNID,
                    text = m.MPN,
                    componentID = m.ComponentID,
                    manufacturerCode = m.ManufacturerCode,
                })
                .OrderBy(m => m.text)
                .Take(50)
                .ToListAsync();
            return Ok(new { results = mpnResults });
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterComponent([FromBody] ComponentRegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ComponentName) ||
                string.IsNullOrWhiteSpace(request.MPN) ||
                string.IsNullOrWhiteSpace(request.ManufacturerCode))
            {
                return BadRequest(new { message = "Component Name, Manufacturer Code, and MPN must be provided." });
            }
            var existingComponent = await _context.Components
                .FirstOrDefaultAsync(c => c.ComponentName.ToLower() == request.ComponentName.ToLower());
            if (existingComponent == null)
            {
                existingComponent = new Component
                {
                    ComponentName = request.ComponentName,
                    Description = request.Description ?? "N/A"
                };
                _context.Components.Add(existingComponent);
                await _context.SaveChangesAsync();
            }
            var existingMPNForThisComponent = await _context.ComponentMPNs
                .AnyAsync(m => m.ComponentID == existingComponent.ComponentID &&
                                m.MPN.ToLower() == request.MPN.ToLower());

            if (existingMPNForThisComponent)
            {
                return Conflict(new { message = $"MPN '{request.MPN}' is already registered for this Component ('{existingComponent.ComponentName}')." });
            }
            var newMPN = new ComponentMPN
            {
                ComponentID = existingComponent.ComponentID,
                ManufacturerCode = request.ManufacturerCode,
                MPN = request.MPN,
            };

            _context.ComponentMPNs.Add(newMPN);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Component '{existingComponent.ComponentName}' successfully registered. MPN: '{newMPN.MPN}', Manufacturer: '{newMPN.ManufacturerCode}'.",
                componentID = existingComponent.ComponentID,
                manufacturerCode = newMPN.ManufacturerCode,
                mpnID = newMPN.MPNID
            });
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Component>>> GetComponents()
        {
            return await _context.Components.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Component>> GetComponent(int id)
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

            return component;
        }
        [HttpPost]
        public async Task<ActionResult<Component>> PostComponent(Component component)
        {
            _context.Components.Add(component);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetComponent), new { id = component.ComponentID }, component);
        }
        [HttpGet("search/all")]
        public async Task<IActionResult> SearchComponentsAndMPNs([FromQuery] string? projectModel, [FromQuery] string? term)
        {
            string normalizedTerm = string.IsNullOrEmpty(term) ? "" : term.ToLower().Trim();
            string normalizedProjectModel = string.IsNullOrEmpty(projectModel) ? "" : projectModel.ToLower().Trim();

            if (string.IsNullOrEmpty(normalizedTerm) && string.IsNullOrEmpty(normalizedProjectModel))
            {
                return Ok(new { results = new List<object>(), message = "Please enter search criteria." });
            }

            var query = _context.Components
                .Include(c => c.ComponentMPNs)
                    .ThenInclude(mpn => mpn.Locations)
                        .ThenInclude(clmpn => clmpn.Rack)
                .Include(c => c.ProjectComponents)
                    .ThenInclude(pc => pc.Project)
                .AsQueryable();
            if (!string.IsNullOrEmpty(normalizedProjectModel))
            {
                var project = await _context.Projects
                    .Where(p => EF.Functions.Like(p.ProjectModel.ToLower().Trim(), normalizedProjectModel))
                    .FirstOrDefaultAsync();

                if (project == null)
                {
                    return Ok(new { results = new List<object>(), message = $"Project Model '{projectModel}' not found." });
                }

                var componentIdsInProject = await _context.ProjectComponents
                    .Where(pc => pc.ProjectID == project.ProjectID)
                    .Select(pc => pc.ComponentID)
                    .ToListAsync();

                if (!componentIdsInProject.Any())
                {
                    return Ok(new { results = new List<object>(), message = $"No components registered in Project Model '{projectModel}'." });
                }

                query = query.Where(c => componentIdsInProject.Contains(c.ComponentID));
            }
            if (!string.IsNullOrEmpty(normalizedTerm))
            {
                query = query.Where(c =>
                    (c.ComponentName != null && c.ComponentName.Trim().ToLower().Contains(normalizedTerm)) ||
                    c.ComponentMPNs.Any(m =>
                        m.MPN != null &&
                        m.MPN.Trim().ToLower().Contains(normalizedTerm)
                    )
                );
            }
            var components = await query
            .OrderBy(c => c.ComponentName)
            .Take(50)
            .ToListAsync();

            var results = components
                .SelectMany(c =>
                {
                    var mpnList = c.ComponentMPNs != null && c.ComponentMPNs.Any()
                        ? c.ComponentMPNs
                        : new List<ComponentMPN> { new ComponentMPN { MPN = "MPN_DEFAULT", ManufacturerCode = "N/A", Locations = new List<ComponentMPNLocation>() } };
                    return mpnList.Select(mpnEntry =>
                    {
                        var currentStock = mpnEntry.Locations?.Sum(l => (int?)l.Quantity) ?? 0;
                        var locationStrings = new List<string>();

                        if (mpnEntry.Locations != null)
                        {
                            var activeLocations = mpnEntry.Locations
                                .Where(clmpn => clmpn.Quantity > 0 && clmpn.Rack != null)
                                .ToList();

                            foreach (var clmpn in activeLocations)
                            {
                                var line = clmpn.Rack.Line?.Trim() ?? "NA";
                                var rackNum = clmpn.Rack.RackNumber?.Trim() ?? "NA";
                                var slotNum = clmpn.Rack.SlotNumber?.Trim() ?? "NA";
                                var locationText = $"{line}-{rackNum}-{slotNum}";

                                string finalLocationString;
                                if (line == "NA" && rackNum == "NA" && slotNum == "NA")
                                {
                                    finalLocationString = $"INCONSISTENT RACK DATA (Qty: {clmpn.Quantity})";
                                }
                                else
                                {
                                    finalLocationString = locationText;
                                }

                                if (!string.IsNullOrWhiteSpace(finalLocationString))
                                {
                                    locationStrings.Add(finalLocationString);
                                }
                            }
                        }
                        string finalStorageLocation = locationStrings.Any() ? string.Join("; ", locationStrings) : "N/A";

                        var projectModels = c.ProjectComponents
                            .Where(pc => pc.Project != null)
                            .Select(pc => pc.Project.ProjectModel.Trim())
                            .Distinct()
                            .ToList();
                        var projectModelList = projectModels.Any() ? string.Join("; ", projectModels) : "N/A";

                        return (object)new
                        {
                            ComponentName = c.ComponentName?.Trim() ?? "N/A",
                            Description = c.Description?.Trim() ?? "N/A",
                            ManufacturerCode = mpnEntry.ManufacturerCode?.Trim() ?? "N/A",
                            MPN = mpnEntry.MPN?.Trim() ?? "N/A",
                            Remarks = mpnEntry.Remarks?.Trim() ?? "N/A",
                            CurrentQty = currentStock,

                            StorageLocation = finalStorageLocation,
                            ProjectModelList = projectModelList
                        };
                    });
                })
                .ToList();

            return Ok(new { results = results });
        }
        [HttpPut("location/update-qty")]
        public async Task<IActionResult> UpdateComponentQuantity([FromBody] UpdateComponentMPNLocationQuantityRequest request)
        {
            if (request.NewQuantity < 0)
            {
                return BadRequest(new { message = "New Quantity cannot be less than 0." });
            }

            var location = await _context.ComponentMPNLocation
                .Include(clmpn => clmpn.ComponentMPN)
                    .ThenInclude(mpn => mpn.Component)
                .Include(clmpn => clmpn.Rack)
                .FirstOrDefaultAsync(clmpn => clmpn.ComponentMPNLocationID == request.ComponentLocationID);

            if (location == null)
            {
                return NotFound(new { message = $"Component Location with ID {request.ComponentLocationID} not found." });
            }

            var oldQuantity = location.Quantity;
            if (oldQuantity != request.NewQuantity)
            {
                location.Quantity = request.NewQuantity;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return StatusCode(500, new { message = "Concurrency error while saving Quantity changes." });
                }
            }

            var componentName = location.ComponentMPN.Component.ComponentName;
            var mpnName = location.ComponentMPN.MPN;
            var locationText = $"{location.Rack.Line}-{location.Rack.RackNumber}-{location.Rack.SlotNumber}";

            return Ok(new
            {
                message = $"Quantity for '{componentName}' (MPN: {mpnName}) at location '{locationText}' successfully changed from {oldQuantity} to {location.Quantity}.",
                componentLocationID = location.ComponentMPNLocationID,
                newQuantity = location.Quantity
            });
        }

        [HttpDelete("location/delete-qty/{id}")]
        public async Task<IActionResult> DeleteComponentQuantity(int id)
        {
            var location = await _context.ComponentMPNLocation
                .Include(clmpn => clmpn.ComponentMPN)
                    .ThenInclude(mpn => mpn.Component)
                .Include(clmpn => clmpn.Rack)
                .FirstOrDefaultAsync(clmpn => clmpn.ComponentMPNLocationID == id);

            if (location == null)
            {
                return NotFound(new { message = $"Component Location with ID {id} not found." });
            }
            var componentName = location.ComponentMPN.Component.ComponentName;
            var mpnName = location.ComponentMPN.MPN;
            var locationText = $"{location.Rack.Line}-{location.Rack.RackNumber}-{location.Rack.SlotNumber}";
            var oldQuantity = location.Quantity;

            if (oldQuantity > 0)
            {
                _context.ComponentMPNLocation.Remove(location);
            }
            else
            {
                return Ok(new { message = $"Component location ID {id} already has a quantity of 0 or none. No action required." });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Quantity for '{componentName}' (MPN: {mpnName}) at location '{locationText}' successfully reset/deleted. Old Quantity: {oldQuantity}.",
                componentLocationID = id,
                newQuantity = 0
            });
        }
        [HttpGet("search/rack")]
        public async Task<IActionResult> SearchByRack(string rackLocation)
        {
            if (string.IsNullOrWhiteSpace(rackLocation))
            {
                return BadRequest(new { message = "Rack Location must be provided for Rack search." });
            }
            Rack rack = null;
            string cleanLocationText = rackLocation.Trim();
            int? potentialRackId = null;
            var idPart = cleanLocationText.Split('|').FirstOrDefault(p => p.StartsWith("RackID:"));
            if (idPart != null)
            {
                if (int.TryParse(idPart.Split(':')[1].Trim(), out int id))
                {
                    potentialRackId = id;
                }
            }

            if (potentialRackId.HasValue)
            {
                rack = await _context.Racks.FirstOrDefaultAsync(r => r.RackID == potentialRackId.Value);
            }
            if (rack == null)
            {
                var parts = cleanLocationText.Split('-');
                if (parts.Length == 3)
                {
                    string line = parts[0].Trim();
                    string rackNumber = parts[1].Trim();
                    string slotNumber = parts[2].Trim();

                    rack = await _context.Racks
                        .FirstOrDefaultAsync(r =>
                            r.Line.ToLower() == line.ToLower() &&
                            r.RackNumber.ToLower() == rackNumber.ToLower() &&
                            r.SlotNumber.ToLower() == slotNumber.ToLower());
                }
            }
            if (rack == null)
            {
                return Ok(new
                {
                    results = new List<object>(),
                    message = $"Rack Location '{cleanLocationText}' not found or QR Code format is invalid.",
                    rackId = (int?)null
                });
            }
            var mpnsInRack = await _context.ComponentMPNLocation
                .Where(clmpn => clmpn.RackID == rack.RackID && clmpn.Quantity > 0)
                .Include(clmpn => clmpn.ComponentMPN)
                    .ThenInclude(mpn => mpn.Component)
                .Select(clmpn => new
                {
                    ComponentMPNID = clmpn.MPNID,
                    ComponentName = clmpn.ComponentMPN.Component.ComponentName.Trim(),
                    MPN = clmpn.ComponentMPN.MPN.Trim(),
                    Quantity = clmpn.Quantity,
                    RackLocation = $"{rack.Line.Trim()}-{rack.RackNumber.Trim()}-{rack.SlotNumber.Trim()}",
                    ComponentID = clmpn.ComponentMPN.ComponentID,
                    MPNLocationID = clmpn.ComponentMPNLocationID
                })
                .ToListAsync();

            var results = mpnsInRack.Select(item => new
            {
                item.ComponentName,
                item.MPN,
                item.Quantity,
                item.RackLocation,
                item.ComponentMPNID
            })
            .ToList();

            if (!results.Any())
            {
                return Ok(new
                {
                    results = results,
                    message = $"No MPNs/Components are currently stocked in Rack '{rackLocation}'.",
                    rackId = rack.RackID
                });
            }

            return Ok(new
            {
                results = results,
                message = $"Found {results.Count} MPNs/Components in Rack {rackLocation}.",
                rackId = rack.RackID
            });
        }
        [HttpGet("rack/history/{rackId}")]
        public async Task<IActionResult> GetRackTransactionHistory(int rackId, int limit = 100)
        {
            var transactions = await _context.Transactions
                .Where(t => t.RackID == rackId)
                .OrderByDescending(t => t.TransactionDate)
                .Take(limit)
                .Include(t => t.ComponentMPN)
                    .ThenInclude(mpn => mpn.Component)
                .Include(t => t.Rack)
                .Include(t => t.Project)
                .Include(t => t.User)
                .Select(t => new
                {
                    t.TransactionID,
                    t.TransactionDate,
                    t.TransactionType,
                    t.Quantity,
                    MPN = t.ComponentMPN.MPN,
                    ComponentName = t.ComponentMPN.Component.ComponentName,
                    ProjectModel = t.Project != null ? t.Project.ProjectModel : "N/A (IN)",
                    RackLocation = $"{t.Rack.Line}-{t.Rack.RackNumber}-{t.Rack.SlotNumber}",
                    User = t.User.FullName
                })
                .ToListAsync();

            if (!transactions.Any())
            {
                return NotFound(new { message = $"No transaction history found for Rack ID {rackId}." });
            }

            return Ok(new
            {
                results = transactions,
                message = $"Found {transactions.Count} latest transactions for Rack ID {rackId}."
            });
        }
        [HttpPost("upload-excel")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File tidak ditemukan atau kosong." });

            int processedRows = 0;
            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheets.First();
                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1);
                        using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                        {
                            await connection.OpenAsync();
                            using (var dbTransaction = connection.BeginTransaction())
                            {
                                try
                                {
                                    foreach (var row in rows)
                                    {
                                        var data = new
                                        {
                                            ProjectModel = row.Cell(1).GetValue<string>()?.Trim() ?? "",
                                            ProjectDesc = row.Cell(2).GetValue<string>()?.Trim() ?? "N/A",
                                            CompName = row.Cell(3).GetValue<string>()?.Trim() ?? "",
                                            CompDesc = row.Cell(4).GetValue<string>()?.Trim() ?? "N/A",
                                            MfgCode = row.Cell(5).GetValue<string>()?.Trim() ?? "N/A",
                                            MPN = row.Cell(6).GetValue<string>()?.Trim() ?? "",
                                            MinQty = int.TryParse(row.Cell(7).GetValue<string>(), out int q) ? q : 0
                                        };

                                        if (string.IsNullOrEmpty(data.ProjectModel) || string.IsNullOrEmpty(data.CompName))
                                            continue;
                                        string sqlProject = @"
                                    IF NOT EXISTS (SELECT 1 FROM Projects WHERE ProjectModel = @ProjectModel)
                                        INSERT INTO Projects (ProjectModel, Description, CreatedDate)
                                        VALUES (@ProjectModel, @ProjectDesc, GETDATE());
                                    SELECT ProjectID FROM Projects WHERE ProjectModel = @ProjectModel;";

                                        int projectId = await connection.QuerySingleAsync<int>(sqlProject, data, dbTransaction);
                                        string sqlComponent = @"
                                    IF NOT EXISTS (SELECT 1 FROM Components WHERE ComponentName = @CompName)
                                        INSERT INTO Components (ComponentName, Description)
                                        VALUES (@CompName, @CompDesc);
                                    SELECT ComponentID FROM Components WHERE ComponentName = @CompName;";

                                        int componentId = await connection.QuerySingleAsync<int>(sqlComponent, data, dbTransaction);
                                        string sqlMPN = @"
                                    IF NOT EXISTS (SELECT 1 FROM ComponentMPNs WHERE ComponentID = @ComponentID AND ManufacturerCode = @MfgCode)
                                        INSERT INTO ComponentMPNs (ComponentID, MPN, ManufacturerCode, Remarks)
                                        VALUES (@ComponentID, @MPN, @MfgCode, 'Imported via Dapper');
                                    ELSE
                                        UPDATE ComponentMPNs SET MPN = @MPN WHERE ComponentID = @ComponentID AND ManufacturerCode = @MfgCode;";

                                        await connection.ExecuteAsync(sqlMPN, new { ComponentID = componentId, data.MPN, data.MfgCode }, dbTransaction);
                                        string sqlBOM = @"
                                    IF NOT EXISTS (SELECT 1 FROM ProjectComponent WHERE ProjectID = @ProjectID AND ComponentID = @ComponentID)
                                        INSERT INTO ProjectComponent (ProjectID, ComponentID, MinimumQty)
                                        VALUES (@ProjectID, @ComponentID, @MinQty);
                                    ELSE
                                        UPDATE ProjectComponent SET MinimumQty = @MinQty
                                        WHERE ProjectID = @ProjectID AND ComponentID = @ComponentID;";

                                        await connection.ExecuteAsync(sqlBOM, new { ProjectID = projectId, ComponentID = componentId, data.MinQty }, dbTransaction);

                                        processedRows++;
                                    }

                                    dbTransaction.Commit();
                                }
                                catch (Exception ex)
                                {
                                    dbTransaction.Rollback();
                                    return BadRequest(new { message = $"Error pada baris {processedRows + 2}: {ex.Message}" });
                                }
                            }
                        }
                    }
                }
                return Ok(new { message = $"Sukses! {processedRows} baris data berhasil diproses." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Gagal memproses file: " + ex.Message });
            }
        }
        [HttpGet("search/all/fast")]
        public async Task<IActionResult> SearchComponentsFast([FromQuery] string? projectModel, [FromQuery] string? term)
        {
            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                string sql = @"
            SELECT
                C.ComponentName, C.Description,
                M.ManufacturerCode, M.MPN, M.Remarks,
                ISNULL(L.Quantity, 0) as Quantity,
                R.Line, R.RackNumber, R.SlotNumber,
                P.ProjectModel
            FROM Components C
            LEFT JOIN ComponentMPNs M ON C.ComponentID = M.ComponentID
            LEFT JOIN ComponentMPNLocation L ON M.MPNID = L.MPNID
            LEFT JOIN Racks R ON L.RackID = R.RackID
            LEFT JOIN ProjectComponent PC ON C.ComponentID = PC.ComponentID
            LEFT JOIN Projects P ON PC.ProjectID = P.ProjectID
            WHERE 1=1";

                var parameters = new DynamicParameters();

                if (!string.IsNullOrEmpty(projectModel))
                {
                    sql += " AND P.ProjectModel LIKE @projectModel";
                    parameters.Add("projectModel", $"%{projectModel}%");
                }

                if (!string.IsNullOrEmpty(term))
                {
                    sql += " AND (C.ComponentName LIKE @term OR M.MPN LIKE @term)";
                    parameters.Add("term", $"%{term}%");
                }
                var rawData = await connection.QueryAsync<dynamic>(sql, parameters);
                var results = rawData.GroupBy(x => new { x.ComponentName, x.MPN })
                    .Select(g => new {
                        ComponentName = g.Key.ComponentName,
                        MPN = g.Key.MPN,
                        Description = g.First().Description,
                        ManufacturerCode = g.First().ManufacturerCode,
                        CurrentQty = g.Sum(x => (int)x.Quantity),
                        StorageLocation = string.Join("; ", g.Where(x => x.Line != null)
                                                    .Select(x => $"{x.Line}-{x.RackNumber}-{x.SlotNumber}")
                                                    .Distinct()),
                        ProjectModelList = string.Join("; ", g.Where(x => x.ProjectModel != null)
                                                      .Select(x => (string)x.ProjectModel)
                                                      .Distinct())
                    }).ToList();

                return Ok(new { results });
            }
        }
    }

}
