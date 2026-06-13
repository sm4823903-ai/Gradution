namespace Gradution.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Problem { get; set; }
        public string Status { get; set; }
        public int UnitId { get; set; }
        public Unit Unit { get; set; }
    }
}
