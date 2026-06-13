namespace Gradution.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public Unit Unit { get; set; }
        public int EmployeeId { get; set; }
         public User Employee { get; set; }
    }
}
