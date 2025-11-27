using Store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Store.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        PassionEntities db = new PassionEntities();

        public ActionResult Index()
        {
            return View(db.Category.ToList());
        }

        public ActionResult Create() { return View(); }

        [HttpPost]
        public ActionResult Create(Category cate)
        {
            if (ModelState.IsValid)
            {
                db.Category.Add(cate);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cate);
        }
        public ActionResult Edit(int id)
        {
            var cate = db.Category.Find(id);
            if (cate == null) return HttpNotFound();
            return View(cate);
        }

        // 2. POST
        [HttpPost]
        public ActionResult Edit(Category cate)
        {
            if (ModelState.IsValid)
            {
                //cập nhật nhanh ( không có ảnh)
                db.Entry(cate).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                TempData["Success"] = "Cập nhật danh mục thành công";
                return RedirectToAction("Index");
            }
            return View(cate);
        }
        public ActionResult Delete(int id)
        {
            var cate = db.Category.Find(id);

            // Checklist: Kiểm tra ràng buộc dữ liệu

            if (cate.Product.Count > 0)
            {
                TempData["Error"] = "Danh mục này đang chứa sách, không thể xóa!";
                return RedirectToAction("Index");
            }

            db.Category.Remove(cate);
            db.SaveChanges();
            TempData["Success"] = "Xóa danh mục thành công";
            return RedirectToAction("Index");
        }
    }
}