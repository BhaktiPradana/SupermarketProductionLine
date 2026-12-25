namespace InventoryProduction.Models.DTO
{
    public class ComponentRegistrationRequest
    {
        public string ComponentName { get; set; }
        public string ManufacturerCode { get; set; }
        public string MPN { get; set; }
        public string Description { get; set; }
    }
}
