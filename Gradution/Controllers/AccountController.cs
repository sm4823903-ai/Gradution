using Gradution.Context;
using Microsoft.AspNetCore.Mvc;

namespace Gradution.Controllers
{
    public class AccountController : Controller

    {

        private readonly AppDbContext db;

        public AccountController(AppDbContext context)
        {
            db = context;
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]


        public ActionResult Login(string email, string password)
        {


            var user = db.Users
                    .FirstOrDefault(x => x.Email.Trim() == email.Trim() && x.Password.Trim() == password.Trim());

            if (user != null)
            {

                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetInt32("UserId", user.Id);


                if (user.Role == "Owner")
                {
                    return RedirectToAction("MyUnits", "Dashboard");
                }

                else if (user.Role == "Employee")
                {
                    return RedirectToAction("EmployeeDashboard", "Dashboard");
                }

            }
            ViewBag.Message = "Invalid Email or Password";
            return View();

            

        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}






//            if (user.Role == "Owner")
//            {
//                return RedirectToAction("OwnerDashboard", "Dashboard");
//            }
//            else if (user.Role == "Employee")
//            {
//                return RedirectToAction("EmployeeDashboard", "Dashboard");
//            }
//        }

//        ViewBag.Message = "Invalid Email or Password";
//        return View();
//    }
//}
