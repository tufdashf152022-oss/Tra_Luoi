using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Index()
        {
            AdminDashBoard model = new AdminDashBoard();

            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                model.TotalCustomers = db.Customers.Count();
                model.TotalProducts = db.Products.Count();
                model.TotalOrders = db.Orders.Count();
                model.TotalRevenue = db.Orders.Where(o => o.PaymentStatus == "Đã thanh toán")
                    .Select(o => (decimal?)o.TotalAmount).Sum() ?? 0;

                model.RecentOrders = db.Orders.OrderByDescending(o => o.OrderDate).Take(5)
                    .ToList().Select(o => new AdminRecentOrderViewModel
                    {
                        OrderCode = o.OrderCode,
                        CustomerName = o.CustomerName,
                        TotalAmount = o.TotalAmount,
                        StatusText = o.Status ?? "Chưa cập nhật",
                        StatusClass = StatusClass(o.Status),
                        OrderDateText = o.OrderDate.HasValue ? o.OrderDate.Value.ToString("dd/MM/yyyy HH:mm") : "-"
                    }).ToList();

                model.BestSellingProducts = db.OrderDetails.GroupBy(d => d.ProductID)
                    .Select(g => new { ProductID = g.Key, Quantity = g.Sum(d => d.Quantity) })
                    .OrderByDescending(x => x.Quantity).Take(5).ToList()
                    .Select(x => new AdminBestSellingViewModel
                    {
                        ProductName = db.Products.Where(p => p.ProductID == x.ProductID).Select(p => p.ProductName).FirstOrDefault() ?? x.ProductID,
                        Quantity = x.Quantity
                    }).ToList();

                var statuses = db.Orders.GroupBy(o => o.Status).Select(g => new { Status = g.Key, Count = g.Count() }).ToList();
                int total = statuses.Sum(s => s.Count);
                model.OrderStatuses = statuses.Select(s => new AdminOrderStatusViewModel
                {
                    StatusText = s.Status ?? "Chưa cập nhật",
                    StatusClass = StatusClass(s.Status),
                    Count = s.Count,
                    Percentage = total == 0 ? 0 : (double)s.Count * 100 / total,
                    Color = StatusColor(s.Status)
                }).ToList();
                model.OrderStatusTotalLabel = total.ToString("N0");
                model.DonutChartStyle = DonutStyle(model.OrderStatuses);
            }
            return View("Index", model);
        }

        public ActionResult Orders(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý đơn hàng", Description = "Theo dõi đơn hàng và cập nhật trạng thái xử lý.", StatusType = "order" };
                page.Columns.AddRange(new[] { "Mã đơn", "Khách hàng", "Tổng tiền", "Thanh toán", "Ngày đặt", "Trạng thái" });
                page.Rows = db.Orders.OrderByDescending(o => o.OrderDate).ToList().Select(o => Row(o.OrderID, new[] { o.OrderCode, o.CustomerName, o.TotalAmount.ToString("N0") + "đ", o.PaymentStatus, DateText(o.OrderDate), o.Status ?? "Chưa cập nhật" }, o.Status, true)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Orders", page);
            }
        }

        public ActionResult Products(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý sản phẩm", Description = "Xem sản phẩm và bật/tắt trạng thái kinh doanh.", StatusType = "product" };
                page.Columns.AddRange(new[] { "Mã sản phẩm", "Tên sản phẩm", "Danh mục", "Giá", "Đang bán", "Hoạt động" });
                page.Rows = db.Products.ToList().Select(p => Row(p.ProductID, new[] { p.ProductID, p.ProductName, p.Category == null ? p.CatID : p.Category.CatName, p.ProductPrice.ToString("N0") + "đ", p.IsAvailable == true ? "Có" : "Không", p.IsActive == true ? "Đang hoạt động" : "Đã tắt" }, p.IsActive == true ? "Đang hoạt động" : "Đã tắt", true)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Products", page);
            }
        }

        public ActionResult Categories(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý danh mục", Description = "Danh sách danh mục sản phẩm hiện có." };
                page.Columns.AddRange(new[] { "Mã danh mục", "Tên danh mục", "Số sản phẩm" });
                page.Rows = db.Categories.ToList().Select(c => Row(c.CatID, new[] { c.CatID, c.CatName, c.Products.Count.ToString("N0") }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Categories", page);
            }
        }

        public ActionResult Discounts(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý mã giảm giá", Description = "Theo dõi mã giảm giá và trạng thái áp dụng.", StatusType = "discount" };
                page.Columns.AddRange(new[] { "Mã", "Loại", "Giá trị", "Bắt đầu", "Kết thúc", "Trạng thái" });
                page.Rows = db.Discounts.ToList().Select(d => Row(d.DiscountID, new[] { d.Code, d.DiscountType, d.Value.ToString("N0"), d.StartDate.ToString("dd/MM/yyyy"), d.EndDate.ToString("dd/MM/yyyy"), d.IsActive == true ? "Đang hoạt động" : "Đã tắt" }, d.IsActive == true ? "Đang hoạt động" : "Đã tắt", true)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Discounts", page);
            }
        }

        public ActionResult Customers(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý khách hàng", Description = "Thông tin liên hệ và lịch sử khách hàng." };
                page.Columns.AddRange(new[] { "Mã khách hàng", "Họ tên", "Điện thoại", "Email", "Địa chỉ" });
                page.Rows = db.Customers.ToList().Select(c => Row(c.CustomerID, new[] { c.CustomerID, c.FullName, c.Phone, c.Email, c.Address }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Customers", page);
            }
        }

        public ActionResult Memberships(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý thành viên", Description = "Theo dõi điểm và thông tin thành viên." };
                page.Columns.AddRange(new[] { "Mã khách hàng", "Thành viên", "Điểm hiện tại", "Tổng điểm", "Ngày tạo" });
                page.Rows = db.Memberships.ToList().Select(m => Row(m.CustomerID, new[] { m.CustomerID, m.Customer == null ? "-" : m.Customer.FullName, m.CurrentPoints.ToString("N0"), m.TotalEarnedPoints.ToString("N0"), DateText(m.Created_At) }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Memberships", page);
            }
        }

        public ActionResult Reports()
        {
            return View("Reports", Index().GetType() == typeof(ViewResult) ? ((ViewResult)Index()).Model as AdminDashBoard : new AdminDashBoard());
        }

        public ActionResult Promotions(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Tin tức & khuyến mãi", Description = "Quản lý nội dung tin tức và chương trình khuyến mãi." };
                page.Columns.AddRange(new[] { "Mã", "Tiêu đề", "Loại", "Mô tả" });
                page.Rows = db.NewPromotions.ToList().Select(n => Row(n.NewPromotion_Id, new[] { n.NewPromotion_Id, n.Title, n.Type, n.Description }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Promotions", page);
            }
        }

        public ActionResult FAQs(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "FAQ", Description = "Danh sách câu hỏi thường gặp và nội dung trả lời." };
                page.Columns.AddRange(new[] { "Mã", "Câu hỏi", "Danh mục", "Nội dung trả lời" });
                page.Rows = db.FAQs.ToList().Select(f => Row(f.FAQ_Id, new[] { f.FAQ_Id, f.Title, f.FAQ_Category == null ? f.CategoryID : f.FAQ_Category.CategoryName, f.Description }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("FAQs", page);
            }
        }

        public ActionResult Recruitment(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Tuyển dụng", Description = "Quản lý tin tuyển dụng và trạng thái hiển thị.", StatusType = "job" };
                page.Columns.AddRange(new[] { "Mã", "Vị trí", "Loại hình", "Mức lương", "Trạng thái" });
                page.Rows = db.Jobs.ToList().Select(j => Row(j.Job_id.ToString(), new[] { j.Job_id.ToString(), j.Title, j.Employment_Type, j.Salary_min.ToString("N0") + " - " + j.Salary_max.ToString("N0") + " " + j.Salary_Unit, j.Status }, j.Status, true)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Recruitment", page);
            }
        }

        public ActionResult Stores(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Cửa hàng", Description = "Thông tin các cửa hàng của Trà Lười." };
                page.Columns.AddRange(new[] { "Mã", "Tên cửa hàng", "Thành phố", "Quận", "Địa chỉ", "Hotline" });
                page.Rows = db.Stores.ToList().Select(s => Row(s.Store_ID.ToString(), new[] { s.Store_Code, s.Store_Name, s.City, s.District, s.Address, s.Hotline }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Stores", page);
            }
        }

        public ActionResult Accounts(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Tài khoản và phân quyền", Description = "Danh sách tài khoản quản trị/người dùng trong hệ thống." };
                page.Columns.AddRange(new[] { "Mã tài khoản", "Tên đăng nhập", "Ngày tạo", "Khách hàng liên kết" });
                page.Rows = db.Account_User.ToList().Select(a => Row(a.Account_User_Id, new[] { a.Account_User_Id, a.UserName, DateText(a.Created_At), a.Customers.Count.ToString("N0") }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Accounts", page);
            }
        }

        [HttpPost]
        public ActionResult UpdateStatus(string type, string id, string status)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                if (type == "order") { var item = db.Orders.Find(id); if (item != null) item.Status = status; }
                if (type == "product") { var item = db.Products.Find(id); if (item != null) { item.IsActive = status == "Đang hoạt động"; item.IsAvailable = item.IsActive; } }
                if (type == "discount") { var item = db.Discounts.Find(id); if (item != null) item.IsActive = status == "Đang hoạt động"; }
                if (type == "job" && int.TryParse(id, out int jobId)) { var item = db.Jobs.Find(jobId); if (item != null) item.Status = status; }
                db.SaveChanges();
            }
            return RedirectToAction(type == "order" ? "Orders" : type == "product" ? "Products" : type == "discount" ? "Discounts" : "Recruitment");
        }

        private static AdminPageRowViewModel Row(string id, IEnumerable<string> values, string status, bool canUpdate)
        {
            return new AdminPageRowViewModel { Id = id, Values = values.ToList(), Status = status, CanUpdateStatus = canUpdate };
        }

        private static string DateText(DateTime? date) { return date.HasValue ? date.Value.ToString("dd/MM/yyyy HH:mm") : "-"; }
        private static string StatusClass(string status) { return status == "Đã giao" || status == "Đã thanh toán" || status == "Đang hoạt động" ? "success" : status == "Đã hủy" ? "danger" : "warning"; }
        private static string StatusColor(string status) { return status == "Đã giao" ? "#198754" : status == "Đã hủy" ? "#dc3545" : "#d39e00"; }
        private static string DonutStyle(IEnumerable<AdminOrderStatusViewModel> statuses) { return "background: conic-gradient(" + string.Join(", ", statuses.Select(s => s.Color + " 0 " + s.Percentage.ToString("0.#") + "%")) + ");"; }
    }
}