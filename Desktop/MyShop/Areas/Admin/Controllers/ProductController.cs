using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualStudio.Web.CodeGeneration.EntityFrameworkCore;
using MyShopDataAccess.Data;
using MyShopDataAccess.Implementation;
using MyShopEntities.Models;
using MyShopEntities.Repository;
using MyShopEntities.ViewModels;

namespace MyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitofWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitofWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult GetData()
        {
            var products = _unitOfWork.Product.GetAll(includeWord: "Category");
            return Json(new { data = products });
        }

        [HttpGet]
        public IActionResult Create()
        {
            ProductVm ProductVm = new ProductVm()
            {
                product = new Product(),
                CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };
            return View(ProductVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductVm ProductVm, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                string RootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string filename = Guid.NewGuid().ToString();
                    var Upload = Path.Combine(RootPath, @"Images\Products");
                    var ext = Path.GetExtension(file.FileName);

                    using (var filestream = new FileStream(Path.Combine(Upload, filename + ext), FileMode.Create))
                    {
                        file.CopyTo(filestream);
                    }
                    ProductVm.product.ImgUrl = @"Images\Products\" + filename + ext;
                }
               

                _unitOfWork.Product.Add(ProductVm.product);
                _unitOfWork.Complete();
                TempData["Create"] = "Item has Created Successfully";
                return RedirectToAction("Index");
            }
            return View(ProductVm.product);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null | id == 0)
            {
                NotFound();
            }

            ProductVm ProductVm = new ProductVm()
            {
                product = _unitOfWork.Product.GetFirstOrDefault(x => x.Id == id),
                CategoryList = _unitOfWork.Category.GetAll().Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                })
            };
            return View(ProductVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductVm ProductVm, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string RootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string filename = Guid.NewGuid().ToString();
                    var Upload = Path.Combine(RootPath, @"Images\Products");
                    var ext = Path.GetExtension(file.FileName);

                    if (ProductVm.product.ImgUrl != null)
                    {
                        var oldimg = Path.Combine(RootPath, ProductVm.product.ImgUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldimg))
                        {
                            System.IO.File.Delete(oldimg);
                        }
                    }

                    using (var filestream = new FileStream(Path.Combine(Upload, filename + ext), FileMode.Create))
                    {
                        file.CopyTo(filestream);
                    }
                    ProductVm.product.ImgUrl = @"Images\Products\" + filename + ext;
                }
                _unitOfWork.Product.Update(ProductVm.product);
                _unitOfWork.Complete();
                TempData["Update"] = "Data has Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(ProductVm.product);
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var productIndb = _unitOfWork.Product.GetFirstOrDefault(x => x.Id == id);
            if (productIndb == null)
            {
                return Json(new { success = false, message = "Error while Deleting" });
            }
            _unitOfWork.Product.Remove(productIndb);
            var oldimg = Path.Combine(_webHostEnvironment.WebRootPath, productIndb.ImgUrl.TrimStart('\\'));
            if (System.IO.File.Exists(oldimg))
            {
                System.IO.File.Delete(oldimg);
            }
            _unitOfWork.Complete();
            return Json(new { success = true, message = "file has been Deleted" });
        }
    }
    //[Area("Admin")]
    //public class ProductController : Controller
    //{

    //    private readonly IUnitofWork _unitofwork;
    //    private readonly IWebHostEnvironment _webHostEnvironment;
    //    public ProductController(IUnitofWork unitofwork, IWebHostEnvironment webHostEnvironment)
    //    {
    //        _unitofwork = unitofwork;
    //        _webHostEnvironment = webHostEnvironment;
    //    }
    //    public IActionResult Index()
    //    {
    //        var Categorieslist = _unitOfWork.Product.GetAll();
    //        return View(Categorieslist);
    //    }
    //    [HttpGet]
    //    public IActionResult Create()
    //    {
    //        ProductVm ProductVm = new ProductVm()
    //        {
    //            product = new product(),
    //            CategoryList = _unitofwork.Category.GetAll().Select(x => new SelectListItem
    //            {
    //                Text = x.Name,
    //                Value = x.Id.ToString()
    //            })
    //        };
    //        return View(ProductVm);
    //    }

    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public IActionResult Create(ProductVm ProductVm, IFormFile file)
    //    {
    //        if (ModelState.IsValid)
    //        {
    //            string RootPath = _webHostEnvironment.WebRootPath;
    //            if (file != null)
    //            {
    //                string filename = Guid.NewGuid().ToString();
    //                var Upload = Path.Combine(RootPath, @"Images\Products");
    //                var ext = Path.GetExtension(file.FileName);

    //                using (var filestream = new FileStream(Path.Combine(Upload, filename + ext), FileMode.Create))
    //                {
    //                    file.CopyTo(filestream);
    //                }
    //                ProductVm.product.ImgUrl = @"Images\Products\" + filename + ext;
    //            }

    //            _unitOfWork.Product.Add(ProductVm.product);
    //            _unitofwork.Complete();
    //            TempData["Create"] = "Item has Created Successfully";
    //            return RedirectToAction("Index");
    //        }
    //        return View(ProductVm.product);
    //    }

    //    [HttpGet]
    //    public IActionResult Edit(int? id)
    //    {
    //        if (id == null || id == 0)
    //        {
    //            return NotFound();
    //        }
    //        //var catrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
    //        var product = _unitOfWork.Product.GetFirstOrDefault(x => x.Id == id);
    //        return View(product);
    //    }
    //    [HttpPost]
    //    public IActionResult Edit(int? id, product product)
    //    {
    //        if (id == null || product == null)
    //        {
    //            return BadRequest();
    //        }
    //        //var dbcatrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
    //        //_dbContext.Categories.Update(product);
    //        _unitOfWork.Product.Update(product);
    //        _unitofwork.Complete();
    //        //_dbContext.SaveChanges();
    //        TempData["Edit"] = "Item  has been Edited";
    //        return RedirectToAction("Index");

    //    }
    //    [HttpGet]
    //    public IActionResult Delete(int? id)
    //    {
    //        if (id == null || id == 0)
    //        {
    //            return NotFound();
    //        }
    //        //var catrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
    //        var product = _unitOfWork.Product.GetFirstOrDefault(product => product.Id == id);
    //        return View(product);
    //    }
    //    [HttpPost]
    //    public IActionResult Delete(int? id, product product)
    //    {
    //        if (id == null || product == null)
    //        {
    //            return BadRequest();
    //        }
    //        //var dbcatrgory = _dbContext.Categories.FirstOrDefault(c => c.Id == id);
    //        //_dbContext.Categories.Remove(product);
    //        _unitOfWork.Product.Remove(product);
    //        //_dbContext.SaveChanges();
    //        _unitofwork.Complete();
    //        TempData["Delete"] = "Item  has been Deleted";
    //        return RedirectToAction("Index");

    //    }
    //    public IActionResult Details(int id)
    //    {
    //        //var item = _dbContext.Categories.FirstOrDefault(p => p.Id == id);
    //        var item = _unitOfWork.Product.GetFirstOrDefault(item => item.Id == id);
    //        return View(item);
    //    }
    //}
}






