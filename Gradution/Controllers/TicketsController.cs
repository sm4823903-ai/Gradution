using Gradution.Context;
using Gradution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Controllers
{
    public class TicketsController : Controller
    {
        private readonly AppDbContext db;

        public TicketsController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var email = HttpContext.Session.GetString("UserEmail");

            if (role == null)
                return RedirectToAction("Login", "Account");

            if (role == "Owner")
            {
                var tickets = db.Tickets
                    .Include(t => t.Unit)
                    .ThenInclude(u => u.Owner)
                    .Where(t => t.Unit.Owner.Email == email)
                    .ToList();

                return View(tickets);
            }

            var allTickets = db.Tickets
                .Include(t => t.Unit)
                .ThenInclude(u => u.Owner)
                .ToList();

            return View(allTickets);
        


    }

        public IActionResult Create()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var units = db.Units
        .Include(u => u.Owner)
        .Where(u => u.Owner.Email == email)
        .ToList();

            ViewBag.Units = new SelectList(units, "Id", "Location");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Ticket ticket)
        {
            ticket.Status = "Open";
            db.Tickets.Add(ticket);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var ticket = db.Tickets.Find(id);
            return View(ticket);
        }

        [HttpPost]
        public IActionResult Edit(int id,string status)
        {
            var ticket = db.Tickets.Find(id);
            ticket.Status = status;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        
    }
}
