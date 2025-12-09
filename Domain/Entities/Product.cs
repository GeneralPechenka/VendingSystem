namespace Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CurrentAmount { get; set; }
        public int MinimalAmount { get; set; }
        public double AverageDaySales { get; set; }

        public ICollection<Sale>? Sales { get; set; }
    }
}