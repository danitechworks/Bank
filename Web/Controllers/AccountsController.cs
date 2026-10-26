using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Accounts;
using DataAccessLayer.DTOs;
using System.Text.Json;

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
                    model.Balance = account.Balance;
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
                    model.Balance = account.Balance;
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
            var transaction = await _accountService.DepositAsync(depositDto);

            if (transaction is null)
            {
                ModelState.AddModelError(
                    nameof(model.AccountId),
                    "The account no longer exists.");

                return View(model);
            }

            var confirmation = new DepositConfirmationViewModel
            {
                AccountId = model.AccountId,
                CustomerNames = model.CustomerNames,
                TransactionId = transaction.TransactionId,
                Date = transaction.Date,
                Type = transaction.Type,
                Operation = transaction.Operation,
                Amount = transaction.Amount,
                Balance = transaction.Balance
            };

            TempData["DepositConfirmation"] = JsonSerializer.Serialize(confirmation);

            return RedirectToAction(nameof(DepositConfirmation));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult DepositConfirmation()
        {
            if (TempData["DepositConfirmation"] is not string json)
            {
                return RedirectToAction(nameof(Deposit));
            }

            var model =
                JsonSerializer.Deserialize<DepositConfirmationViewModel>(json);

            if (model is null)
            {
                return RedirectToAction(nameof(Deposit));
            }

            return View(model);
        }
    }
}
