using FitZone.Application.Interfaces;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var bestSellers = await _productService.GetBestSellersAsync(8);
            var latestProducts = await _productService.GetLatestProductsAsync(4);

            var viewModel = new HomeViewModel
            {
                BestSellerProducts = bestSellers,
                NewProducts = latestProducts
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class HomeViewModel
    {
        public IEnumerable<FitZone.Domain.Entities.Product> BestSellerProducts { get; set; }
        public IEnumerable<FitZone.Domain.Entities.Product> NewProducts { get; set; }
    }

    public class ErrorViewModel
    {
        public string RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}