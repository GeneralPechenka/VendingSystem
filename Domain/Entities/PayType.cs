namespace Domain.Entities
{
    public class PayType
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public ICollection<VendingAndPayTypes> VendingAndPayTypes { get; set; }
        public ICollection<Sale>? Sales { get; set; }
    }
}