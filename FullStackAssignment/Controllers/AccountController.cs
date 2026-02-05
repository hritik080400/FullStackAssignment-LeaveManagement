using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FullStackAssignment.Controllers
{
    public class AccountController : Controller
    {
        private Data.AppDbContext db = new Data.AppDbContext();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and Password are required.";
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password && u.IsActive);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.FullName;
                Session["UserRole"] = user.Role;
                return RedirectToAction("Index", "LeaveRequest");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}