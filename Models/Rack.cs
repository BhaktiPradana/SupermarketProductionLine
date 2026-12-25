using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace InventoryProduction.Models
{
    public class Rack
    {
        [Key]
        public int RackID { get; set; }

        [Required]
        [StringLength(50)]
        public string RackNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string SlotNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string Line { get; set; }

        [JsonIgnore]
        public ICollection<ComponentMPNLocation> ComponentMPNLocations { get; set; } = new List<ComponentMPNLocation>();
    }
}
