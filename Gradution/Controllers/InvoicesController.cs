using Gradution.Context;
using Gradution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly AppDbContext db;

        public InvoicesController(AppDbContext context)
        {
            db = context;
        }

        private void LoadTickets()
        {
            var tickets = db.Tickets
                .Include(t => t.Unit)
                .Where(t => !db.Invoices.Any(i => i.TicketId == t.Id))
                .Select(t => new
                {
                    t.Id,
                    Display = t.Problem + " - " + t.Unit.Location
                })
                .ToList();

            ViewBag.Tickets = new SelectList(tickets, "Id", "Display");
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (role == null)
                return RedirectToAction("Login", "Account");

            if (role == "Owner")
            {
                var invoices = db.Invoices
                    .Include(i => i.Ticket)
                    .ThenInclude(t => t.Unit)
                    .Where(i => i.Ticket.Unit.OwnerId == userId)
                    .ToList();

                return View(invoices);
            }

            var allInvoices = db.Invoices
                .Include(i => i.Ticket)
                .ThenInclude(t => t.Unit)
                .ToList();

            return View(allInvoices);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Index");

            LoadTickets();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Invoice invoice)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Index");

            invoice.Comment = "";

            db.Invoices.Add(invoice);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddComment(int id, string comment)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Owner")
                return RedirectToAction("Index");

            var invoice = db.Invoices.Find(id);

            if (invoice != null)
            {
                invoice.Comment = comment;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}