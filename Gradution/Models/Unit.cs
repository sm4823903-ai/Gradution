namespace Gradution.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public string Location { get; set; }
        
        public double Area { get; set; }
        public string Status { get; set; }

        public int OwnerId { get; set; }
        public User Owner { get; set; }
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
