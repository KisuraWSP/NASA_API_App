using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NASA_API_App.Models;
using NASA_API_App.services;

namespace NASA_API_App.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApodService _apodService;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _apodService = new ApodService();
        }

        public async Task<IActionResult> Index()
        {
            await _apodService.FetchAndSaveData();
            var galleryData = _apodService.GetAllDataFromDB();

            return View(galleryData);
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
}
