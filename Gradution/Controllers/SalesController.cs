using Gradution.Context;
using Gradution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gradution.Controllers
{
    public class SalesController:Controller
    {
        private readonly AppDbContext db;

        public SalesController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var sales = db.Sales
                 .Include(s => s.Unit)
                .ToList();
            return View(sales);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Employee")
                return RedirectToAction("Index");

            ViewBag.Units = new SelectList(db.Units.ToList(), "Id", "Location");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Sale sale)
        {
            var role = HttpContext.Session.GetString("UserRole")?.Trim();
            var userId = HttpContext.Session.GetInt32("UserId");



            if (role != "Employee")
                return RedirectToAction("Index");

            sale.EmployeeId = userId.Value;
            sale.Date = DateTime.Now;
            sale.Status = "Pending";

            db.Sales.Add(sale);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var sale = db.Sales.Find(id);
            return View(sale);
        }

        [HttpPost]
        public IActionResult Edit(Sale sale)
        {
            db.Sales.Update(sale);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var sale = db.Sales.Find(id);
            db.Sales.Remove(sale);
            db.SaveChanges();
            return RedirectToAction("Index");



        }
        }
}
