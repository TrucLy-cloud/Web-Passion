using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Controllers
{
    public class AccountController : Controller
    {
        PassionEntities db = new PassionEntities();

        // GET: Register
        public ActionResult Register() 
        { 
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Customer cust, string Password)
        {
            if (ModelState.IsValid)
            {
                if (db.User.Any(u => u.Username == cust.Username))
                {
                    ModelState.AddModelError("", "Tên đăng nhập đã tồn tại");
                    return View(cust);
                }

                // Tạo User
                var user = new User { Username = cust.Username, Password = Password, UserRole = "C" };
                db.User.Add(user);

                // Tạo Customer
                db.Customer.Add(cust);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(cust);
        }

        // GET: Login
        public ActionResult Login() { return View(); }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.User.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["User"] = user;
                Session["Username"] = user.Username;
                Session["Role"] = user.UserRole; // để check quyền

                if (user.UserRole.Trim() == "A") // Là Admin
                {
                    Session["FullName"] = "Administrator";
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }
                else // Là Customer
                {
                    var cus = db.Customer.FirstOrDefault(c => c.Username == username);
                    Session["FullName"] = cus?.CustomerName;
                    return RedirectToAction("Index", "Home");
                }
            }
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return View(); // Trả về View Logout
        }
    }
}
