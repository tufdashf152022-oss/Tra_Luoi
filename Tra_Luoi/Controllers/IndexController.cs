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

        // Action AJAX cắt trang sản phẩm trả về PartialView (Chuẩn Slide Trang 20 của thầy)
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

                // Chia đều tổng số món thành tối đa 3 trang
                int pageSize = (int)Math.Ceiling(list.Count / 3.0);
                if (pageSize < 1) pageSize = 1;

                ViewBag.PageCount = Math.Min(3, (int)Math.Ceiling((double)list.Count / pageSize));
                ViewBag.CurrentPage = pageNo;

                List<Product> model = list.Skip(pageNo * pageSize).Take(pageSize).ToList();
                return PartialView("_MenuPartial", model);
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
                // 1. Lấy danh sách từ bảng trung gian theo mã sản phẩm
                List<Product_Topping> productToppings = db.Product_Topping.Where(pt => pt.ProductID == id).ToList();

                // 2. Tạo danh sách kết quả để trả về JSON (tránh lỗi vòng lặp khóa ngoại của .edmx)
                var result = new List<object>();

                foreach (Product_Topping item in productToppings)
                {
                    Topping tp = db.Toppings.FirstOrDefault(t => t.ToppingID == item.ToppingID && t.IsAvailable == true);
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
