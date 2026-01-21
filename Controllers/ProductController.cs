using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using product_UserMangement.Models;
using product_UserMangement.Repositry;

namespace product_UserMangement.Controllers
{
    
        public class ProductController : Controller
        {
            private readonly GenericRepository<Product> genericRepository;

            public ProductController(GenericRepository<Product> _genericRepository)
            {
                genericRepository = _genericRepository;
            }

            // GET: Product
            public async Task<IActionResult> Index()
            {
                var products = await genericRepository.GetAllAsync();
                return View(products);
            }

            // GET: Product/Details/5
            public async Task<IActionResult> Details(int id)
            {
                var product = await genericRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound();

                return View(product);
            }

            // GET: Product/Create
            public ActionResult Create()
            {
                return View();
            }

            // POST: Product/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Product product)
            {
                if (!ModelState.IsValid)
                    return View(product);

                await genericRepository.AddAsync(product);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }

            // GET: Product/Edit/5
            public async Task<IActionResult> Edit(int id)
            {
                var product = await genericRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound();

                return View(product);
            }

            // POST: Product/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, Product product)
            {
                if (!ModelState.IsValid)
                    return View(product);

                genericRepository.Update(product);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }

            // GET: Product/Delete/5
            public async Task<IActionResult> Delete(int id)
            {
                var product = await genericRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound();

                return View(product);
            }

            // POST: Product/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var product = await genericRepository.GetByIdAsync(id);
                if (product == null)
                    return NotFound();

                genericRepository.Delete(product);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
        }
    }
