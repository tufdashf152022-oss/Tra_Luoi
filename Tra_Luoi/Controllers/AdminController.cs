
using System;
using System.Linq;
using System.Data.Entity;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminController : Controller
    {
        private readonly Tra_LuoiDBContext db = new Tra_LuoiDBContext();

        // =========================================
        // TỔNG QUAN
        // =========================================

        public ActionResult Dashboard()
        {
            ViewBag.Title = "Tổng quan";
            ViewBag.PageName = "Tổng quan";

            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalCustomers = db.Customers.Count();

            DateTime today = DateTime.Today;

            ViewBag.ActiveDiscounts = db.Discounts.Count(d =>
                d.IsActive == true &&
                d.StartDate <= today &&
                d.EndDate >= today
            );

            ViewBag.RecentOrders = db.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToList();

            DateTime startDate = today.AddDays(-6);
            DateTime endDate = today.AddDays(1);

            var ordersInWeek = db.Orders
                .Where(o => o.OrderDate.HasValue &&
                            o.OrderDate.Value >= startDate &&
                            o.OrderDate.Value < endDate)
                .ToList();

            var revenueDays = new System.Collections.Generic.List<decimal>();
            var revenueLabels = new System.Collections.Generic.List<string>();

            for (int i = 0; i < 7; i++)
            {
                DateTime date = startDate.AddDays(i);

                decimal revenue = ordersInWeek
                    .Where(o => o.OrderDate.Value.Date == date)
                    .Sum(o => o.TotalAmount);

                revenueDays.Add(revenue);
                revenueLabels.Add(date.ToString("dd/MM"));
            }

            ViewBag.RevenueDays = revenueDays;
            ViewBag.RevenueLabels = revenueLabels;
            ViewBag.TotalRevenue = revenueDays.Sum();
            ViewBag.MaxRevenue = revenueDays.Max();

            return View("~/Views/Admin/Dashboard.cshtml");
        }

        // =========================================
        // QUẢN LÝ SẢN PHẨM
        // =========================================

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

            int totalProducts = products.Count();
            int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var productList = products
                .OrderBy(p => p.ProductID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categories = new SelectList(
                db.Categories.OrderBy(c => c.CatName).ToList(),
                "CatID",
                "CatName",
                categoryId
            );

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalProducts = totalProducts;

            return View("~/Views/AdminProduct/Index.cshtml", productList);
        }

        // =========================================
        // QUẢN LÝ ĐƠN HÀNG
        // =========================================

        public ActionResult Orders(string search, string status, int page = 1)
        {
            int pageSize = 10;

            var orders = db.Orders.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                orders = orders.Where(o =>
                    (o.OrderCode != null && o.OrderCode.Contains(search)) ||
                    (o.CustomerName != null && o.CustomerName.Contains(search)) ||
                    (o.CustomerPhone != null && o.CustomerPhone.Contains(search))
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                orders = orders.Where(o => o.Status == status);
            }

            ViewBag.Statuses = db.Orders
                .Where(o => o.Status != null && o.Status != "")
                .Select(o => o.Status)
                .Distinct()
                .ToList();

            int totalOrders = orders.Count();
            int totalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var orderList = orders
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.PageName = "Quản lý đơn hàng";
            ViewBag.Title = "Quản lý đơn hàng";

            return View("~/Views/Admin/Orders.cshtml", orderList);
        }

        public ActionResult OrderDetail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Orders");

            var order = db.Orders
                .Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
                return HttpNotFound();

            ViewBag.PageName = "Chi tiết đơn hàng";
            ViewBag.Title = "Chi tiết đơn hàng";

            return View("~/Views/Admin/OrderDetail.cshtml", order);
        }

        // =========================================
        // QUẢN LÝ MÃ GIẢM GIÁ
        // =========================================

        // Danh sách, tìm kiếm, lọc, phân trang
        public ActionResult Discounts(string search, string status, int page = 1)
        {
            int pageSize = 10;

            var discounts = db.Discounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                discounts = discounts.Where(d =>
                    (d.Code != null && d.Code.Contains(search)) ||
                    (d.DiscountType != null && d.DiscountType.Contains(search))
                );
            }

            if (status == "active")
                discounts = discounts.Where(d => d.IsActive == true);
            else if (status == "inactive")
                discounts = discounts.Where(d => d.IsActive != true);

            int totalDiscounts = discounts.Count();
            int totalPages = (int)Math.Ceiling((double)totalDiscounts / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var discountList = discounts
                .OrderByDescending(d => d.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalDiscounts = totalDiscounts;
            ViewBag.PageName = "Quản lý mã giảm giá";
            ViewBag.Title = "Quản lý mã giảm giá";

            return View("~/Views/Admin/Discounts.cshtml", discountList);
        }

        // Hiển thị form thêm
        [HttpGet]
        public ActionResult CreateDiscount()
        {
            ViewBag.PageName = "Thêm mã giảm giá";
            ViewBag.Title = "Thêm mã giảm giá";

            return View("~/Views/Admin/CreateDiscount.cshtml");
        }

        // Lưu mã giảm giá mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDiscount(Discount discount)
        {
            if (discount.StartDate > discount.EndDate)
            {
                ModelState.AddModelError("", "Ngày kết thúc phải sau ngày bắt đầu.");
            }

            if (string.IsNullOrWhiteSpace(discount.Code))
            {
                ModelState.AddModelError("Code", "Vui lòng nhập mã giảm giá.");
            }
            else if (db.Discounts.Any(d => d.Code == discount.Code))
            {
                ModelState.AddModelError("Code", "Mã giảm giá đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                discount.DiscountID = Guid.NewGuid().ToString("N");

                db.Discounts.Add(discount);
                db.SaveChanges();

                TempData["DiscountSuccess"] = "Thêm mã giảm giá thành công.";
                return RedirectToAction("Discounts");
            }

            ViewBag.PageName = "Thêm mã giảm giá";
            ViewBag.Title = "Thêm mã giảm giá";

            return View("~/Views/Admin/CreateDiscount.cshtml", discount);
        }

        // Hiển thị form sửa
        [HttpGet]
        public ActionResult EditDiscount(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Discounts");

            var discount = db.Discounts.Find(id);

            if (discount == null)
                return HttpNotFound();

            ViewBag.PageName = "Sửa mã giảm giá";
            ViewBag.Title = "Sửa mã giảm giá";

            return View("~/Views/Admin/EditDiscount.cshtml", discount);
        }

        // Lưu chỉnh sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditDiscount(Discount discount)
        {
            if (discount.StartDate > discount.EndDate)
            {
                ModelState.AddModelError("", "Ngày kết thúc phải sau ngày bắt đầu.");
            }

            if (string.IsNullOrWhiteSpace(discount.Code))
            {
                ModelState.AddModelError("Code", "Vui lòng nhập mã giảm giá.");
            }
            else if (db.Discounts.Any(d =>
                d.Code == discount.Code &&
                d.DiscountID != discount.DiscountID))
            {
                ModelState.AddModelError("Code", "Mã giảm giá đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                var existing = db.Discounts.Find(discount.DiscountID);

                if (existing == null)
                    return HttpNotFound();

                existing.Code = discount.Code;
                existing.DiscountType = discount.DiscountType;
                existing.Value = discount.Value;
                existing.MinOrderValue = discount.MinOrderValue;
                existing.StartDate = discount.StartDate;
                existing.EndDate = discount.EndDate;
                existing.IsActive = discount.IsActive;
                existing.PointsRequired = discount.PointsRequired;

                db.SaveChanges();

                TempData["DiscountSuccess"] = "Cập nhật mã giảm giá thành công.";
                return RedirectToAction("Discounts");
            }

            ViewBag.PageName = "Sửa mã giảm giá";
            ViewBag.Title = "Sửa mã giảm giá";

            return View("~/Views/Admin/EditDiscount.cshtml", discount);
        }

        // Xóa mã giảm giá
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteDiscount(string id)
        {
            var discount = db.Discounts.Find(id);

            if (discount == null)
                return HttpNotFound();

            if (discount.Orders.Any() || discount.Member_Voucher.Any())
            {
                TempData["DiscountError"] =
                    "Không thể xóa mã giảm giá đã được sử dụng.";

                return RedirectToAction("Discounts");
            }

            db.Discounts.Remove(discount);
            db.SaveChanges();

            TempData["DiscountSuccess"] = "Xóa mã giảm giá thành công.";
            return RedirectToAction("Discounts");
        }

        // =========================================
        // ĐÓNG DATABASE
        // =========================================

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
