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
            return View("Index", BuildDashboardModel());
        }

        private AdminDashBoard BuildDashboardModel()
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
            return model;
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

        [HttpGet]
        public ActionResult Form(string type, string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                return View("Form", BuildForm(db, type, id));
            }
        }

        [HttpPost]
        public ActionResult Save(string type, string id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                try
                {
                    SaveForm(db, type, id);
                    db.SaveChanges();
                    return RedirectToAction(ListAction(type));
                }
                catch (Exception ex)
                {
                    AdminFormViewModel form = BuildForm(db, type, id);
                    form.ErrorMessage = "Không thể lưu dữ liệu. Vui lòng kiểm tra các trường bắt buộc và mã dữ liệu có bị trùng hay không.";
                    return View("Form", form);
                }
            }
        }

        [HttpPost]
        public ActionResult Delete(string type, string id)
        {
            try
            {
                using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
                {
                    if (type == "product") { var item = db.Products.Find(id); if (item != null) db.Products.Remove(item); }
                    else if (type == "category") { var item = db.Categories.Find(id); if (item != null) db.Categories.Remove(item); }
                    else if (type == "discount") { var item = db.Discounts.Find(id); if (item != null) db.Discounts.Remove(item); }
                    else if (type == "customer") { var item = db.Customers.Find(id); if (item != null) db.Customers.Remove(item); }
                    else if (type == "membership") { var item = db.Memberships.Find(id); if (item != null) db.Memberships.Remove(item); }
                    else if (type == "promotion") { var item = db.NewPromotions.Find(id); if (item != null) db.NewPromotions.Remove(item); }
                    else if (type == "faq") { var item = db.FAQs.Find(id); if (item != null) db.FAQs.Remove(item); }
                    else if (type == "job" && int.TryParse(id, out int jobId)) { var item = db.Jobs.Find(jobId); if (item != null) db.Jobs.Remove(item); }
                    else if (type == "store" && int.TryParse(id, out int storeId)) { var item = db.Stores.Find(storeId); if (item != null) db.Stores.Remove(item); }
                    else if (type == "account") { var item = db.Account_User.Find(id); if (item != null) db.Account_User.Remove(item); }
                    db.SaveChanges();
                }
                TempData["AdminMessage"] = "Đã xóa dữ liệu thành công.";
            }
            catch (Exception)
            {
                TempData["AdminError"] = "Không thể xóa bản ghi vì dữ liệu đang được sử dụng ở nơi khác. Bạn nên chuyển sang trạng thái ngừng hoạt động thay vì xóa.";
            }
            return RedirectToAction(ListAction(type));
        }

        private AdminFormViewModel BuildForm(Tra_LuoiDBContext db, string type, string id)
        {
            AdminFormViewModel form = new AdminFormViewModel { Type = type, Id = id, Title = (String.IsNullOrEmpty(id) ? "Thêm mới " : "Sửa ") + FormTitle(type), ReturnAction = ListAction(type) };
            if (type == "product")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Products.Find(id);
                AddField(form, "ProductID", "Mã sản phẩm", item == null ? "" : item.ProductID, "text", true, item != null);
                AddField(form, "ProductName", "Tên sản phẩm", item == null ? "" : item.ProductName, "text", true, false);
                AddField(form, "ProductPrice", "Giá sản phẩm", item == null ? "" : item.ProductPrice.ToString(), "number", true, false);
                AddField(form, "CatID", "Mã danh mục", item == null ? "" : item.CatID, "text", true, false);
                AddField(form, "ProductImage", "Đường dẫn hình ảnh", item == null ? "" : item.ProductImage, "text", false, false);
                AddField(form, "Description", "Mô tả", item == null ? "" : item.Description, "text", false, false);
                AddField(form, "IsAvailable", "Đang bán", item != null && item.IsAvailable == true ? "true" : "false", "checkbox", false, false);
                AddField(form, "IsActive", "Hoạt động", item != null && item.IsActive == true ? "true" : "false", "checkbox", false, false);
            }
            else if (type == "category")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Categories.Find(id);
                AddField(form, "CatID", "Mã danh mục", item == null ? "" : item.CatID, "text", true, item != null);
                AddField(form, "CatName", "Tên danh mục", item == null ? "" : item.CatName, "text", true, false);
            }
            else if (type == "discount")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Discounts.Find(id);
                AddField(form, "DiscountID", "Mã giảm giá", item == null ? "" : item.DiscountID, "text", true, item != null);
                AddField(form, "Code", "Mã hiển thị", item == null ? "" : item.Code, "text", true, false);
                AddField(form, "DiscountType", "Loại giảm", item == null ? "" : item.DiscountType, "text", true, false);
                AddField(form, "Value", "Giá trị giảm", item == null ? "" : item.Value.ToString(), "number", true, false);
                AddField(form, "MinOrderValue", "Giá trị đơn tối thiểu", item == null || !item.MinOrderValue.HasValue ? "" : item.MinOrderValue.Value.ToString(), "number", false, false);
                AddField(form, "StartDate", "Ngày bắt đầu", item == null ? "" : item.StartDate.ToString("yyyy-MM-dd"), "date", true, false);
                AddField(form, "EndDate", "Ngày kết thúc", item == null ? "" : item.EndDate.ToString("yyyy-MM-dd"), "date", true, false);
                AddField(form, "IsActive", "Đang hoạt động", item != null && item.IsActive == true ? "true" : "false", "checkbox", false, false);
            }
            else if (type == "customer")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Customers.Find(id);
                AddField(form, "CustomerID", "Mã khách hàng", item == null ? "" : item.CustomerID, "text", true, item != null);
                AddField(form, "FullName", "Họ tên", item == null ? "" : item.FullName, "text", true, false);
                AddField(form, "Phone", "Điện thoại", item == null ? "" : item.Phone, "text", true, false);
                AddField(form, "Email", "Email", item == null ? "" : item.Email, "email", false, false);
                AddField(form, "Address", "Địa chỉ", item == null ? "" : item.Address, "text", false, false);
            }
            else if (type == "membership")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Memberships.Find(id);
                AddField(form, "CustomerID", "Mã khách hàng", item == null ? "" : item.CustomerID, "text", true, item != null);
                AddField(form, "CurrentPoints", "Điểm hiện tại", item == null ? "0" : item.CurrentPoints.ToString(), "number", true, false);
                AddField(form, "TotalEarnedPoints", "Tổng điểm đã tích lũy", item == null ? "0" : item.TotalEarnedPoints.ToString(), "number", true, false);
            }
            else if (type == "promotion")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.NewPromotions.Find(id);
                AddField(form, "NewPromotion_Id", "Mã tin", item == null ? "" : item.NewPromotion_Id, "text", true, item != null);
                AddField(form, "Title", "Tiêu đề", item == null ? "" : item.Title, "text", true, false);
                AddField(form, "Type", "Loại nội dung", item == null ? "" : item.Type, "text", true, false);
                AddField(form, "Image_NewPromotion", "Đường dẫn hình ảnh", item == null ? "" : item.Image_NewPromotion, "text", false, false);
                AddField(form, "Description", "Mô tả", item == null ? "" : item.Description, "text", false, false);
            }
            else if (type == "faq")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.FAQs.Find(id);
                AddField(form, "FAQ_Id", "Mã FAQ", item == null ? "" : item.FAQ_Id, "text", true, item != null);
                AddField(form, "Title", "Câu hỏi", item == null ? "" : item.Title, "text", true, false);
                AddField(form, "CategoryID", "Mã danh mục FAQ", item == null ? "" : item.CategoryID, "text", false, false);
                AddField(form, "Description", "Nội dung trả lời", item == null ? "" : item.Description, "text", true, false);
            }
            else if (type == "job")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Jobs.Find(int.Parse(id));
                AddField(form, "Title", "Vị trí tuyển dụng", item == null ? "" : item.Title, "text", true, false);
                AddField(form, "Category", "Danh mục", item == null ? "" : item.Category, "text", false, false);
                AddField(form, "Employment_Type", "Loại hình", item == null ? "" : item.Employment_Type, "text", true, false);
                AddField(form, "Salary_min", "Lương tối thiểu", item == null ? "" : item.Salary_min.ToString(), "number", true, false);
                AddField(form, "Salary_max", "Lương tối đa", item == null ? "" : item.Salary_max.ToString(), "number", true, false);
                AddField(form, "Salary_Unit", "Đơn vị lương", item == null ? "" : item.Salary_Unit, "text", true, false);
                AddField(form, "Status", "Trạng thái", item == null ? "Đang tuyển" : item.Status, "text", true, false);
                AddField(form, "Description", "Mô tả", item == null ? "" : item.Description, "text", false, false);
                AddField(form, "Requirements", "Yêu cầu", item == null ? "" : item.Requirements, "text", false, false);
                AddField(form, "Benefits", "Quyền lợi", item == null ? "" : item.Benefits, "text", false, false);
            }
            else if (type == "store")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Stores.Find(int.Parse(id));
                AddField(form, "Store_Code", "Mã cửa hàng", item == null ? "" : item.Store_Code, "text", true, false);
                AddField(form, "Store_Name", "Tên cửa hàng", item == null ? "" : item.Store_Name, "text", true, false);
                AddField(form, "City", "Thành phố", item == null ? "" : item.City, "text", true, false);
                AddField(form, "District", "Quận", item == null ? "" : item.District, "text", false, false);
                AddField(form, "Address", "Địa chỉ", item == null ? "" : item.Address, "text", true, false);
                AddField(form, "Hotline", "Hotline", item == null ? "" : item.Hotline, "text", false, false);
            }
            else if (type == "account")
            {
                var item = String.IsNullOrEmpty(id) ? null : db.Account_User.Find(id);
                AddField(form, "Account_User_Id", "Mã tài khoản", item == null ? "" : item.Account_User_Id, "text", true, item != null);
                AddField(form, "UserName", "Tên đăng nhập", item == null ? "" : item.UserName, "text", true, false);
                AddField(form, "Password", "Mật khẩu", "", "password", String.IsNullOrEmpty(id), false);
            }
            return form;
        }

        public ActionResult Products(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Quản lý sản phẩm", Description = "Xem sản phẩm và bật/tắt trạng thái kinh doanh.", StatusType = "product", CrudType = "product" };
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
                var page = new AdminPageViewModel { Title = "Quản lý danh mục", Description = "Danh sách danh mục sản phẩm hiện có.", CrudType = "category" };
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
                var page = new AdminPageViewModel { Title = "Quản lý mã giảm giá", Description = "Theo dõi mã giảm giá và trạng thái áp dụng.", StatusType = "discount", CrudType = "discount" };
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
                var page = new AdminPageViewModel { Title = "Quản lý khách hàng", Description = "Thông tin liên hệ và lịch sử khách hàng.", CrudType = "customer" };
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
                var page = new AdminPageViewModel { Title = "Quản lý thành viên", Description = "Theo dõi điểm và thông tin thành viên.", CrudType = "membership" };
                page.Columns.AddRange(new[] { "Mã khách hàng", "Thành viên", "Điểm hiện tại", "Tổng điểm", "Ngày tạo" });
                page.Rows = db.Memberships.ToList().Select(m => Row(m.CustomerID, new[] { m.CustomerID, m.Customer == null ? "-" : m.Customer.FullName, m.CurrentPoints.ToString("N0"), m.TotalEarnedPoints.ToString("N0"), DateText(m.Created_At) }, null, false)).ToList();
                page.SelectedRow = page.Rows.FirstOrDefault(r => r.Id == id);
                return View("Memberships", page);
            }
        }

        public ActionResult Reports()
        {
            return View("Reports", BuildDashboardModel());
        }

        public ActionResult Promotions(string id = null)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var page = new AdminPageViewModel { Title = "Tin tức & khuyến mãi", Description = "Quản lý nội dung tin tức và chương trình khuyến mãi.", CrudType = "promotion" };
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
                var page = new AdminPageViewModel { Title = "FAQ", Description = "Danh sách câu hỏi thường gặp và nội dung trả lời.", CrudType = "faq" };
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
                var page = new AdminPageViewModel { Title = "Tuyển dụng", Description = "Quản lý tin tuyển dụng và trạng thái hiển thị.", StatusType = "job", CrudType = "job" };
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
                var page = new AdminPageViewModel { Title = "Cửa hàng", Description = "Thông tin các cửa hàng của Trà Lười.", CrudType = "store" };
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
                var page = new AdminPageViewModel { Title = "Tài khoản và phân quyền", Description = "Danh sách tài khoản quản trị/người dùng trong hệ thống.", CrudType = "account" };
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

        private void SaveForm(Tra_LuoiDBContext db, string type, string id)
        {
            if (type == "product")
            {
                Product item = String.IsNullOrEmpty(id) ? new Product() : db.Products.Find(id);
                if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.ProductID = Required("ProductID");
                item.ProductName = Required("ProductName"); item.ProductPrice = DecimalValue("ProductPrice"); item.CatID = Required("CatID");
                item.ProductImage = Request.Form["ProductImage"]; item.Description = Request.Form["Description"];
                item.IsAvailable = BooleanValue("IsAvailable"); item.IsActive = BooleanValue("IsActive");
                if (String.IsNullOrEmpty(id)) db.Products.Add(item);
            }
            else if (type == "category")
            {
                Category item = String.IsNullOrEmpty(id) ? new Category() : db.Categories.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.CatID = Required("CatID"); item.CatName = Required("CatName"); if (String.IsNullOrEmpty(id)) db.Categories.Add(item);
            }
            else if (type == "discount")
            {
                Discount item = String.IsNullOrEmpty(id) ? new Discount() : db.Discounts.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.DiscountID = Required("DiscountID"); item.Code = Required("Code"); item.DiscountType = Required("DiscountType"); item.Value = DecimalValue("Value"); item.MinOrderValue = NullableDecimal("MinOrderValue"); item.StartDate = DateValue("StartDate"); item.EndDate = DateValue("EndDate"); item.IsActive = BooleanValue("IsActive"); if (String.IsNullOrEmpty(id)) db.Discounts.Add(item);
            }
            else if (type == "customer")
            {
                Customer item = String.IsNullOrEmpty(id) ? new Customer() : db.Customers.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.CustomerID = Required("CustomerID"); item.FullName = Required("FullName"); item.Phone = Required("Phone"); item.Email = Request.Form["Email"]; item.Address = Request.Form["Address"]; if (String.IsNullOrEmpty(id)) db.Customers.Add(item);
            }
            else if (type == "membership")
            {
                Membership item = String.IsNullOrEmpty(id) ? new Membership() : db.Memberships.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.CustomerID = Required("CustomerID"); item.CurrentPoints = IntValue("CurrentPoints"); item.TotalEarnedPoints = IntValue("TotalEarnedPoints"); if (String.IsNullOrEmpty(id)) db.Memberships.Add(item);
            }
            else if (type == "promotion")
            {
                NewPromotion item = String.IsNullOrEmpty(id) ? new NewPromotion() : db.NewPromotions.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.NewPromotion_Id = Required("NewPromotion_Id"); item.Title = Required("Title"); item.Type = Required("Type"); item.Image_NewPromotion = Request.Form["Image_NewPromotion"]; item.Description = Request.Form["Description"]; if (String.IsNullOrEmpty(id)) db.NewPromotions.Add(item);
            }
            else if (type == "faq")
            {
                FAQ item = String.IsNullOrEmpty(id) ? new FAQ() : db.FAQs.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.FAQ_Id = Required("FAQ_Id"); item.Title = Required("Title"); item.CategoryID = Request.Form["CategoryID"]; item.Description = Required("Description"); if (String.IsNullOrEmpty(id)) db.FAQs.Add(item);
            }
            else if (type == "job")
            {
                Job item = String.IsNullOrEmpty(id) ? new Job { Created_At = DateTime.Now } : db.Jobs.Find(int.Parse(id)); if (item == null) throw new InvalidOperationException();
                item.Title = Required("Title"); item.Category = Request.Form["Category"]; item.Employment_Type = Required("Employment_Type"); item.Salary_min = DecimalValue("Salary_min"); item.Salary_max = DecimalValue("Salary_max"); item.Salary_Unit = Required("Salary_Unit"); item.Status = Required("Status"); item.Description = Request.Form["Description"]; item.Requirements = Request.Form["Requirements"]; item.Benefits = Request.Form["Benefits"]; if (String.IsNullOrEmpty(id)) db.Jobs.Add(item);
            }
            else if (type == "store")
            {
                Store item = String.IsNullOrEmpty(id) ? new Store() : db.Stores.Find(int.Parse(id)); if (item == null) throw new InvalidOperationException();
                item.Store_Code = Required("Store_Code"); item.Store_Name = Required("Store_Name"); item.City = Required("City"); item.District = Request.Form["District"]; item.Address = Required("Address"); item.Hotline = Request.Form["Hotline"]; if (String.IsNullOrEmpty(id)) db.Stores.Add(item);
            }
            else if (type == "account")
            {
                Account_User item = String.IsNullOrEmpty(id) ? new Account_User() : db.Account_User.Find(id); if (item == null) throw new InvalidOperationException();
                if (String.IsNullOrEmpty(id)) item.Account_User_Id = Required("Account_User_Id"); item.UserName = Required("UserName"); if (!String.IsNullOrEmpty(Request.Form["Password"])) item.Password = Request.Form["Password"]; if (String.IsNullOrEmpty(id)) db.Account_User.Add(item);
            }
        }

        private string Required(string name) { string value = Request.Form[name]; if (String.IsNullOrWhiteSpace(value)) throw new InvalidOperationException(); return value.Trim(); }
        private decimal DecimalValue(string name) { decimal value; if (!Decimal.TryParse(Request.Form[name], out value)) throw new InvalidOperationException(); return value; }
        private decimal? NullableDecimal(string name) { string value = Request.Form[name]; decimal parsed; return Decimal.TryParse(value, out parsed) ? (decimal?)parsed : null; }
        private int IntValue(string name) { int value; if (!Int32.TryParse(Request.Form[name], out value)) throw new InvalidOperationException(); return value; }
        private DateTime DateValue(string name) { DateTime value; if (!DateTime.TryParse(Request.Form[name], out value)) throw new InvalidOperationException(); return value; }
        private bool BooleanValue(string name) { return String.Equals(Request.Form[name], "true", StringComparison.OrdinalIgnoreCase) || Request.Form[name] == "on"; }
        private static void AddField(AdminFormViewModel form, string name, string label, string value, string inputType, bool required, bool readOnly) { form.Fields.Add(new AdminFormFieldViewModel { Name = name, Label = label, Value = value, InputType = inputType, Required = required, ReadOnly = readOnly }); }
        private static string FormTitle(string type) { return type == "product" ? "sản phẩm" : type == "category" ? "danh mục" : type == "discount" ? "mã giảm giá" : type == "customer" ? "khách hàng" : type == "membership" ? "thành viên" : type == "promotion" ? "tin tức/khuyến mãi" : type == "faq" ? "FAQ" : type == "job" ? "tin tuyển dụng" : type == "store" ? "cửa hàng" : "tài khoản"; }
        private static string ListAction(string type) { return type == "product" ? "Products" : type == "category" ? "Categories" : type == "discount" ? "Discounts" : type == "customer" ? "Customers" : type == "membership" ? "Memberships" : type == "promotion" ? "Promotions" : type == "faq" ? "FAQs" : type == "job" ? "Recruitment" : type == "store" ? "Stores" : "Accounts"; }

        private static string DateText(DateTime? date) { return date.HasValue ? date.Value.ToString("dd/MM/yyyy HH:mm") : "-"; }
        private static string StatusClass(string status) { return status == "Đã giao" || status == "Đã thanh toán" || status == "Đang hoạt động" ? "success" : status == "Đã hủy" ? "danger" : "warning"; }
        private static string StatusColor(string status) { return status == "Đã giao" ? "#198754" : status == "Đã hủy" ? "#dc3545" : "#d39e00"; }
        private static string DonutStyle(IEnumerable<AdminOrderStatusViewModel> statuses) { return "background: conic-gradient(" + string.Join(", ", statuses.Select(s => s.Color + " 0 " + s.Percentage.ToString("0.#") + "%")) + ");"; }
    }
}