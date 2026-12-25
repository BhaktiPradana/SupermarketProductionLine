using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models
{
    public class Component
    {
        [Key]
        public int ComponentID { get; set; }

        [Required]
        [StringLength(255)]
        public string ComponentName { get; set; }

        public string Description { get; set; }
        public ICollection<ComponentMPN> ComponentMPNs { get; set; }
        public ICollection<ProjectComponent> ProjectComponents { get; set; }
    }
}
