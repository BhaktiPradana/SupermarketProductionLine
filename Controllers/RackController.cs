using InventoryProduction.DbContext;
using InventoryProduction.Models;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace InventoryProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RackController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rack>>> GetRacks()
        {
            return await _context.Racks.OrderBy(r => r.Line).ThenBy(r => r.RackNumber).ThenBy(r => r.SlotNumber).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Rack>> GetRack(int id)
        {
            var rack = await _context.Racks
                .Include(r => r.ComponentMPNLocations)
                    .ThenInclude(clmpn => clmpn.ComponentMPN)
                        .ThenInclude(mpn => mpn.Component)
                .FirstOrDefaultAsync(r => r.RackID == id);

            if (rack == null)
            {
                return NotFound();
            }
            return rack;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddRack([FromBody] Rack newRack)
        {
            if (string.IsNullOrWhiteSpace(newRack.Line) ||
                string.IsNullOrWhiteSpace(newRack.RackNumber) ||
                string.IsNullOrWhiteSpace(newRack.SlotNumber))
            {
                return BadRequest(new { message = "Line, Rack Number, and Slot Number must be provided." });
            }

            var existingRack = await _context.Racks.FirstOrDefaultAsync(r =>
                r.Line.ToLower() == newRack.Line.ToLower() &&
                r.RackNumber.ToLower() == newRack.RackNumber.ToLower() &&
                r.SlotNumber.ToLower() == newRack.SlotNumber.ToLower());

            if (existingRack != null)
            {
                return Conflict(new { message = $"Location {newRack.Line}-{newRack.RackNumber}-{newRack.SlotNumber} is already registered." });
            }

            _context.Racks.Add(newRack);
            await _context.SaveChangesAsync();

            return Created($"/api/Rack/{newRack.RackID}", new
            {
                message = $"Location {newRack.Line}-{newRack.RackNumber}-{newRack.SlotNumber} successfully added.",
                rackID = newRack.RackID,
                line = newRack.Line,
                rackNumber = newRack.RackNumber,
                slotNumber = newRack.SlotNumber,
                locationText = $"{newRack.Line}-{newRack.RackNumber}-{newRack.SlotNumber}"
            });
        }
        [HttpPut("edit/{id}")]
        public async Task<IActionResult> UpdateRack(int id, [FromBody] Rack updatedRack)
        {
            if (id != updatedRack.RackID)
            {
                return BadRequest(new { message = "Rack ID in the URL does not match the request body." });
            }

            var rackToUpdate = await _context.Racks.FindAsync(id);

            if (rackToUpdate == null)
            {
                return NotFound(new { message = $"Rack with ID {id} not found." });
            }

            if (string.IsNullOrWhiteSpace(updatedRack.Line) ||
                string.IsNullOrWhiteSpace(updatedRack.RackNumber) ||
                string.IsNullOrWhiteSpace(updatedRack.SlotNumber))
            {
                return BadRequest(new { message = "Line, Rack Number, and Slot Number must be provided." });
            }
            var existingRack = await _context.Racks.FirstOrDefaultAsync(r =>
                r.RackID != id &&
                r.Line.ToLower() == updatedRack.Line.ToLower() &&
                r.RackNumber.ToLower() == updatedRack.RackNumber.ToLower() &&
                r.SlotNumber.ToLower() == updatedRack.SlotNumber.ToLower());

            if (existingRack != null)
            {
                return Conflict(new { message = $"Location {updatedRack.Line}-{updatedRack.RackNumber}-{updatedRack.SlotNumber} is already registered in another Rack." });
            }
            rackToUpdate.Line = updatedRack.Line.Trim();
            rackToUpdate.RackNumber = updatedRack.RackNumber.Trim();
            rackToUpdate.SlotNumber = updatedRack.SlotNumber.Trim();

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = $"Rack location ID {id} successfully updated to {rackToUpdate.Line}-{rackToUpdate.RackNumber}-{rackToUpdate.SlotNumber}.",
                    rackID = rackToUpdate.RackID,
                    locationText = $"{rackToUpdate.Line}-{rackToUpdate.RackNumber}-{rackToUpdate.SlotNumber}"
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Racks.Any(e => e.RackID == id))
                {
                    return NotFound(new { message = $"Rack with ID {id} not found when attempting update." });
                }
                else
                {
                    throw;
                }
            }
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRack(int id)
        {
            var rack = await _context.Racks
                .Include(r => r.ComponentMPNLocations)
                .FirstOrDefaultAsync(r => r.RackID == id);

            if (rack == null)
            {
                return NotFound(new { message = $"Rack with ID {id} not found." });
            }
            if (rack.ComponentMPNLocations != null && rack.ComponentMPNLocations.Any(clmpn => clmpn.Quantity > 0))
            {
                int count = rack.ComponentMPNLocations.Count(clmpn => clmpn.Quantity > 0);
                return Conflict(new { message = $"Cannot delete Rack ID {id} because there are still {count} active MPNs/stock stored in this location." });
            }

            _context.Racks.Remove(rack);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Rack ID {id} successfully deleted." });
        }
        [HttpPost("mass-create")]
        public async Task<IActionResult> MassCreateRack([FromBody] MassRackListDTO request)
        {
            if (!ModelState.IsValid || request.Racks == null || !request.Racks.Any())
            {
                return BadRequest(new { message = "Input list cannot be empty." });
            }

            var racksToCreate = new List<Rack>();
            var existingLocations = new List<string>();
            var newLocations = new List<string>();
            var existingRackKeys = (await _context.Racks.Select(r => new {
                r.Line,
                r.RackNumber,
                r.SlotNumber
            }).ToListAsync())
                .Select(r => $"{r.Line.Trim().ToUpper()}-{r.RackNumber.Trim().ToUpper()}-{r.SlotNumber.Trim().ToUpper()}")
                .ToHashSet();
            var inputKeys = new HashSet<string>();
            foreach (var inputRack in request.Racks)
            {
                if (string.IsNullOrWhiteSpace(inputRack.Line) ||
                    string.IsNullOrWhiteSpace(inputRack.RackNumber) ||
                    string.IsNullOrWhiteSpace(inputRack.SlotNumber))
                {
                    continue;
                }

                var line = inputRack.Line.Trim();
                var rackNumber = inputRack.RackNumber.Trim();
                var slotNumber = inputRack.SlotNumber.Trim();
                var locationKey = $"{line.ToUpper()}-{rackNumber.ToUpper()}-{slotNumber.ToUpper()}";

                if (existingRackKeys.Contains(locationKey))
                {
                    existingLocations.Add($"{line}-{rackNumber}-{slotNumber} (DB)");
                }
                else if (inputKeys.Contains(locationKey))
                {
                    existingLocations.Add($"{line}-{rackNumber}-{slotNumber} (Input Duplicate)");
                }
                else
                {
                    var newRack = new Rack
                    {
                        Line = line,
                        RackNumber = rackNumber,
                        SlotNumber = slotNumber
                    };
                    racksToCreate.Add(newRack);
                    newLocations.Add($"{line}-{rackNumber}-{slotNumber}");
                    inputKeys.Add(locationKey);
                }
            }

            if (!racksToCreate.Any())
            {
                return Conflict(new
                {
                    message = $"No new Racks were created. {existingLocations.Count} combinations were either duplicates in the database or in the input list.",
                    skippedRacks = existingLocations
                });
            }
            _context.Racks.AddRange(racksToCreate);
            await _context.SaveChangesAsync();
            var createdRacks = racksToCreate.Select(r => new
            {
                r.RackID,
                LocationText = $"{r.Line}-{r.RackNumber}-{r.SlotNumber}"
            }).ToList();

            return Ok(new
            {
                message = $"Successfully registered {newLocations.Count} new Rack locations. {existingLocations.Count} locations skipped.",
                newRacksCreated = newLocations.Count,
                skippedRacks = existingLocations,
                racksForQRPrint = createdRacks
            });
        }
    }
}
