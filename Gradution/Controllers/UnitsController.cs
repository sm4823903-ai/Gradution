using Gradution.Context;
using Gradution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Gradution.Controllers
{
    public class UnitsController :Controller
    {
        private readonly AppDbContext db;

        public UnitsController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole")?.Trim();

            if (role == null)
                return RedirectToAction("Login", "Account");

            if (role == "Owner")
            {
                var email = HttpContext.Session.GetString("UserEmail");

                var units = db.Units
                    .Include(u => u.Owner)
                    .Where(u => u.Owner.Email == email && u.Status != "Inactive")
                    .ToList();

                return View(units);
            }

            if (role == "Employee")
            {
                var allUnits = db.Units
                    .Include(u => u.Owner)
                    .Where(u => u.Status != "Inactive")
                    .ToList();

                return View(allUnits);
            }

            return RedirectToAction("Login", "Account");
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Unit unit)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            db.Units.Add(unit);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            var unit = db.Units.Find(id);

            if (unit == null)
                return NotFound();

            return View(unit);
        }

        [HttpPost]
        public IActionResult Edit(Unit unit)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            db.Units.Update(unit);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Login", "Account");

            var unit = db.Units.Find(id);

            if (unit == null)
                return NotFound();

            unit.Status = "Inactive";

            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}