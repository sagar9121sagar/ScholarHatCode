using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SportsStore.Models;
using SportsStore.Models.ViewModels;

namespace SportsStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStoreRepository _repo;
        public int PageSize = 4;
        public HomeController(IStoreRepository repo)
        {
            _repo = repo;
        }

        //public IActionResult Index()=> View(_repo.Products);

        public ViewResult Index(int ProductPage = 1)
            => View(new ProductiveListViewModel
                {
                    Products = _repo.Products.
                    OrderBy(P => P.ProductID)
                    .Skip((ProductPage - 1) * PageSize)
                    .Take(PageSize),
                    PagingInfo = new PagingInfo
                    {
                        CurrentPage = ProductPage,
                        ItemsPerPage = PageSize,
                        TotalItems = _repo.Products.Count()
                    }
                }
                );

        public IActionResult Privacy()=> View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
