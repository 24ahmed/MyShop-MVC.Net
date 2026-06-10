using Microsoft.AspNetCore.Mvc;
using MyShopDataAccess.Data;
using MyShopDataAccess.Implementation;
using MyShopEntities.Models;
using MyShopEntities.Repository;

namespace MyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
       
        private IUnitofWork _unitofwork;
        public CategoryController(IUnitofWork unitofwork)
        {
            _unitofwork = unitofwork;
        }
        public IActionResult Index()
        {
            var Categorieslist = _unitofwork.Category.GetAll();
            return View(Categorieslist);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                //_dbContext.Categories.Add(category);
                _unitofwork.Category.Add(category);
                //_dbContext.SaveChanges();
                _unitofwork.Complete();
                TempData["Create"] = "Item  has been Created";
                return RedirectToAction("Index");

            }
            return View(category);

        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //var catrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            var category = _unitofwork.Category.GetFirstOrDefault(x => x.Id == id);
            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(int? id, Category category)
        {
            if (id == null || category == null)
            {
                return BadRequest();
            }
            //var dbcatrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            //_dbContext.Categories.Update(category);
            _unitofwork.Category.Update(category);
            _unitofwork.Complete();
            //_dbContext.SaveChanges();
            TempData["Edit"] = "Item  has been Edited";
            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            //var catrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            var category = _unitofwork.Category.GetFirstOrDefault(category => category.Id == id);
            return View(category);
        }
        [HttpPost]
        public IActionResult Delete(int? id, Category category)
        {
            if (id == null || category == null)
            {
                return BadRequest();
            }
            //var dbcatrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
            //_dbContext.Categories.Remove(category);
            _unitofwork.Category.Remove(category);
            //_dbContext.SaveChanges();
            _unitofwork.Complete();
            TempData["Delete"] = "Item  has been Deleted";
            return RedirectToAction("Index");

        }
        public IActionResult Details(int id) {
            //var item = _dbContext.Categories.FirstOrDefault(p => p.Id == id);
            var item = _unitofwork.Category.GetFirstOrDefault(item => item.Id == id);
            return View(item);
        }
    }
}
