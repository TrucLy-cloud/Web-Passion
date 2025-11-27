using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Controllers
{
    public class CartController : Controller
    {
        PassionEntities db = new PassionEntities();

        public List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart; 
            }
            return cart;
        }

        
        //  ACTION THÊM SẢN PHẨM VÀO GIỎ (ADD TO CART) - KHÔNG CẦN CHECK LOGIN
     
        public ActionResult AddToCart(int id)
        {
            var product = db.Product.Find(id);
            var cart = GetCart(); // Lấy giỏ hàng của Session hiện tại
            var item = cart.FirstOrDefault(x => x.ProductID == id);

            if (item != null)
            {
                if (product.StockQuantity > item.Quantity)
                {
                    item.Quantity++;
                }
                else
                {
                    TempData["Error"] = "Sản phẩm đã hết hàng, không thể thêm nữa!";
                }
            }
            else
            {
                if (product.StockQuantity > 0)
                {
                    cart.Add(new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        ProductImage = product.ProductImage,
                        Price = product.ProductPrice,
                        Quantity = 1
                    });
                }
                else
                {
                    TempData["Error"] = "Sản phẩm này đã hết hàng!";
                }
            }

            Session["Cart"] = cart;
           
            return RedirectToAction("Index");
        }

       
        // ACTION CẬP NHẬT SỐ LƯỢNG - KHÔNG CẦN CHECK LOGIN
     
        public ActionResult UpdateCart(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == id);
            var product = db.Product.Find(id);

            if (item != null)
            {
                if (quantity > 0 && quantity <= product.StockQuantity)
                {
                    item.Quantity = quantity;
                }
                else if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else if (quantity > product.StockQuantity)
                {
                    TempData["Error"] = $"Số lượng tồn kho chỉ còn {product.StockQuantity} cuốn.";
                    item.Quantity = product.StockQuantity;
                }
            }
            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // ACTION XÓA SẢN PHẨM - KHÔNG CẦN CHECK LOGIN
  
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // ACTION HIỂN THỊ GIỎ HÀNG (INDEX)
 
        public ActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        public JsonResult AddToCartAjax(int id, int quantity = 1)
        {
            PassionEntities db = new PassionEntities();
            var product = db.Product.Find(id);
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductID == id);
            string message = "";
            bool success = false;

            // Tổng số lượng sau khi thêm
            int newQuantity = (item != null ? item.Quantity : 0) + quantity;

            if (product.StockQuantity > 0)
            {
                if (newQuantity <= product.StockQuantity)
                {
                    if (item != null)
                    {
                        item.Quantity = newQuantity;
                        message = $"Đã cập nhật {product.ProductName} lên tổng {newQuantity} cuốn.";
                    }
                    else
                    {
                        cart.Add(new CartItem { ProductID = product.ProductID, ProductName = product.ProductName, Price = product.ProductPrice, Quantity = quantity });
                        message = $"Đã thêm {quantity} cuốn {product.ProductName} vào giỏ.";
                    }
                    success = true;
                }
                else
                {
                    message = $"Số lượng yêu cầu vượt quá tồn kho hiện tại ({product.StockQuantity}).";
                }
            }
            else
            {
                message = "Sản phẩm này đã hết hàng!";
            }

            Session["Cart"] = cart;
            int totalQty = cart.Sum(x => x.Quantity);

            return Json(new { success = success, message = message, totalQty = totalQty });
        }
    }

}





