using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Web.Models;
using AutoMapper;
using Services.Interfaces;
using Web.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStatisticsService _statistics;
        private readonly IMapper _mapper;

        public HomeController(IStatisticsService statistics, IMapper mapper)
        {
            _statistics = statistics;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var dtos = await _statistics.GetCountryStatsAsync();

            var vm = new HomeIndexViewModel
            {
                Countries = _mapper.Map<List<CountryStatsViewModel>>(dtos)
            };

            return View(vm);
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
