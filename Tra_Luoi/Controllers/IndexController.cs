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
                List<Product_Topping> productToppings = db.Product_Topping.Where(pt => pt.ProductID == id).ToList();
                var result = new List<object>();

                foreach (Product_Topping item in productToppings)
                {
                    Topping tp = db.Toppings.FirstOrDefault(t => t.ToppingID == item.ToppingID && (t.IsAvailable == true || t.IsAvailable == null));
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

                // Nếu món này chưa có dữ liệu trong Product_Topping thì lấy tất cả Topping có sẵn
                if (result.Count == 0)
                {
                    var allToppings = db.Toppings.Where(t => t.IsAvailable == true || t.IsAvailable == null).ToList();
                    foreach (var tp in allToppings)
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
        public JsonResult RegisterAjax(string fullName, string phone, string email, string userName, string password)
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                Account_User checkExist = db.Account_User.FirstOrDefault(a => a.UserName == userName);
                if (checkExist != null)
                {
                    return Json(new { success = false, message = "Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!" });
                }

                string code = DateTime.Now.ToString("ddHHmmss");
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
                    Email = email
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

                db.SaveChanges();

                Session["Account"] = newAcc;
                Session["Customer"] = newCus;
                Session["Points"] = 0;
                Session["IsGuest"] = false;

                return Json(new { success = true, redirectUrl = Url.Action("Menu", "Index") });
            }
        }

        // Dành cho khách lớn tuổi / trẻ nhỏ quét mã QR mua ngay (Không tích điểm)
        public ActionResult QuickOrder()
        {
            Session["Account"] = null;
            Session["Customer"] = null;
            Session["Points"] = 0;
            Session["IsGuest"] = true;

            return RedirectToAction("Menu", "Index");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Index");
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
}