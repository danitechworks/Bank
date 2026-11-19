using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Customers;
using Services.Validation;
using System.Text.RegularExpressions;

namespace Web.Controllers;

public class CustomersController : Controller
{
    private readonly IStatisticsService _statistics;
    private readonly ICustomerService _customerService;
    private readonly IMapper _mapper;

    public CustomersController(
        IStatisticsService statistics,
        ICustomerService customerService,
        IMapper mapper)
    {
        _statistics = statistics;
        _customerService = customerService;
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

    [Authorize(Roles = "Admin, Cashier")]
    public async Task<IActionResult> CustomerDetails(int id)
    {
        if (!ModelState.IsValid || id <= 0)
        {
            ModelState.AddModelError(
                "id",
                "Enter a valid customer number.");

            return View(nameof(SearchCustomerById));
        }

        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer is null)
        {
            ModelState.AddModelError(
                "id",
                $"No customer exists with customer number {id}.");

            return View(nameof(SearchCustomerById));
        }

        var model = _mapper.Map<CustomerByIdViewModel>(customer);

        return View(model);
    }

    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult SearchCustomerById()
    {
        return View();
    }

    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> CustomerSearch(string? name = null, string? city = null, int page = 1)
    {
        const int pageSize = 50;
        const int maxPage = int.MaxValue / pageSize + 1;

        if (!ModelState.IsValid || page > maxPage)
        {
            return BadRequest("Invalid page number.");
        }

        page = Math.Max(1, page);

        var model = new CustomerSearchViewModel
        {
            Name = name,
            City = city,
            Page = page
        };

        if (!string.IsNullOrWhiteSpace(name) ||
            !string.IsNullOrWhiteSpace(city))
        {
            var customers = await _customerService.SearchCustomersAsync(name, city, page);

            model.HasNextPage = customers.Count > 50;

            model.Customers = _mapper.Map<List<CustomerSearchResultViewModel>>(
                customers.Take(50).ToList());
        }

        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult Create()
    {
        return View(new CustomerInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Create(CustomerInputViewModel model, CancellationToken cancellationToken)
    {
        ValidateCustomerDetails(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var customerId = await _customerService.CreateAsync(
            gender: model.Gender,
            givenName: model.GivenName,
            surname: model.Surname,
            streetAddress: model.StreetAddress,
            city: model.City,
            zipcode: model.Zipcode,
            country: model.Country,
            countryCode: model.CountryCode,
            birthday: model.Birthday,
            nationalId: model.NationalId,
            telephoneCountryCode: model.TelephoneCountryCode,
            telephoneNumber: model.TelephoneNumber,
            emailAddress: model.EmailAddress,
            cancellationToken: cancellationToken);

        TempData["Success"] = "The customer and their account were created.";

        return RedirectToAction(nameof(CustomerDetails), new { id = customerId });
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!ModelState.IsValid || id is <= 0)
        {
            return BadRequest();
        }

        if (id is null)
        {
            return View(new CustomerInputViewModel());
        }

        var customer = await _customerService.GetCustomerByIdAsync(id.Value);

        if (customer is null)
        {
            return NotFound();
        }

        ViewData["CustomerId"] = customer.CustomerId;

        var model = _mapper.Map<CustomerInputViewModel>(customer);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Edit([FromRoute] int id, CustomerInputViewModel model, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        ViewData["CustomerId"] = id;
        ValidateCustomerDetails(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _customerService.UpdateAsync(
            customerId: id,
            gender: model.Gender,
            givenName: model.GivenName,
            surname: model.Surname,
            streetAddress: model.StreetAddress,
            city: model.City,
            zipcode: model.Zipcode,
            country: model.Country,
            countryCode: model.CountryCode,
            birthday: model.Birthday,
            nationalId: model.NationalId,
            telephoneCountryCode: model.TelephoneCountryCode,
            telephoneNumber: model.TelephoneNumber,
            emailAddress: model.EmailAddress,
            cancellationToken: cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "The customer details were updated.";
        return RedirectToAction(nameof(CustomerDetails), new { id });
    }

    private void ValidateCustomerDetails(CustomerInputViewModel model)
    {
        if (model.Birthday is DateOnly birthday &&
            (birthday < CustomerInputViewModel.EarliestBirthday ||
             birthday > DateOnly.FromDateTime(DateTime.Today)))
        {
            ModelState.AddModelError(nameof(model.Birthday), CustomerInputViewModel.BirthdayError);
        }

        if (string.IsNullOrWhiteSpace(model.Country) ||
            !CustomerCountries.Codes.TryGetValue(model.Country, out var expectedCode))
        {
            ModelState.AddModelError(
                nameof(model.Country), "Select a supported country.");
            return;
        }

        if (!string.Equals(
            model.CountryCode, expectedCode, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(
                nameof(model.CountryCode), "The country code must match the selected country.");
        }

        if (!string.IsNullOrWhiteSpace(model.Zipcode) &&
            !Regex.IsMatch(model.Zipcode.Trim(), CustomerCountries.PostalCodePattern(expectedCode)))
        {
            ModelState.AddModelError(nameof(model.Zipcode), CustomerInputViewModel.PostalCodeError);
        }
    }
}
