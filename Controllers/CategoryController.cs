using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using product_UserMangement.Data;
using product_UserMangement.Models;
using product_UserMangement.Repositry;

namespace product_UserMangement.Controllers
{
    public class CategoryController : Controller
    {
        private readonly GenericRepository<Category> genericRepository;

        public CategoryController(GenericRepository<Category> _genericRepository)
        {
            genericRepository = _genericRepository;
        }
        // GET: CategoryController
        public async Task<IActionResult> Index()
        {

            var categories = await genericRepository.GetAllAsync();
            return View(categories);
        }

        // GET: CategoryController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var category = await genericRepository.GetByIdAsync(id);
            return View(category);
        }

        // GET: CategoryController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            try
            {
                if (!ModelState.IsValid)
                { 
                    return View(category); 
                }
                   
                await genericRepository.AddAsync(category);
                await genericRepository.SaveAsync ();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoryController/Edit/5
        public  async Task<IActionResult> Edit(int id)
        {   
            
            var category = await genericRepository.GetByIdAsync(id);

            return View(category);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Category category )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(category);
                }
                genericRepository.Update(category);
                await genericRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoryController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {  
            var category = await genericRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                var category = await genericRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound();
                }
                genericRepository.Delete(category);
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
