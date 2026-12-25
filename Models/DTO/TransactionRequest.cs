namespace InventoryProduction.Models.DTO
{
    public class TransactionRequest
    {
        public int ComponentID { get; set; }
        public int RackID { get; set; }
        public int Quantity { get; set; }
        public string ProjectModel { get; set; }

        public int UserID { get; set; }
    }
}
