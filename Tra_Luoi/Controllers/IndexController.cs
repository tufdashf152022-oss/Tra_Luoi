using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tra_Luoi.Models;
using System.Data.Entity;

namespace Tra_Luoi.Controllers
{
    public class IndexController : Controller
    {
        // GET: Index
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        public ActionResult Disan()
        {
            return View();
        }
        public ActionResult Menu(String id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                // Lấy danh sách loại thức uống cho cột phân loại bên góc trái
                ViewBag.Categories = db.Categories.ToList();
                ViewBag.SelectedCatID = id;
                return View();
            }
        }

        // Action AJAX cắt trang sản phẩm trả về PartialView 

        public ActionResult LoadMenu(string catId = "", int pageNo = 0)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                List<Product> list;

                if (string.IsNullOrEmpty(catId))
                {
                    list = db.Products.ToList();
                }
                else
                {
                    list = db.Products.Where(p => p.CatID == catId).ToList();
                }

                // Mỗi trang hiển thị 6 sản phẩm
                int pageSize = 6;

                // Tính tổng số trang
                ViewBag.PageCount = (int)Math.Ceiling((double)list.Count / pageSize);

                // Kiểm tra số trang
                if (pageNo < 0)
                {
                    pageNo = 0;
                }

                if (ViewBag.PageCount > 0 && pageNo >= ViewBag.PageCount)
                {
                    pageNo = ViewBag.PageCount - 1;
                }

                ViewBag.CurrentPage = pageNo;

                // Lấy sản phẩm theo trang
                List<Product> model = list
                    .Skip(pageNo * pageSize)
                    .Take(pageSize)
                    .ToList();

