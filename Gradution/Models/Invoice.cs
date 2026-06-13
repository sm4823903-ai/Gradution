using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Gradution.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string? Comment { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }
    }
}
