using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using product_UserMangement.Data;
using product_UserMangement.Models;
using product_UserMangement.Repositry;

namespace product_UserMangement.Controllers
{
    public class InoviceController : Controller
    {
        private readonly UserManager<Admin> userManager;
        private readonly ApplicationDbContext context;
        public InoviceController(ApplicationDbContext _context, UserManager<Admin> _userManager)
        {
            context = _context;
            userManager= _userManager;
        }
        public async Task<IActionResult> CustomersWithInvoices()
        {
            var adminId = userManager.GetUserId(User);

            var customers = await context.Customers
                .Where(c => c.AdminId == adminId)
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.InvoiceItems)
                        .ThenInclude(ii => ii.Product)
                .ToListAsync();

            return View(customers);
        }



        // GET: InoviceController
        public ActionResult Index()
        {   

            return View();
        }

        // GET: InoviceController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: InoviceController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InoviceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InoviceController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InoviceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InoviceController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InoviceController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
