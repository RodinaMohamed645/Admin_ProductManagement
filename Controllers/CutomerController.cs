using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using product_UserMangement.Models;
using product_UserMangement.Repositry;

namespace product_UserMangement.Controllers
{
    public class CutomerController : Controller
    {
        private readonly GenericRepository<Customer> genericRepository;

        public CutomerController(GenericRepository<Customer> _genericRepository)
        {
            genericRepository = _genericRepository;
        }
        // GET: Cutomer
        public async Task<IActionResult> Index()
        {
            var customers = await genericRepository.GetAllAsync();
            return View(customers);
        }

        // GET: Cutomer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await genericRepository.GetByIdAsync(id);
            return View(customer);
        }

        // GET: Cutomer/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Cutomer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(customer);
                }

                await genericRepository.AddAsync(customer);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Cutomer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {

            var customer = await genericRepository.GetByIdAsync(id);

            return View(customer);
        }

        // POST: Cutomer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(customer);
                }
                genericRepository.Update(customer);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Cutomer/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await genericRepository.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Cutomer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                var customer = await genericRepository.GetByIdAsync(id);
                
                
                    genericRepository.Delete(customer);
                    await genericRepository.SaveAsync();
                    return RedirectToAction(nameof(Index));
                

               
            }
            catch
            {
                return View();
            }
        }
    }
}
