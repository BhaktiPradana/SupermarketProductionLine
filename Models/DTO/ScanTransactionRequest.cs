using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models.DTO
{
    public class ScanTransactionRequest
    {
        [Required]
        public string RackBarcodeContent { get; set; }

        [Required]
        public string TransactionType { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "MPN ID must be a valid ID (> 0).")]
        public int MPNID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        public string? ProjectModel { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "User ID is required.")]
        public int UserID { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}