                return PartialView("_Categoties", model);
            }
        }


        public ActionResult DetailsProducts(string id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Product product = db.Products.FirstOrDefault(p => p.ProductID == id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                return View(product);
            }
        }

        // Action dành riêng cho AJAX gọi lấy danh sách Topping 
        public ActionResult GetToppings(string id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                List<Product_Topping> productToppings = db.Product_Topping
                    .Where(pt => pt.ProductID == id)
                    .ToList();

                var result = new List<object>();

                foreach (Product_Topping item in productToppings)
                {
                    Topping tp = db.Toppings.FirstOrDefault(t =>
                        t.ToppingID == item.ToppingID &&
                        (t.IsAvailable == true || t.IsAvailable == null));

                    if (tp != null)
                    {
                        result.Add(new
                        {
                            Id = tp.ToppingID,
                            Name = tp.ToppingName,
                            Price = tp.Price
                        });
                    }
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        // ==========================================
        // ĐĂNG NHẬP / ĐĂNG KÝ / QUÉT MÃ QR MUA NGAY
        // ==========================================

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public JsonResult LoginAjax(string userName, string password)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Account_User acc = db.Account_User.FirstOrDefault(a => a.UserName == userName && a.Password == password);
                if (acc == null)
                {
                    return Json(new { success = false, message = "Tên đăng nhập hoặc mật khẩu không đúng!" });
                }

                Customer cus = db.Customers.FirstOrDefault(c => c.Account_User_Id == acc.Account_User_Id);
                Membership mem = cus != null ? db.Memberships.FirstOrDefault(m => m.CustomerID == cus.CustomerID) : null;

                Session["Account"] = acc;
                Session["Customer"] = cus;
                Session["Points"] = mem != null ? mem.CurrentPoints : 0;
                Session["IsGuest"] = false;

                return Json(new { success = true, redirectUrl = Url.Action("Menu", "Index") });
            }
        }

        [HttpPost]
        public ActionResult RegisterAjax(string fullName, string phone, string email, string userName, string password)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Account_User checkExist = db.Account_User
                .FirstOrDefault(a => a.UserName == userName);

                if (checkExist != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!"
                    });
                }
                Customer checkPhone = db.Customers
    .FirstOrDefault(c => c.Phone == phone);

                if (checkPhone != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Số điện thoại này đã được sử dụng, vui lòng nhập số khác!"
                    });
                }
                if (!string.IsNullOrWhiteSpace(email))
                {
                    Customer checkEmail = db.Customers
                        .FirstOrDefault(c => c.Email == email);

                    if (checkEmail != null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Email này đã được sử dụng, vui lòng nhập email khác!"
                        });
                    }
                }
                string code = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();

                string accId = "ACC" + code;
                string cusId = "CUS" + code;

                // 1. Lưu vào bảng Account_User
                Account_User newAcc = new Account_User
                {
                    Account_User_Id = accId,
                    UserName = userName,
                    Password = password,
                    Created_At = DateTime.Now
                };
                db.Account_User.Add(newAcc);

                // 2. Lưu vào bảng Customer
                Customer newCus = new Customer
                {
                    CustomerID = cusId,
                    Account_User_Id = accId,
                    FullName = fullName,
                    Phone = phone,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email
                };
                db.Customers.Add(newCus);

                // 3. Khởi tạo thẻ thành viên 0 điểm trong bảng Membership
                Membership newMem = new Membership
                {
                    CustomerID = cusId,
                    CurrentPoints = 0,
                    TotalEarnedPoints = 0,
                    Created_At = DateTime.Now
                };
                db.Memberships.Add(newMem);

                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    var errors = ex.EntityValidationErrors
                        .SelectMany(e => e.ValidationErrors)
                        .Select(e => "Thuộc tính: " + e.PropertyName
                                   + " | Lỗi: " + e.ErrorMessage);

                    return Json(new
                    {
                        success = false,
                        message = string.Join("\n", errors)
                    });
                }

                Session["Account"] = newAcc;
                Session["Customer"] = newCus;
                Session["Points"] = 0;

                return Json(new { success = true, redirectUrl = Url.Action("Menu", "Index") }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Index");
        }
        // ==========================================
        // GIỎ HÀNG & THANH TOÁN QR
        // ==========================================

        [HttpGet]
        public ActionResult Cart()
        {
            return View();
        }

        [HttpPost]

        public ActionResult CheckoutAjax(CheckoutRequest req)
        {
            // 1. Kiểm tra giỏ hàng
            if (req == null || req.Items == null || req.Items.Count == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Giỏ hàng của bạn đang trống!"
                });
            }

            // 2. Kiểm tra thông tin khách hàng
            if (string.IsNullOrWhiteSpace(req.CustomerPhone))
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập số điện thoại!"
                });
            }

            if (req.CustomerPhone.Length > 20)
            {
                return Json(new
                {
                    success = false,
                    message = "Số điện thoại không được vượt quá 20 ký tự!"
                });
            }

            if (req.CustomerName != null && req.CustomerName.Length > 50)
            {
                return Json(new
                {
                    success = false,
                    message = "Tên khách hàng không được vượt quá 50 ký tự!"
                });
            }

            if (req.TotalAmount <= 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Tổng tiền đơn hàng không hợp lệ!"
                });
            }

            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Customer cus = Session["Customer"] as Customer;

                // 3. Tạo mã đơn hàng gồm 5 ký tự
                string orderId = "O" +
                    Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();

                string code = DateTime.Now.ToString("yyyyMMddHHmmss");

                // 4. Tạo đơn hàng
                Order newOrder = new Order
                {
                    OrderID = orderId,
                    OrderCode = "DH" + code,
                    OrderDate = DateTime.Now,
                    PaymentMethod = "Chuyển khoản QR",
                    PaymentStatus = "Đã thanh toán",
                    SubTotal = req.TotalAmount,
                    TotalAmount = req.TotalAmount,
                    Status = "Đang chuẩn bị",

                    CustomerName = string.IsNullOrWhiteSpace(req.CustomerName)
                        ? "Khách vãng lai"
                        : req.CustomerName,

                    CustomerPhone = req.CustomerPhone,
                    CustomerEmail = req.CustomerEmail,
                    CustomerAddress = req.CustomerAddress,
                    Note = req.Note,
                    CustomerID = cus != null ? cus.CustomerID : null
                };

                db.Orders.Add(newOrder);

                // 5. Lưu chi tiết đơn hàng và topping
                foreach (var item in req.Items)
                {
                    // OrderDetailID tối đa 20 ký tự
                    string detailId = Guid.NewGuid()
                        .ToString("N")
                        .Substring(0, 20)
                        .ToUpper();

                    // Kiểm tra sản phẩm
                    Product product = db.Products.FirstOrDefault(
                        p => p.ProductID == item.ProductId
                    );

                    if (product == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Sản phẩm không tồn tại!"
                        });
                    }

                    if (item.Quantity <= 0 || item.UnitPrice < 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Thông tin số lượng hoặc giá sản phẩm không hợp lệ!"
                        });
                    }

                    OrderDetail detail = new OrderDetail
                    {
                        OrderDetailID = detailId,
                        OrderID = orderId,
                        ProductID = item.ProductId,
                        UnitPrice = item.UnitPrice,
                        Size = item.Size,
                        Quantity = item.Quantity,
                        IceLevel = NormalizeLevel(item.IceLevel),
                        SugarLevel = "Vừa"
                    };

                    db.OrderDetails.Add(detail);

                    // Lưu topping
                    if (item.Toppings != null)
                    {
                        foreach (var tp in item.Toppings)
                        {
                            Topping topping = db.Toppings.FirstOrDefault(
                                t => t.ToppingID == tp.Id &&
                                (t.IsAvailable == true || t.IsAvailable == null)
                            );

                            if (topping == null)
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = "Topping không tồn tại hoặc đã ngừng bán!"
                                });
                            }

                            OrderDetail_Topping odTp = new OrderDetail_Topping
                            {
                                // OrderDetail_ToppingID char(7)
                                OrderDetail_ToppingID = "T" +
                                    Guid.NewGuid().ToString("N")
                                    .Substring(0, 6).ToUpper(),

                                OrderDetailID = detailId,
                                ToppingID = topping.ToppingID,
                                Price = topping.Price
                            };

                            db.OrderDetail_Topping.Add(odTp);
                        }
                    }
                }

                // 6. Cộng điểm thành viên
                int earnedPoints = 0;

                Membership mem = null;

                if (cus != null)
                {
                    mem = db.Memberships.FirstOrDefault(
                        m => m.CustomerID == cus.CustomerID
                    );

                    if (mem != null)
                    {
                        earnedPoints = (int)(req.TotalAmount / 10000);

                        if (earnedPoints > 0)
                        {
                            mem.CurrentPoints += earnedPoints;
                            mem.TotalEarnedPoints += earnedPoints;
                        }
                    }
                }

                // 7. Lưu tất cả dữ liệu
                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    List<string> errors = new List<string>();

                    foreach (var entityError in ex.EntityValidationErrors)
                    {
                        string tableName =
                            entityError.Entry.Entity.GetType().Name;

                        foreach (var error in entityError.ValidationErrors)
                        {
                            errors.Add(
                                "Bảng: " + tableName +
                                " | Thuộc tính: " + error.PropertyName +
                                " | Lỗi: " + error.ErrorMessage
                            );
                        }
                    }

                    return Json(new
                    {
                        success = false,
                        message = string.Join(" ; ", errors)
                    });
                }

                // 8. Cập nhật Session sau khi lưu thành công
                if (mem != null)
                {
                    Session["Points"] = mem.CurrentPoints;
                }

                return Json(new
                {
                    success = true,
                    orderCode = newOrder.OrderCode,
                    earnedPoints = earnedPoints,
                    isMember = (cus != null)
                });
            }
        }
        private string NormalizeLevel(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Vừa";

            switch (value.Trim())
            {
                case "Không đá":
                case "Không đường":
                    return "Không";

                case "Ít đá":
                case "Ít đường":
                    return "Ít";

                case "Bình thường":
                case "Đá bình thường":
                case "Đường bình thường":
                    return "Vừa";

                case "Nhiều đá":
                case "Nhiều đường":
                    return "Nhiều";

                default:
                    return value.Trim();
            }
        }


        // ==========================================

        public ActionResult NewPromotion()
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                List<NewPromotion> NewsPromtion = db.NewPromotions
                    .Include("Detail_News")
                    .ToList();

                return View(NewsPromtion);
            }
        }
        public ActionResult DetailPromotion(String id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Detail_News detailNews = db.Detail_News
                    .Include("NewPromotion")
                    .FirstOrDefault(p => p.Detail_News_ID == id);

                if (detailNews == null)
                {
                    return HttpNotFound();
                }

                return View(detailNews);
            }
        }
        public ActionResult Store()
        {
            return View();
        }
        public ActionResult Recruiment()
        {
            var db = new Tra_LuoiDBContext();
            List<Job_Stores> jobs = db.Job_Stores.ToList();
            return View(jobs);
        }
        public ActionResult Contact()
        {
            return View();
        }
        public ActionResult FAQ(String id)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var faq = db.FAQs.Include(f => f.FAQ_Category).ToList();
                return View(faq);
            }
        }
        public ActionResult GetFAQ(string searchName)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var faq = db.FAQs.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchName))
                {
                    searchName = searchName.Trim();

                    faq = faq.Where(f =>
                        f.Title.Contains(searchName) ||
                        f.Description.Contains(searchName));
                }

                var results = faq.Select(f => new
                {
                    f.FAQ_Id,
                    f.Title,
                    f.Description,
                    f.CategoryID,
                    CategoryName = f.FAQ_Category.CategoryName
                }).ToList();

                return Json(new
                {
                    Data = results,
                    TotalItems = results.Count
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Employees()
        {
            return View();
        }
    }
    public class CheckoutRequest
    {
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }
        public string Note { get; set; }
        public decimal TotalAmount { get; set; }
        public String DiscountCode { get; set; }
        public List<CartItemDto> Items { get; set; }
    }

    public class CartItemDto
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Size { get; set; }
        public string IceLevel { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<CartToppingDto> Toppings { get; set; }
    }

    public class CartToppingDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

}
