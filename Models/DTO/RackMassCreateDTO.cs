using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models.DTO
{
    public class RackInputDTO
    {
        [Required]
        [StringLength(50)]
        public string Line { get; set; }

        [Required]
        [StringLength(50)]
        public string RackNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string SlotNumber { get; set; }
    }

    public class MassRackListDTO
    {
        [Required]
        public List<RackInputDTO> Racks { get; set; }
    }
}
