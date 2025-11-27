using Store.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Areas.Admin.Controllers
{
    public class ProductController : BaseController
    {
        PassionEntities db = new PassionEntities();

        public ActionResult Index()
        {
            return View(db.Product.OrderByDescending(p => p.ProductID).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.PublisherID = new SelectList(db.Publisher, "PublisherID", "PublisherName");
       
            return View();
        }

        [HttpPost]
        [ValidateInput(false)] // Cho phép nhập HTML trong description
        public ActionResult Create(Product product, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ImageFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Content/images/"), fileName);
                    ImageFile.SaveAs(path);
                    product.ProductImage = "/Content/images/" + fileName;
                }

                product.IsPublished = true; // Mặc định hiển thị
                db.Product.Add(product);
                db.SaveChanges();
                TempData["Success"] = "Thêm sách thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.PublisherID = new SelectList(db.Publisher, "PublisherID", "PublisherName");
            return View(product);
        }
        public ActionResult Edit(int id)
        {
            // Tìm sách theo ID
            var product = db.Product.Find(id);
            if (product == null) return HttpNotFound();

            // Load danh sách NXB và Danh mục để chọn lại (nếu cần)
            ViewBag.PublisherID = new SelectList(db.Publisher, "PublisherID", "PublisherName", product.PublisherID);
            ViewBag.CategoryID = new SelectList(db.Category, "CategoryID", "CategoryName"); // Nếu có bảng Category

            return View(product);
        }

        //  POST: Nhận dữ liệu sửa và lưu vào DB
        [HttpPost]
        [ValidateInput(false)] // Cho phép nhập HTML trong mô tả
        public ActionResult Edit(Product p, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Lấy sách gốc từ Database ra để cập nhật
                var existingProduct = db.Product.Find(p.ProductID);

                if (existingProduct != null)
                {
                    // Cập nhật các thông tin thường
                    existingProduct.ProductName = p.ProductName;
                    existingProduct.ProductPrice = p.ProductPrice;
                    existingProduct.StockQuantity = p.StockQuantity;
                    existingProduct.PublisherID = p.PublisherID;
                    existingProduct.ProductDescription = p.ProductDescription;
                    // existingProduct.CategoryID = p.CategoryID; // Nếu có

                    // Xử lý ảnh: Chỉ thay đổi nếu người dùng upload ảnh mới
                    if (ImageFile != null && ImageFile.ContentLength > 0)
                    {
                        string fileName = System.IO.Path.GetFileName(ImageFile.FileName);
                        string path = Server.MapPath("~/Content/images/" + fileName);
                        ImageFile.SaveAs(path);

                        // Cập nhật đường dẫn ảnh mới
                        existingProduct.ProductImage = "/Content/images/" + fileName;
                    }
                  

                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật sách thành công!";
                    return RedirectToAction("Index");
                }
            }

            
            ViewBag.PublisherID = new SelectList(db.Publisher, "PublisherID", "PublisherName", p.PublisherID);
            return View(p);
        }

        // Chức năng Xóa 
        public ActionResult Delete(int id)
        {
            var product = db.Product.Find(id);

            // Checklist: Kiểm tra ràng buộc dữ liệu
            // Nếu sách đã có trong đơn hàng hoặc giỏ hàng chi tiết -> Không cho xóa
            bool isInOrder = db.OrderDetail.Any(x => x.ProductID == id);
            if (isInOrder)
            {
                TempData["Error"] = "Sách này đã có người mua, không thể xóa! Hãy chuyển trạng thái sang Ẩn.";
                return RedirectToAction("Index");
            }

            db.Product.Remove(product);
            db.SaveChanges();
            TempData["Success"] = "Đã xóa sách thành công!";
            return RedirectToAction("Index");
        }
    }
}
