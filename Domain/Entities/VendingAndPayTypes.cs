namespace Domain.Entities
{
    public class VendingAndPayTypes
    {
        public VendingMachine VendingMachine { get; set; }
        public PayType PayType { get; set; }
        public Guid VendingId { get; set; }
        public Guid PayTypeId { get; set; }
    }
}