namespace InventoryProduction.Models.DTO
{
    public class UpdateComponentMPNLocationQuantityRequest
    {
        public int ComponentLocationID { get; set; }
        public int NewQuantity { get; set; }
        public int UserID { get; set; }
    }
}
