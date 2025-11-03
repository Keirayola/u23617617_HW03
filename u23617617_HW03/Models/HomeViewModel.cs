using System.Collections.Generic;
using u23617617_HW03.Models;

namespace u23617617_HW03.Models
{
    public class HomeViewModel
    {

        // Lists for dropdowns and tables
        public List<staff> Staffs { get; set; }
        public List<customer> Customers { get; set; }
        public List<product> Products { get; set; }
        public List<brand> Brands { get; set; }
        public List<category> Categories { get; set; }

        public List<store> Stores { get; set; }
        public int? SelectedBrandId { get; set; }
        public int? SelectedCategoryId { get; set; }

       
        public Dictionary<int, int> ProductSoldTotal { get; set; } 
        public Dictionary<int, List<string>> StaffSoldItems { get; set; } 
        public Dictionary<int, List<string>> CustomerBoughtItems { get; set; } 

       
    }
}
