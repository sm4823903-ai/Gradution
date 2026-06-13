using Gradution.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Gradution.Controllers
{
    public class DashboardController:Controller
    {
        
            private readonly AppDbContext db;

            public DashboardController(AppDbContext context)
            {
                db = context;
            }
        public IActionResult PowerBI()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            return View();
        }
        public IActionResult OwnerDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Owner")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        public IActionResult MyUnits()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            var units = db.Units
                .Include(u => u.Owner)
                .Where(u => u.Owner.Email == email)
                .ToList();
            var unitIds = units.Select(u => u.Id).ToList();

            var nextPayment = db.Payments
                .Where(p => unitIds.Contains(p.UnitId) && p.Status == "Pending")
                .OrderBy(p => p.DueDate)
                .FirstOrDefault();

            ViewBag.NextPayment = nextPayment;
            return View(units);
        }

        public IActionResult EmployeeDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
            
                return RedirectToAction("Login", "Account");
            ViewBag.TotalUnits = db.Units.Count();
            ViewBag.AvailableUnits = db.Units.Count(u => u.Status == "Available");
            ViewBag.SoldUnits = db.Units.Count(u => u.Status == "Sold");

            ViewBag.CompletedSales = db.Sales.Count(s => s.Status == "Completed");
            ViewBag.PendingSales = db.Sales.Count(s => s.Status == "Pending");

            ViewBag.PendingTickets = db.Tickets.Count(t =>
     t.Status == "Open" || t.Status == "In Progress");
            ViewBag.TotalSales = db.Sales.Count();
            ViewBag.RecentTickets = db.Tickets
    .Include(t => t.Unit)
    .OrderByDescending(t => t.Id)
    .Take(5)
    .ToList();
            return View();
        }
    }

}
    

