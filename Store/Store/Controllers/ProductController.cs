using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Controllers
{
    public class ProductController : Controller
    {
        PassionEntities db = new PassionEntities();

        //  Action Index: Hiển thị danh sách sản phẩm (có Lọc và Tìm kiếm)
        public ActionResult Index(string search = "", int categoryID = 0)
        {
            // Lấy danh sách danh mục để gửi sang View
            ViewBag.Categories = db.Category.ToList();

            // Bắt đầu truy vấn sản phẩm đã được đăng
            var products = db.Product.Where(p => p.IsPublished == true);

            // Xử lý Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(search))
            {
                // Tìm kiếm tương đối (chứa từ khóa)
                products = products.Where(p => p.ProductName.Contains(search));
                ViewBag.SearchKey = search;
            }

            // Xử lý Lọc theo Danh mục 
            if (categoryID > 0)
            {
                // Lọc theo cột CategoryID
                products = products.Where(p => p.ProductID == categoryID);
                ViewBag.SelectedCat = categoryID; 
            }

            // Trả về danh sách đã lọc
            return View(products.ToList());
        }

        //  Action Details: Hiển thị chi tiết sản phẩm
        public ActionResult Details(int id)
        {
            var product = db.Product.Find(id);
            if (product == null) return HttpNotFound();

            // Lấy Review của sản phẩm để hiển thị
            ViewBag.Reviews = db.Review.Where(r => r.ProductID == id).OrderByDescending(r => r.ReviewDate).ToList();

            // Kiểm tra quyền Review 
            bool canReview = false;
            if (Session["User"] != null)
            {
                string username = Session["Username"].ToString();
                var customer = db.Customer.FirstOrDefault(c => c.Username == username);

                if (customer != null)
                {
                    // Kiểm tra OrderDetail 
                    canReview = db.OrderDetail.Any(od => od.Order.CustomerID == customer.CustomerID && od.ProductID == id);
                }
            }
            ViewBag.CanReview = canReview;

            return View(product);
        }
    }
}
