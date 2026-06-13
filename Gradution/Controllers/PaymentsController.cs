using Gradution.Context;
using Gradution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gradution.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly AppDbContext db;

        public PaymentsController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (role == null)
                return RedirectToAction("Login", "Account");

            if (role == "Owner")
            {
                var payments = db.Payments
                    .Include(p => p.Unit)
                    .Where(p => p.Unit.OwnerId == userId)
                    .ToList();

                return View(payments);
            }

            var allPayments = db.Payments
                .Include(p => p.Unit)
                .ToList();

            return View(allPayments);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Index");

            ViewBag.Units = new SelectList(db.Units, "Id", "Location");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Payment payment)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Index");

            db.Payments.Add(payment);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
    

