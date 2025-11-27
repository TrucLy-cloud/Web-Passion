using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Controllers
{
    public class ReviewController : Controller
    {
        PassionEntities db = new PassionEntities();

        [HttpPost]
        public ActionResult SubmitReview(int ProductID, int Rating, string Comment)
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");

            string username = Session["Username"].ToString();
            var customer = db.Customer.FirstOrDefault(c => c.Username == username);

       
            bool hasBought = db.OrderDetail.Any(od => od.Order.CustomerID == customer.CustomerID && od.ProductID == ProductID);

            if (!hasBought)
            {
                TempData["Error"] = "Bạn phải mua sản phẩm này mới được đánh giá!";
                return RedirectToAction("Details", "Product", new { id = ProductID });
            }

            // Lưu đánh giá
            Review review = new Review();
            review.ProductID = ProductID;
            review.CustomerID = customer.CustomerID;
            review.Rating = Rating;
            review.Comment = Comment;
            review.ReviewDate = DateTime.Now;

            db.Review.Add(review);
            db.SaveChanges();

            TempData["Success"] = "Cảm ơn bạn đã đánh giá!";
            return RedirectToAction("Details", "Product", new { id = ProductID });
        }
    }
}
