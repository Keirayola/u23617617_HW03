using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23617617_HW03.Models
{
    public class report
    {
        // Represents orders for a single customer in a month
        public class CustomerOrderReport
        {
            public string CustomerName { get; set; }
            public DateTime Period { get; set; } 
            public int TotalOrders { get; set; }
        }

        // Series for multiple customers 
        public class CustomerOrderReportSeries
        {
            public string CustomerName { get; set; }
            public List<CustomerOrderReport> Orders { get; set; }

            public CustomerOrderReportSeries()
            {
                Orders = new List<CustomerOrderReport>();
            }
        }
    }
}