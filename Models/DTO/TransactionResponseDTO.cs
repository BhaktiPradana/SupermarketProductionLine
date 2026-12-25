namespace InventoryProduction.Models.DTO
{
    public class TransactionResponseDTO
    {
        public string Message { get; set; }
        public int ComponentID { get; set; }
        public string ComponentName { get; set; }
        public string StorageLocation { get; set; }
        public string QRCodeContent { get; set; }
    }
}
