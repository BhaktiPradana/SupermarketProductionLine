using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryProduction.Models
{
    public class ProjectComponent
    {
        [Key]
        public int ProjectComponentID { get; set; }

        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        public Project Project { get; set; }

        [ForeignKey("Component")]
        public int ComponentID { get; set; }
        public Component Component { get; set; }

        [Required]
        public int MinimumQty { get; set; }
    }
}
