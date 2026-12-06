
using System;
using System.Linq;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminReportController : Controller
    {
        // GET: AdminReport/Index
        public ActionResult Index()
        {
            ViewBag.PageName = "Thống kê báo cáo";
            ViewBag.Title = "Thống kê báo cáo";

            return View("~/Views/AdminReport/Index.cshtml");
        }

        // GET: AdminReport/GetSummary
        // AJAX: Lấy số liệu tổng quan
        [HttpGet]
        public ActionResult GetSummary()
        {
            using (Tra_LuoiDBContext db = new Tra_LuoiDBContext())
            {
                var result = new
                {
                    TotalOrders = db.Orders.Count(),
                    TotalProducts = db.Products.Count(),
                    TotalCustomers = db.Customers.Count(),
                    TotalMembers = db.Memberships.Count()
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
