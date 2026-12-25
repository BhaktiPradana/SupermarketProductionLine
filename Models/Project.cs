using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models
{
    public class Project
    {
        [Key]
        public int ProjectID { get; set; }

        [Required]
        [StringLength(100)]
        public string ProjectModel { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
        public ICollection<ProjectComponent> ProjectComponents { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
