using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Store.Areas.Admin.Controllers
{
    public class DashboardController : BaseController
    {
        PassionEntities db = new PassionEntities();


        public ActionResult Index()
        {
            ViewBag.CountProduct = db.Product.Count();
            ViewBag.CountOrder = db.Order.Count();
            ViewBag.CountUser = db.Customer.Count();

            // Tổng doanh thu (Chỉ tính các đơn không bị hủy)
            ViewBag.Revenue = db.Order
                .Where(o => o.OrderStatus != "Cancelled")
                .Sum(o => (decimal?)o.TotalAmount).GetValueOrDefault();
            var recentOrders = db.Order.OrderByDescending(o => o.OrderDate).Take(5).ToList();

            return View(recentOrders);
        }
    }
}