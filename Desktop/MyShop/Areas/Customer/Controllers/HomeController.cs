using Microsoft.AspNetCore.Mvc;
using MyShopEntities.Repository;
using MyShopEntities.ViewModels;

namespace MyShop.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitofWork _unitOfWork;
        public HomeController(IUnitofWork unitOfWork)
        {
           this._unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var products = _unitOfWork.Product.GetAll();
            return View(products);
        }
        public IActionResult Details(int id)
        {
            ShoppingCart obj = new ShoppingCart()
            {
                Product =  _unitOfWork.Product.GetFirstOrDefault(x => x.Id == id, includeWord: "Category"),
                Count = 1
            };
         
            return View(obj);
        }
    }
}
