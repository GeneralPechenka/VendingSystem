using Domain.Enums;

namespace Domain.Entities
{
    public class VendingMachine
    {
        //Атрибуты
        public Guid InventaryNumber { get; set; }
        public string SerialNumber { get; set; }
        public VendingMachineStatusEnum Status { get; set; }
        public string Address { get; set; }
        public string Model { get; set; }
        public double TotalIncome { get; set; }
        public string Producer {  get; set; }
        public DateTime ProducingDate { get; set; }
        public DateTime InventarizationDate { get; set; }
        public DateTime ComissioningDate { get; set; }
        public DateTime NextMaintenanceDate { get; set; }
        public DateTime? LastCheckupDate { get; set; }
        public int CheckInterval { get; set; }
        public int Resource {  get; set; }
        public int MaintenanceTime { get; set; }
        //Внешние ключи
        public Guid EmployeeId { get; set; }
        public Guid ProducerCountryId { get; set; }
        //Навигационные свойства
        public Employee? Employee { get; set; }
        public ICollection<Maintenance>? Maintenances { get; set; }
        public ProducerCountry ProducerCountry { get; set; }
        public ICollection<VendingAndPayTypes> VendingAndPayTypes { get; set; }
        public ICollection<Sale>? Sales { get; set; }
    }
}