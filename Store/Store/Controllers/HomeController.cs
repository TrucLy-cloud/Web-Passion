using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Controllers
{
    public class HomeController : Controller
    {
        PassionEntities db = new PassionEntities();

       

     
        public ActionResult Index()
        {
       
            var newBooks = db.Product
                             .Where(p => p.IsPublished == true)
                             .OrderByDescending(p => p.ProductID)
                             .Take(8)
                             .ToList();
            return View(newBooks);
        }
    }
}
       