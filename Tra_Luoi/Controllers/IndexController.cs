using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tra_Luoi.Models;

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
                List<Product> products;
                if (id == null)
                {
                    products = db.Products.ToList();
                }
                else
                {
                    products = db.Products.Where(p => p.CatID == id).ToList();
                }

                return View(products);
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
            Tra_LuoiDBContext db = new Tra_LuoiDBContext();
            List<NewPromotion> NewsPromtion = db.NewPromotions.ToList();
            return View(NewsPromtion);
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
        public ActionResult FAQ()
        {
            return View();
        }
        public ActionResult News()
        {
            return View();
        }
        public ActionResult Employees()
        {
            return View();
        }
    }
}
