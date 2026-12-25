using InventoryProduction.DbContext;
using InventoryProduction.Models;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace InventoryProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TransactionController> _logger;

        public TransactionController(ApplicationDbContext context, ILogger<TransactionController> logger)
        {
            _context = context;
            _logger = logger;
        }
        public class ScanTransactionWithRegistrationRequest : ScanTransactionRequest
        {
            public string? ComponentName { get; set; }
            public string? ManufacturerCode { get; set; }
            public string? MPN { get; set; }
            public string? Description { get; set; }
        }

        [HttpPost("scan-and-process")]
        public async Task<IActionResult> PostTransactionByScan([FromBody] ScanTransactionWithRegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RackBarcodeContent) ||
                string.IsNullOrWhiteSpace(request.TransactionType) ||
                request.Quantity <= 0 ||
                request.UserID <= 0)
            {
                return BadRequest(new { message = "Incomplete or invalid core input data (Rack, Transaction Type, Qty, User must be provided)." });
            }

            string transactionType = request.TransactionType.ToUpper().Trim();
            if (transactionType != "IN" && transactionType != "OUT")
            {
                return BadRequest(new { message = "TransactionType must be 'IN' or 'OUT'." });
            }
            int? rackIdFromContent = null;
            var parts = request.RackBarcodeContent.Split('|').FirstOrDefault(p => p.StartsWith("RackID:"));
            if (parts != null && int.TryParse(parts.Split(':')[1], out int id) && id > 0)
            {
                rackIdFromContent = id;
            }

            Rack rack = null;
            if (rackIdFromContent.HasValue)
            {
                rack = await _context.Racks.FirstOrDefaultAsync(r => r.RackID == rackIdFromContent.Value);
            }
            if (rack == null)
            {
                return NotFound(new { message = $"Rack Location/Barcode '{request.RackBarcodeContent}' not found in the database." });
            }
            int? finalProjectID = null;
            if (transactionType == "OUT")
            {
                if (string.IsNullOrWhiteSpace(request.ProjectModel))
                {
                    return BadRequest(new { message = "Project Model must be specified for an OUT transaction." });
                }

                var project = await _context.Projects
                    .FirstOrDefaultAsync(p => p.ProjectModel.ToLower() == request.ProjectModel.ToLower().Trim());

                if (project == null)
                {
                    return NotFound(new { message = $"Project Model '{request.ProjectModel}' not found." });
                }
                finalProjectID = project.ProjectID;
            }
            int finalMPNID = request.MPNID;
            ComponentMPN componentMPN = null;

            if (finalMPNID <= 0 && transactionType == "IN")
            {
                if (string.IsNullOrWhiteSpace(request.ComponentName) ||
                    string.IsNullOrWhiteSpace(request.MPN) ||
                    string.IsNullOrWhiteSpace(request.ManufacturerCode))
                {
                    return BadRequest(new { message = "For new component IN, Component Name, MPN, and Manufacturer Code must be provided." });
                }

                var existingComponent = await _context.Components
                    .FirstOrDefaultAsync(c => c.ComponentName.ToLower() == request.ComponentName.ToLower());

                if (existingComponent == null)
                {
                    existingComponent = new Component
                    {
                        ComponentName = request.ComponentName,
                        Description = request.Description ?? "Auto-registered during IN transaction"
                    };
                    _context.Components.Add(existingComponent);
                    await _context.SaveChangesAsync();
                }
                componentMPN = await _context.ComponentMPNs
                    .FirstOrDefaultAsync(m => m.ComponentID == existingComponent.ComponentID &&
                                              m.MPN.ToLower() == request.MPN.ToLower());

                if (componentMPN == null)
                {
                    componentMPN = new ComponentMPN
                    {
                        ComponentID = existingComponent.ComponentID,
                        ManufacturerCode = request.ManufacturerCode,
                        MPN = request.MPN,
                    };
                    _context.ComponentMPNs.Add(componentMPN);
                    await _context.SaveChangesAsync();
                    finalMPNID = componentMPN.MPNID;
                }
                else
                {
                    finalMPNID = componentMPN.MPNID;
                }
            }
            else if (finalMPNID > 0)
            {
                componentMPN = await _context.ComponentMPNs
                    .Include(m => m.Component)
                    .FirstOrDefaultAsync(m => m.MPNID == finalMPNID);
            }

            if (componentMPN == null) return NotFound(new { message = $"MPN with ID {finalMPNID} not found or invalid." });
            var mpnLocation = await _context.ComponentMPNLocation
                     .FirstOrDefaultAsync(clmpn => clmpn.MPNID == finalMPNID && clmpn.RackID == rack.RackID);

            string storageLocation = $"{rack.Line?.Trim()}-{rack.RackNumber?.Trim()}-{rack.SlotNumber?.Trim()}";
            int oldQuantity = mpnLocation?.Quantity ?? 0;
            int newQuantity;

            if (transactionType == "IN")
            {
                if (mpnLocation == null)
                {
                    mpnLocation = new ComponentMPNLocation
                    {
                        MPNID = finalMPNID,
                        RackID = rack.RackID,
                        Quantity = request.Quantity
                    };
                    _context.ComponentMPNLocation.Add(mpnLocation);
                }
                else
                {
                    mpnLocation.Quantity += request.Quantity;
                }
                newQuantity = mpnLocation.Quantity;
            }
            else
            {
                if (mpnLocation == null || mpnLocation.Quantity < request.Quantity)
                {
                    return BadRequest(new { message = $"Insufficient stock for MPN '{componentMPN.MPN}' at location '{storageLocation}'. Current Stock: {oldQuantity}, OUT Request: {request.Quantity}." });
                }
                mpnLocation.Quantity -= request.Quantity;
                newQuantity = mpnLocation.Quantity;
                if (newQuantity == 0)
                {
                    _context.ComponentMPNLocation.Remove(mpnLocation);
                }
            }
            var transaction = new Transaction
            {
                MPNID = finalMPNID,
                RackID = rack.RackID,
                TransactionType = transactionType,
                Quantity = request.Quantity,
                ProjectID = finalProjectID,
                UserID = request.UserID,
                Remarks = transactionType == "IN" ? request.Remarks : null
            };
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            var currentTotalStockAllLocations = await _context.ComponentMPNLocation
                .Where(clmpn => clmpn.MPNID == componentMPN.MPNID)
                .SumAsync(clmpn => (int?)clmpn.Quantity) ?? 0;

            var usedInProjects = await _context.ProjectComponents
                .Where(pc => pc.ComponentID == componentMPN.ComponentID)
                .Select(pc => pc.Project.ProjectModel)
                .Distinct()
                .ToListAsync();

            string primaryMpn = componentMPN.MPN.Trim();

            string qrDataContent = $@"{{
                ""Component_Name"": ""{componentMPN.Component.ComponentName.Trim()}"",
                ""MPN"": ""{primaryMpn}"",
                ""Current_Total_Qty"": {currentTotalStockAllLocations},
                ""Latest_Location"": ""{storageLocation}"",
                ""Used_In_Projects"": ""{string.Join("; ", usedInProjects)}""
            }}";

            var responseData = new TransactionResponseDTO
            {
                Message = $"{transactionType} transaction for MPN {primaryMpn} with quantity {request.Quantity} successfully processed at '{storageLocation}'. New Stock at this Location: {newQuantity}.",
                ComponentID = componentMPN.ComponentID,
                ComponentName = componentMPN.Component.ComponentName.Trim(),
                StorageLocation = storageLocation,
                QRCodeContent = qrDataContent
            };

            return Ok(responseData);
        }
    }
}
