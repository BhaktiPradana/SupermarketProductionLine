using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryProduction.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        [ForeignKey("ComponentMPN")]
        public int MPNID { get; set; }
        public ComponentMPN ComponentMPN { get; set; }

        [ForeignKey("Rack")]
        public int RackID { get; set; }
        public Rack Rack { get; set; }

        [Required]
        [StringLength(10)]
        public string TransactionType { get; set; }

        [Required]
        public int Quantity { get; set; }

        [ForeignKey("Project")]
        public int? ProjectID { get; set; }
        public Project Project { get; set; }

        public int UserID { get; set; }
        public User User { get; set; }
        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
    }
}
