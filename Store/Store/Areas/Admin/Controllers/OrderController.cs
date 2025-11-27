using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Areas.Admin.Controllers
{
    public class OrderController : BaseController
    {
        PassionEntities db = new PassionEntities();


        public ActionResult Index() 
        { 
            return View(db.Order.OrderByDescending(o => o.OrderDate).ToList()); 
        
        }
        public ActionResult Details(int id) 
        { 
            return View(db.Order.Find(id)); 
        }


        [HttpPost]
        public ActionResult UpdateStatus(int id, string status)
        {
            var order = db.Order.Find(id);
            order.OrderStatus = status; db.SaveChanges();
            TempData["Success"] = "Đã cập nhật trạng thái.";
            return RedirectToAction("Details", new { id = id });
        }
    }
}