
using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tra_Luoi.Models;
using Tra_Luoi.ViewModels;

namespace Tra_Luoi.Controllers
{
    public class MenuController : Controller
    {
        // GET: Menu
        public ActionResult Caphe()
        {
            return View();
        }

        public ActionResult epdau()
        {
            return View();
        }

        // Chi tiết sản phẩm ép dâu tằm
        public ActionResult epdautam()
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                // Tìm sản phẩm Mulberry Juice
                var product = db.Products
                    .FirstOrDefault(x => x.ProductName == "Mulberry Juice");

                // Kiểm tra sản phẩm có tồn tại không
                if (product == null)
                {
                    return HttpNotFound(
                        "Không tìm thấy sản phẩm Mulberry Juice."
                    );
                }

                // Lấy danh sách topping liên kết với sản phẩm
                // Chỉ lấy topping đang được bán
                var toppings = db.Product_Topping
                    .Where(x => x.ProductID == product.ProductID
                             && x.Topping.IsAvailable == true)
                    .Select(x => x.Topping)
                    .ToList();

                // Truyền dữ liệu sang ViewModel
                var model = new ProductDetailViewModel
                {
                    Product = product,
                    Toppings = toppings
                };

                return View(model);
            }
        }

        public ActionResult sinhtobo()
        {
            return View();
        }

        public ActionResult trasua()
        {
            return View();
        }

        public ActionResult travaivixa()
        {
            return View();
        }
    }
}
