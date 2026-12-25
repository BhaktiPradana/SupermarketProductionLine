using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryProduction.Models
{
    public class ComponentMPN
    {
        [Key]
        public int MPNID { get; set; }

        [ForeignKey("Component")]
        public int ComponentID { get; set; }
        public Component Component { get; set; }

        [Required]
        [StringLength(100)]
        public string ManufacturerCode { get; set; }

        [StringLength(100)]
        public string MPN { get; set; }
        [StringLength(500)]
        public string? Remarks { get; set; }

        public ICollection<ComponentMPNLocation> Locations { get; set; } = new List<ComponentMPNLocation>();
    }
}
