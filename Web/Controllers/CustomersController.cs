using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Customers;

namespace Web.Controllers;

public class CustomersController : Controller
{
    private readonly IStatisticsService _statistics;
    private readonly IMapper _mapper;

    public CustomersController(
        IStatisticsService statistics,
        IMapper mapper)
    {
        _statistics = statistics;
        _mapper = mapper;
    }

    [AllowAnonymous]
    [ResponseCache(
        Duration = 60,
        Location = ResponseCacheLocation.Any,
        VaryByQueryKeys = new[] { "country" })]
    public async Task<IActionResult> TopByCountry(string? country)
    {
        if (string.IsNullOrWhiteSpace(country))
        {
            return BadRequest("A country is required.");
        }

        var dtos = await _statistics
            .GetTopCustomersByCountryAsync(country);

        var model = new TopCustomersByCountryViewModel
        {
            Country = country,
            Customers = _mapper.Map<List<TopCustomerViewModel>>(dtos)
        };

        return View(model);
    }
}