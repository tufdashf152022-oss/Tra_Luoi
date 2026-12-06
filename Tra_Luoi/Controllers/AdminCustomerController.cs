
using System;
using System.Linq;
using System.Web.Mvc;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminCustomerController : Controller
    {
        private readonly Tra_LuoiDBContext db = new Tra_LuoiDBContext();

        // GET: AdminCustomer/Customers
        public ActionResult Customers(string search, int page = 1)
        {
            int pageSize = 10;

            var customers = db.Customers.AsQueryable();

            // Tìm kiếm khách hàng
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                customers = customers.Where(c =>
                    c.CustomerID.Contains(search) ||
                    c.FullName.Contains(search) ||
                    c.Phone.Contains(search) ||
                    c.Email.Contains(search)
                );
            }

            // Tổng số khách hàng
            int totalCustomers = customers.Count();

            // Phân trang
            int totalPages = (int)Math.Ceiling(
                (double)totalCustomers / pageSize
            );

            page = Math.Max(1, page);

            if (totalPages > 0)
                page = Math.Min(page, totalPages);
            else
                page = 1;

            var customerList = customers
                .OrderBy(c => c.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.PageName = "Quản lý khách hàng";
            ViewBag.Title = "Quản lý khách hàng";

            return View("~/Views/AdminCustomer/Customers.cshtml", customerList);
        }

        // GET: AdminCustomer/CustomerDetail/id
        public ActionResult CustomerDetail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var customer = db.Customers
                .Include("Membership")
                .FirstOrDefault(c => c.CustomerID == id);

            if (customer == null)
                return HttpNotFound();

            ViewBag.PageName = "Chi tiết khách hàng";
            ViewBag.Title = "Chi tiết khách hàng";

            return View("~/Views/AdminCustomer/CustomerDetail.cshtml", customer);
        }

        // GET: AdminCustomer/Members
        public ActionResult Members(string search, int page = 1)
        {
            int pageSize = 10;

            var members = db.Memberships.AsQueryable();

            // Tìm kiếm thành viên
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                members = members.Where(m =>
                    m.CustomerID.Contains(search) ||
                    m.Customer.FullName.Contains(search) ||
                    m.Customer.Phone.Contains(search) ||
                    m.Customer.Email.Contains(search)
                );
            }

            // Tổng số thành viên
            int totalMembers = members.Count();

            // Phân trang
            int totalPages = (int)Math.Ceiling(
                (double)totalMembers / pageSize
            );

            page = Math.Max(1, page);

            if (totalPages > 0)
                page = Math.Min(page, totalPages);
            else
                page = 1;

            var memberList = members
                .OrderByDescending(m => m.CurrentPoints)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalMembers = totalMembers;
            ViewBag.PageName = "Quản lý thành viên";
            ViewBag.Title = "Quản lý thành viên";

            return View("~/Views/AdminCustomer/Members.cshtml", memberList);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
