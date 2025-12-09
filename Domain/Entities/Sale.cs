namespace Domain.Entities
{
    public class Sale
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public int ProductAmount { get; set; }
        public double TotalPrice { get; set; }
        public Guid VendingId { get; set; }
        public Guid PayTypeId { get; set; }
        public Guid ProductId { get; set; }
        public VendingMachine VendingMachine { get; set; }
        public PayType PayType { get; set; }
        public Product Product { get; set; }
    }
}