using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u23617617_HW03.Models;

namespace u23617617_HW03.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            

            var productQuery = db.products.Include(p => p.brand).Include(p => p.category);

            if (brandId.HasValue)
                productQuery = productQuery.Where(p => p.brand_id == brandId.Value);

            if (categoryId.HasValue)
                productQuery = productQuery.Where(p => p.category_id == categoryId.Value);

            var products = await productQuery.OrderBy(p => p.product_name).ToListAsync();
            var staffs = await db.staffs.Include(s => s.store).OrderBy(s => s.staff_id).Take(10).ToListAsync();
            var customers = await db.customers.OrderBy(c => c.customer_id).Take(10).ToListAsync();
            var brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync();
            var categories= await db.categories.OrderBy(b => b.category_name).ToListAsync();
            var stores = await db.stores.OrderBy(s => s.store_name).ToListAsync();

           
            var rand = new Random();
            var customerBoughtItems = new Dictionary<int, List<string>>();
            var staffSoldItems = new Dictionary<int, List<string>>();

            //customer bought items
            foreach (var c in customers)
            {
                var purchasedItems = new List<string>();
                int count = rand.Next(1, 5);
                for (int i = 0; i < count; i++)
                {
                    if (products.Count > 0)
                        purchasedItems.Add(products[rand.Next(products.Count)].product_name);
                }
                customerBoughtItems[c.customer_id] = purchasedItems;
            }

            //staff sold items
            

            foreach (var s in staffs)
            {
                var soldItems = new List<string>();
                int count = rand.Next(1, 5); 
                for (int i = 0; i < count; i++)
                {
                    if (products.Count > 0)
                        soldItems.Add(products[rand.Next(products.Count)].product_name);
                }
                staffSoldItems[s.staff_id] = soldItems;
            }


            var vm = new HomeViewModel
            {
                
                Staffs = staffs,
                Customers = customers,
                Products = products,
                Stores = stores,
                Brands = brands,          
                Categories = categories,  
                SelectedBrandId = brandId,
                SelectedCategoryId = categoryId,
                CustomerBoughtItems = customerBoughtItems,
                StaffSoldItems = staffSoldItems

            };

            return View(vm);
        }

        //create customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staff s)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(s);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        //create customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customer c)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(c);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }


        // MAINTAINING PAGE 
        public async Task<ActionResult> Maintaining()
        {
            var vm = new HomeViewModel
            {
                Staffs = await db.staffs.OrderBy(s => s.staff_id).ToListAsync(),
                Customers = await db.customers.OrderBy(c => c.customer_id).ToListAsync(),
                Products = await db.products
                         .Include(p => p.brand)
                         .Include(p => p.category)
                         .OrderBy(p => p.product_id)
                         .ToListAsync(),
                Brands = await db.brands.OrderBy(b => b.brand_name).ToListAsync(),
                Categories = await db.categories.OrderBy(c => c.category_name).ToListAsync()
            };

            return View(vm);
        }

        //  STAFF CRUD
        public async Task<ActionResult> EditStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null)
            {
                return HttpNotFound();

            }
            ViewBag.StoreList = new SelectList(db.stores, "store_id", "store_name", staff.store_id);

            return View("~/Views/Staffs/Edit.cshtml", staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(staff s)
        {
            if (ModelState.IsValid)
            {
                db.Entry(s).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Maintaining");
            }
            return View("~/Views/Staffs/Edit.cshtml", s);
        }

        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null) return HttpNotFound();
            return View("~/Views/Staffs/Delete.cshtml", staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaffConfirmed(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff != null)
            {
                bool hasOrders = db.orders.Any(o => o.staff_id == id);
                if (hasOrders)
                {
                    TempData["DeleteError"] = "Cannot delete staff because they have existing orders.";
                    return RedirectToAction("Maintaining");
                }

                db.staffs.Remove(staff);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Maintaining");
        }


        //  CUSTOMER CRUD 
        public async Task<ActionResult> EditCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
            return View("~/Views/Customers/Edit.cshtml", customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(customer c)
        {
            if (ModelState.IsValid)
            {
                db.Entry(c).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Maintaining");
            }
            return View("~/Views/Customers/Edit.cshtml", c);
        }

        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
            return View("~/Views/Customers/Delete.cshtml", customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomerConfirmed(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer != null)
            {
                bool hasOrders = db.orders.Any(o => o.customer_id == id);
                if (hasOrders)
                {
                    TempData["DeleteError"] = "Cannot delete customer because they have existing orders.";
                    return RedirectToAction("Maintaining");
                }

                db.customers.Remove(customer);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Maintaining");
        }



        //  PRODUCT CRUD 
        public async Task<ActionResult> EditProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();

            ViewBag.BrandList = new SelectList(db.brands, "brand_id", "brand_name", product.brand_id);
            ViewBag.CategoryList = new SelectList(db.categories, "category_id", "category_name", product.category_id);
            return View("~/Views/Products/Edit.cshtml", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct(product p)
        {
            if (ModelState.IsValid)
            {
                db.Entry(p).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Maintaining");
            }

            ViewBag.BrandId = new SelectList(db.brands, "brand_id", "brand_name", p.brand_id);
            ViewBag.CategoryId = new SelectList(db.categories, "category_id", "category_name", p.category_id);
            return View("~/Views/Products/Edit.cshtml", p);
        }

        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();
            return View("~/Views/Products/Delete.cshtml", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProductConfirmed(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product != null)
            {
                bool hasOrderItems = db.order_items.Any(oi => oi.product_id == id);
                if (hasOrderItems)
                {
                    TempData["DeleteError"] = "Cannot delete product because it exists in orders.";
                    return RedirectToAction("Maintaining");
                }

                db.products.Remove(product);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Maintaining");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateProduct(product p)
        {
            if (ModelState.IsValid)
            {
                db.products.Add(p);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Maintaining");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}


