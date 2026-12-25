using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models.DTO
{
    public class SimulationRequestDTO
    {
        [Required]
        public string ProjectModel { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int BuildQuantity { get; set; }
    }

    public class SimulationResultDTO
    {
        public string ProjectModel { get; set; }
        public int BuildQuantity { get; set; }
        public List<ComponentSimulationDetail> Components { get; set; }
        public bool IsBuildable { get; set; }
        public string Message { get; set; }
    }

    public class ComponentSimulationDetail
    {
        public string ComponentName { get; set; }
        public string MPN { get; set; }
        public int MinimumQtyPerUnit { get; set; }
        public int RequiredQtyTotal { get; set; }
        public int CurrentStockTotal { get; set; }
        public int RemainingQty { get; set; }
        public bool IsSufficient { get; set; }
    }
}
