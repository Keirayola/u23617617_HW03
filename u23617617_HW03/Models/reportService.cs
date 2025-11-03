using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using u23617617_HW03.Models;
using static u23617617_HW03.Models.report;

namespace u23617617_HW03.Models
{
    public class reportService
    {
        public static List<CustomerOrderReportSeries> GenerateCustomerOrderReportSeries()
        {
            using (var db = new BikeStoresEntities())
            {
                var query = db.orders
                    .GroupBy(o => new
                    {
                        o.customer.customer_id,
                        CustomerName = o.customer.first_name + " " + o.customer.last_name,
                        Period = new DateTime(o.order_date.Year, o.order_date.Month, 1) // monthly
                    })
                    .Select(g => new CustomerOrderReport
                    {
                        CustomerName = g.Key.CustomerName,
                        Period = g.Key.Period,
                        TotalOrders = g.Count()
                    })
                    .OrderBy(r => r.Period)
                    .ThenBy(r => r.CustomerName)
                    .ToList();

                
                var series = query
                    .GroupBy(r => r.CustomerName)
                    .Select(g => new CustomerOrderReportSeries
                    {
                        CustomerName = g.Key,
                        Orders = g.ToList()
                    })
                    .ToList();

                return series;
            }
        }
    }



}
