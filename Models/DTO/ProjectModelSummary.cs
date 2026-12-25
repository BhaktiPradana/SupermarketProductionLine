using System.Collections.Generic;

namespace InventoryProduction.Models.DTO
{
    public class ComponentMPNDetailDTO
    {
        public int ComponentID { get; set; }
        public string ComponentName { get; set; }
        public string Description { get; set; }
        public string ManufacturerCode { get; set; }
        public string MPNNumber { get; set; }
        public string? Remarks { get; set; }
        public int TotalQuantityUsed { get; set; }
        public string StorageLocation { get; set; }
    }

    public class ProjectModelSummary
    {
        public string ProjectModel { get; set; }
        public int TotalComponentsUsed { get; set; }
        public List<ComponentMPNDetailDTO> Components { get; set; }
    }
}
