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

    [HttpGet]
    public async Task<IActionResult> Edit(
    string? id,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var user = await _staffUserService.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        var model = _mapper.Map<StaffUserEditViewModel>(user);

        if (model.Roles.Count == 1 &&
            (model.Roles[0] == "Admin" || model.Roles[0] == "Cashier"))
        {
            model.SelectedRole = model.Roles[0];
        }

        return View(model);
    }
}
