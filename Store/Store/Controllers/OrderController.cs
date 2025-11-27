using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;


namespace Store.Controllers
{
    public class OrderController : Controller
    {
        PassionEntities db = new PassionEntities();

        // Checklist: Ẩn nút thanh toán nếu giỏ rỗng -> Xử lý ở View
        // Checklist: Tự động điền thông tin
        [HttpGet]
        public ActionResult Checkout()
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "Home");

            string username = Session["Username"].ToString();
            var customer = db.Customer.FirstOrDefault(c => c.Username == username);
            return View(customer);
        }

        [HttpPost]
        public ActionResult Checkout(string AddressDelivery)
        {
            var cart = Session["Cart"] as List<CartItem>;
            string username = Session["Username"].ToString();
            var customer = db.Customer.FirstOrDefault(c => c.Username == username);

            //  Tạo Order
            Order newOrder = new Order();
            newOrder.CustomerID = customer.CustomerID;
            newOrder.OrderDate = DateTime.Now;
            newOrder.PaymentStatus = "Pending";
            newOrder.OrderStatus = "Processing";
            newOrder.AddressDelivery = AddressDelivery;
            newOrder.TotalAmount = cart.Sum(x => x.Total);

            db.Order.Add(newOrder);
            db.SaveChanges();

            //  Tạo OrderDetail & Trừ Tồn Kho (Checklist requirement)
            foreach (var item in cart)
            {
                OrderDetail detail = new OrderDetail();
                detail.OrderID = newOrder.OrderID;
                detail.ProductID = item.ProductID;
                detail.Quantity = item.Quantity;
                detail.UnitPrice = item.Price;
                db.OrderDetail.Add(detail);

                // Trừ tồn kho
                var product = db.Product.Find(item.ProductID);
                if (product != null) product.StockQuantity -= item.Quantity;
            }
            db.SaveChanges();

            //  Xóa giỏ
            Session["Cart"] = null;
            TempData["Success"] = "Đặt hàng thành công!";
            return RedirectToAction("History");
        }

        public ActionResult History()
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            string username = Session["Username"].ToString();
            var customer = db.Customer.FirstOrDefault(c => c.Username == username);

            var orders = db.Order.Where(o => o.CustomerID == customer.CustomerID)
                                  .OrderByDescending(o => o.OrderDate).ToList();
            return View(orders);
        }
    }
}