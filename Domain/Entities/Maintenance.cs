namespace Domain.Entities
{
    public class Maintenance
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string ProblemDescription { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid VendingId { get; set; }
        public Employee Employee { get; set; }
        public VendingMachine Vending { get; set; }
    }
}