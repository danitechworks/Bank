using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.StaffUsers;

namespace Web.Controllers;

[Authorize(Roles = "Admin")]
public class StaffUsersController : Controller
{
    private readonly IStaffUserService _staffUserService;
    private readonly IMapper _mapper;

    public StaffUsersController(IStaffUserService staffUserService, IMapper mapper)
    {
        _staffUserService = staffUserService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> Find(
        string? searchTerm,
        CancellationToken cancellationToken)
    {
        var model = new StaffUserSearchViewModel
        {
            SearchTerm = searchTerm?.Trim() ?? string.Empty
        };

        if (model.SearchTerm.Length > 0)
        {
            var results = await _staffUserService.SearchAsync(
                model.SearchTerm, cancellationToken);

            model.Results = _mapper.Map<List<StaffUserSearchResultViewModel>>(results);
        }

        return View(model);
    }
}
