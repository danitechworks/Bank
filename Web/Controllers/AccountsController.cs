using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Accounts;
using DataAccessLayer.DTOs;

namespace Web.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;
        public AccountsController(IAccountService accountService, IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }

        [Authorize(Roles = "Admin, Cashier")]
        public async Task<IActionResult> AccountDetails(int id, int page = 1)
        {
            var accountDetails = await _accountService.GetAccountByIdAsync(id, page);

            if (accountDetails == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<AccountDetailsViewModel>(accountDetails);
            return View(model);
        }

        [Authorize(Roles = "Admin, Cashier")]
        public async Task<IActionResult> Transactions(int id, int page = 2)
        {
            if (id <= 0 || page < 1)
            {
                return BadRequest();
            }

            var account = await _accountService.GetAccountByIdAsync(id, page);

            if (account is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<AccountDetailsViewModel>(account);

            return Json(new
            {
                transactions = model.Transactions,
                hasMore = model.HasMore
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Deposit(int? id)
        {
            var model = new DepositViewModel();

            if (id.HasValue)
            {
                model.AccountId = id.Value;

                var account = await _accountService.GetDepositAccountAsync(id.Value);

                if (account is null)
                {
                    ModelState.AddModelError(
                        nameof(model.AccountId),
                        "No account exists with that account number.");
                }
                else
                {
                    model.CustomerNames = account.CustomerNames;
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Deposit(DepositViewModel model)
        {
            model.CustomerNames = new();

            if (model.AccountId > 0 &&
                ModelState.GetFieldValidationState(nameof(model.AccountId)) !=
                    Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
            {
                var account = await _accountService.GetDepositAccountAsync(model.AccountId);

                if (account is null)
                {
                    ModelState.AddModelError(
                        nameof(model.AccountId),
                        "No account exists with that account number.");
                }
                else
                {
                    model.CustomerNames = account.CustomerNames;
                }
            }

            if (model.Operation != "Credit in Cash" &&
                model.Operation != "Collection from Another Bank")
            {
                ModelState.AddModelError(
                    nameof(model.Operation),
                    "Select a valid deposit operation.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var depositDto = _mapper.Map<DepositDTO>(model);
            var success = await _accountService.DepositAsync(depositDto);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Failed to process the deposit. Please try again.");
                return View(model);
            }

            return RedirectToAction(nameof(AccountDetails), new { id = model.AccountId });
        }
    }
}
