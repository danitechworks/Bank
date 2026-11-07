using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using Web.ViewModels.StaffUsers;
using System.Security.Claims;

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
    public async Task<IActionResult> Find(string? searchTerm, CancellationToken cancellationToken)
    {
        return View(await SearchAsync(searchTerm, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string? searchTerm, string? id, CancellationToken cancellationToken)
    {
        var model = new StaffUserEditViewModel();

        if (!string.IsNullOrWhiteSpace(id))
        {
            var user = await _staffUserService.GetByIdAsync(id, cancellationToken);

            if (user is null)
            {
                return NotFound();
            }

            model = _mapper.Map<StaffUserEditViewModel>(user);

            if (model.Roles.Count == 1 &&
                (model.Roles[0] == "Admin" || model.Roles[0] == "Cashier"))
            {
                model.SelectedRole = model.Roles[0];
            }
        }

        model.Search = await SearchAsync(searchTerm, cancellationToken);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    // Read the staff user's ID from the URL and the new email and role from the submitted form.
    public async Task<IActionResult> Edit(
        [FromRoute] string? id,
        [FromForm] string? email,
        [FromForm] string? selectedRole)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var cancellationToken = HttpContext.RequestAborted;
        var user = await _staffUserService.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        var model = _mapper.Map<StaffUserEditViewModel>(user);
        var newEmail = email?.Trim() ?? string.Empty;
        model.Email = newEmail;
        model.SelectedRole = selectedRole;

        if (newEmail.Length == 0 ||
            !new EmailAddressAttribute().IsValid(newEmail) ||
            !new RegularExpressionAttribute(Web.Validation.StaffEmailValidation.Pattern).IsValid(newEmail))
        {
            ModelState.AddModelError(nameof(model.Email), Web.Validation.StaffEmailValidation.ErrorMessage);
        }

        if (selectedRole != "Admin" && selectedRole != "Cashier")
        {
            ModelState.AddModelError(
                nameof(model.SelectedRole), "Select Administrator or Cashier.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _staffUserService.UpdateAsync(
            user.UserId, newEmail, selectedRole!, cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        return RedirectToAction(nameof(Edit), new { id = user.UserId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string? searchTerm, string? id)
    {
        var cancellationToken = HttpContext.RequestAborted;
        var model = new StaffUserDeleteViewModel
        {
            Search = await SearchAsync(searchTerm, cancellationToken)
        };

        if (!string.IsNullOrWhiteSpace(id))
        {
            var user = await _staffUserService.GetByIdAsync(id, cancellationToken);

            if (user is null)
            {
                return NotFound();
            }

            model.UserId = user.UserId;
            model.IsProtected = user.IsProtected;
            model.UserName = user.UserName;
            model.Email = user.Email;
            model.Roles = user.Roles;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        [FromRoute] string? id,
        [FromForm] string? searchTerm,
        [FromForm] bool returnToDeletePage,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var actingUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actingUserId))
        {
            return Challenge();
        }

        var result = await _staffUserService.DeleteAsync(
            id, actingUserId, cancellationToken);

        if (result.Succeeded)
        {
            TempData["Success"] = "The staff account was deleted.";
        }
        else
        {
            TempData["Error"] = string.Join(
                " ", result.Errors.Select(error => error.Description));
        }

        var destination = returnToDeletePage ? nameof(Delete) : nameof(Find);
        return RedirectToAction(destination, new { id = "", searchTerm });
    }

    private async Task<StaffUserSearchViewModel> SearchAsync(string? searchTerm, CancellationToken cancellationToken)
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

        return model;
    }
}
