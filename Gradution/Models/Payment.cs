namespace Gradution.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime DueDate { get; set; }

        public string Status { get; set; } // Paid / Pending

        public int UnitId { get; set; }
        public Unit Unit { get; set; }


    }
}
