
using System;
using System.Linq;
using System.Data.Entity;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminProductController : Controller
    {
        private Tra_LuoiDBContext db = new Tra_LuoiDBContext();

        // =========================================
        // QUẢN LÝ SẢN PHẨM
        // =========================================

        // GET: AdminProduct
        public ActionResult Index(string search, string categoryId, int page = 1)
        {
            int pageSize = 10;

            var products = db.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                products = products.Where(p =>
                    p.ProductName.Contains(search) ||
                    p.ProductID.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                products = products.Where(p => p.CatID == categoryId);
            }

            int totalResults = products.Count();

            int totalPages = (int)Math.Ceiling(
                (double)totalResults / pageSize
            );

            if (page < 1) page = 1;

            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var productList = products
                .OrderBy(p => p.ProductName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var categories = db.Categories
                .OrderBy(c => c.CatName)
                .ToList();

            ViewBag.Categories = new SelectList(
                categories, "CatID", "CatName", categoryId
            );

            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.ResultCount = totalResults;
            ViewBag.TotalCategories = categories.Count;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            if (Request.IsAjaxRequest())
            {
                return PartialView(
                    "~/Views/AdminProduct/_ProductList.cshtml",
                    productList
                );
            }

            return View(productList);
        }

        // GET: AdminProduct/Create
        public ActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                db.Categories.OrderBy(c => c.CatName).ToList(),
                "CatID", "CatName"
            );

            ViewBag.IsEdit = false;

            return View();
        }

        // POST: AdminProduct/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            [Bind(Include = "ProductID,ProductName,ProductImage,ProductPrice,CatID,Description")]
            Product product)
        {
            if (product == null)
                return HttpNotFound();

            if (!string.IsNullOrWhiteSpace(product.ProductID) &&
                db.Products.Any(p => p.ProductID == product.ProductID))
            {
                ModelState.AddModelError(
                    "ProductID", "Mã sản phẩm đã tồn tại."
                );
            }

            if (ModelState.IsValid)
            {
                product.IsAvailable = true;
                product.IsActive = true;

                db.Products.Add(product);
                db.SaveChanges();

                TempData["ProductMessage"] = "Thêm sản phẩm thành công!";

                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                db.Categories.OrderBy(c => c.CatName).ToList(),
                "CatID", "CatName", product.CatID
            );

            ViewBag.IsEdit = false;

            return View(product);
        }

        // GET: AdminProduct/Edit/ID
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            var product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            ViewBag.Categories = new SelectList(
                db.Categories.OrderBy(c => c.CatName).ToList(),
                "CatID", "CatName", product.CatID
            );

            ViewBag.IsEdit = true;

            return View("Create", product);
        }

        // POST: AdminProduct/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(
            [Bind(Include = "ProductID,ProductName,ProductImage,ProductPrice,CatID,Description")]
            Product product)
        {
            if (product == null)
                return HttpNotFound();

            if (ModelState.IsValid)
            {
                var existingProduct = db.Products.Find(product.ProductID);

                if (existingProduct == null)
                    return HttpNotFound();

                existingProduct.ProductName = product.ProductName;
                existingProduct.ProductImage = product.ProductImage;
                existingProduct.ProductPrice = product.ProductPrice;
                existingProduct.CatID = product.CatID;
                existingProduct.Description = product.Description;

                db.SaveChanges();

                TempData["ProductMessage"] = "Cập nhật sản phẩm thành công!";

                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                db.Categories.OrderBy(c => c.CatName).ToList(),
                "CatID", "CatName", product.CatID
            );

            ViewBag.IsEdit = true;

            return View("Create", product);
        }

        // POST: AdminProduct/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            var product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            bool hasOrder = db.OrderDetails.Any(
                od => od.ProductID == id
            );

            if (hasOrder)
            {
                TempData["ProductMessage"] =
                    "Không thể xóa sản phẩm đã phát sinh đơn hàng.";

                return RedirectToAction("Index");
            }

            var productToppings = db.Product_Topping
                .Where(pt => pt.ProductID == id)
                .ToList();

            db.Product_Topping.RemoveRange(productToppings);

            db.Products.Remove(product);
            db.SaveChanges();

            TempData["ProductMessage"] = "Xóa sản phẩm thành công!";

            return RedirectToAction("Index");
        }

        // =========================================
        // QUẢN LÝ DANH MỤC
        // =========================================

        // GET: AdminProduct/Categories
        public ActionResult Categories()
        {
            var categories = db.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.CatName)
                .ToList();

            ViewBag.TotalCategories = categories.Count;
            ViewBag.TotalCategoryProducts = db.Products.Count();

            return View(categories);
        }

        // GET: AdminProduct/CreateCategory
        public ActionResult CreateCategory()
        {
            ViewBag.IsEdit = false;

            return View("CategoryForm");
        }

        // POST: AdminProduct/CreateCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCategory(
            [Bind(Include = "CatID,CatName")] Category category)
        {
            if (category == null)
                return HttpNotFound();

            if (string.IsNullOrWhiteSpace(category.CatID))
            {
                ModelState.AddModelError(
                    "CatID", "Vui lòng nhập mã danh mục."
                );
            }
            else
            {
                category.CatID = category.CatID.Trim();

                if (db.Categories.Any(c => c.CatID == category.CatID))
                {
                    ModelState.AddModelError(
                        "CatID", "Mã danh mục đã tồn tại."
                    );
                }
            }

            if (string.IsNullOrWhiteSpace(category.CatName))
            {
                ModelState.AddModelError(
                    "CatName", "Vui lòng nhập tên danh mục."
                );
            }
            else
            {
                category.CatName = category.CatName.Trim();

                if (db.Categories.Any(c => c.CatName == category.CatName))
                {
                    ModelState.AddModelError(
                        "CatName", "Tên danh mục đã tồn tại."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();

                TempData["CategoryMessage"] =
                    "Thêm danh mục thành công!";

                return RedirectToAction("Categories");
            }

            ViewBag.IsEdit = false;

            return View("CategoryForm", category);
        }

        // GET: AdminProduct/EditCategory/ID
        public ActionResult EditCategory(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            var category = db.Categories.Find(id);

            if (category == null)
                return HttpNotFound();

            ViewBag.IsEdit = true;

            return View("CategoryForm", category);
        }

        // POST: AdminProduct/EditCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCategory(
            [Bind(Include = "CatID,CatName")] Category category)
        {
            if (category == null)
                return HttpNotFound();

            var existingCategory = db.Categories.Find(category.CatID);

            if (existingCategory == null)
                return HttpNotFound();

            if (string.IsNullOrWhiteSpace(category.CatName))
            {
                ModelState.AddModelError(
                    "CatName", "Vui lòng nhập tên danh mục."
                );
            }
            else
            {
                category.CatName = category.CatName.Trim();

                if (db.Categories.Any(c =>
                    c.CatID != category.CatID &&
                    c.CatName == category.CatName))
                {
                    ModelState.AddModelError(
                        "CatName", "Tên danh mục đã tồn tại."
                    );
                }
            }

            if (ModelState.IsValid)
            {
                existingCategory.CatName = category.CatName;

                db.SaveChanges();

                TempData["CategoryMessage"] =
                    "Cập nhật danh mục thành công!";

                return RedirectToAction("Categories");
            }

            ViewBag.IsEdit = true;

            return View("CategoryForm", category);
        }

        // POST: AdminProduct/DeleteCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCategory(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            var category = db.Categories.Find(id);

            if (category == null)
                return HttpNotFound();

            bool hasProducts = db.Products.Any(
                p => p.CatID == id
            );

            if (hasProducts)
            {
                TempData["CategoryMessage"] =
                    "Không thể xóa danh mục đang có sản phẩm.";

                return RedirectToAction("Categories");
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            TempData["CategoryMessage"] =
                "Xóa danh mục thành công!";

            return RedirectToAction("Categories");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
