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
                    if(id == null)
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

                // Lấy danh sách Topping của riêng món này
                var toppings = db.Product_Topping
                                 .Where(pt => pt.ProductID == id && pt.Topping.IsAvailable != false)
                                 .Select(pt => pt.Topping)
                                 .ToList();

                // Nếu món chưa gắn topping riêng, lấy tạm toàn bộ bảng Topping để test
                if (!toppings.Any())
                {
                    toppings = db.Toppings.Where(t => t.IsAvailable != false).ToList();
                }

                ViewBag.Toppings = toppings;

                return View(product);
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