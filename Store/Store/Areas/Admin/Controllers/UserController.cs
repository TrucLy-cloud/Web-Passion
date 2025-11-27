using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Areas.Admin.Controllers
{
    public class UserController : BaseController
    {
        // GET: Admin/User
        PassionEntities db = new PassionEntities();

        //  Danh sách khách hàng
        public ActionResult Index()
        {
            // Lấy danh sách khách hàng
            var users = db.Customer.OrderByDescending(c => c.CustomerID).ToList();
            return View(users);
        }

        // Xóa khách hàng 
        public ActionResult Delete(int id)
        {
            var cus = db.Customer.Find(id);
            if (cus == null) return HttpNotFound();

            // Kiểm tra: Nếu khách này đã có đơn hàng thì KHÔNG ĐƯỢC XÓA
          
            if (db.Order.Any(o => o.CustomerID == id))
            {
                TempData["Error"] = "Không thể xóa khách hàng này vì họ đã có lịch sử mua hàng!";
                return RedirectToAction("Index");
            }

            // Xóa Customer 
            db.Customer.Remove(cus);

            // Xóa User 
            var user = db.User.FirstOrDefault(u => u.Username == cus.Username);
            if (user != null) db.User.Remove(user);

            db.SaveChanges();
            TempData["Success"] = "Đã xóa tài khoản khách hàng thành công.";
            return RedirectToAction("Index");
        }
    }
}
