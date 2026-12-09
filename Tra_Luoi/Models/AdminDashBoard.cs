using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tra_Luoi.Models
{
    public class AdminDashBoard
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }

        public string OrderStatusTotalLabel { get; set; }
        public string DonutChartStyle { get; set; }

        public List<AdminRecentOrderViewModel> RecentOrders { get; set; }
        public List<AdminBestSellingViewModel> BestSellingProducts { get; set; }
        public List<AdminOrderStatusViewModel> OrderStatuses { get; set; }

        public AdminDashBoard()
        {
            RecentOrders = new List<AdminRecentOrderViewModel>();
            BestSellingProducts = new List<AdminBestSellingViewModel>();
            OrderStatuses = new List<AdminOrderStatusViewModel>();
        }
    }

    public class AdminRecentOrderViewModel
    {
        public string OrderCode { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string StatusText { get; set; }
        public string StatusClass { get; set; }
        public string OrderDateText { get; set; }
    }

    public class AdminBestSellingViewModel
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }

    public class AdminOrderStatusViewModel
    {
        public string StatusText { get; set; }
        public string StatusClass { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
        public string Color { get; set; }
    }

    public class AdminPageViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string StatusType { get; set; }
        public string CrudType { get; set; }
        public List<string> Columns { get; set; }
        public List<AdminPageRowViewModel> Rows { get; set; }
        public AdminPageRowViewModel SelectedRow { get; set; }

        public AdminPageViewModel()
        {
            Columns = new List<string>();
            Rows = new List<AdminPageRowViewModel>();
        }
    }

    public class AdminPageRowViewModel
    {
        public string Id { get; set; }
        public List<string> Values { get; set; }
        public string Status { get; set; }
        public bool CanUpdateStatus { get; set; }
        public bool CanManage { get; set; }

        public AdminPageRowViewModel()
        {
            Values = new List<string>();
        }
    }

    public class AdminFormViewModel
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public string Id { get; set; }
        public string ReturnAction { get; set; }
        public string ErrorMessage { get; set; }
        public List<AdminFormFieldViewModel> Fields { get; set; }

        public AdminFormViewModel()
        {
            Fields = new List<AdminFormFieldViewModel>();
        }
    }

    public class AdminFormFieldViewModel
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public string Value { get; set; }
        public string InputType { get; set; }
        public bool Required { get; set; }
        public bool ReadOnly { get; set; }
    }
}