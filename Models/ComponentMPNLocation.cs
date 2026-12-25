using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryProduction.Models
{
    public class ComponentMPNLocation
    {
        [Key]
        public int ComponentMPNLocationID { get; set; }
        [ForeignKey("ComponentMPN")]
        public int MPNID { get; set; }
        public ComponentMPN ComponentMPN { get; set; }
        [ForeignKey("Rack")]
        public int RackID { get; set; }
        public Rack Rack { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
