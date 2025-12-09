namespace Domain.Entities
{
    public class ProducerCountry
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public ICollection<VendingMachine>? VendingMachines { get; set; }
    }
}