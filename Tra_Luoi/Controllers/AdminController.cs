using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            AdminDashBoard model = new AdminDashBoard();

            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                model.TotalCustomers = db.Customers.Count();
                model.TotalProducts = db.Products.Count();
                model.TotalOrders = db.Orders.Count();
                model.TotalRevenue = db.Orders
                    .Where(o => o.PaymentStatus == "Đã thanh toán")
                    .Select(o => (decimal?)o.TotalAmount)
                    .Sum() ?? 0;
            }
            return View("Index", model);
        }
    }
}

