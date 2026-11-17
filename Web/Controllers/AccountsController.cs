using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Accounts;
using System.Text.Json;

namespace Web.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;
        private const int TransactionPageSize = 20;
        private const int MaxTransactionPage = int.MaxValue / TransactionPageSize + 1;

        public AccountsController(IAccountService accountService, IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }

        [Authorize(Roles = "Admin, Cashier")]
        public async Task<IActionResult> AccountDetails(int id, int page = 1, bool oldestFirst = false)
        {
            if (!ModelState.IsValid || page > MaxTransactionPage)
            {
                return BadRequest("Invalid page number.");
            }

            var accountDetails = await _accountService.GetAccountByIdAsync(id, page, oldestFirst);

            if (accountDetails == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<AccountDetailsViewModel>(accountDetails);
            model.OldestFirst = oldestFirst;
            return View(model);
        }

        [Authorize(Roles = "Admin, Cashier")]
        public async Task<IActionResult> Transactions(int id, int page = 2, bool oldestFirst = false)
        {
            if (!ModelState.IsValid || id <= 0 || page < 1 || page > MaxTransactionPage)
            {
                return BadRequest("Invalid account ID or page number.");
            }

            var account = await _accountService.GetAccountByIdAsync(id, page, oldestFirst);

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

                    if (model.Amount.HasValue && model.Amount.Value > 99999999999.99m - account.Balance)
                    {
                        ModelState.AddModelError(
                            nameof(model.Amount),
                            "The deposit would exceed the maximum account balance.");
                    }
                }
            }

            if (model.Operation != "Credit in Cash" &&
                model.Operation != "Collection from Another Bank")
            {
                ModelState.AddModelError(
                    nameof(model.Operation),
                    "Select a valid deposit operation.");
            }

            if (model.Amount.HasValue && decimal.Round(model.Amount.Value, 2) != model.Amount.Value)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Enter an amount with no more than two decimal places.");
            }

            if (!ModelState.IsValid || model.Amount is not decimal validatedAmount)
            {
                return View(model);
            }

            var transaction = await _accountService.DepositAsync(
                model.AccountId, validatedAmount, model.Operation);

            if (transaction is null)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "The deposit would exceed the maximum account balance.");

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

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Withdrawal(int? id)
        {
            var model = new WithdrawalViewModel();

            if (id.HasValue)
            {
                model.AccountId = id.Value;

                var account = await _accountService.GetWithdrawalAccountAsync(id.Value);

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
        public async Task<IActionResult> Withdrawal(WithdrawalViewModel model)
        {
            model.CustomerNames = new();

            if (model.AccountId > 0 &&
                ModelState.GetFieldValidationState(nameof(model.AccountId)) !=
                    Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
            {
                var account = await _accountService.GetWithdrawalAccountAsync(model.AccountId);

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
                    if (model.Amount.HasValue &&
                        model.Amount.Value > account.Balance)
                    {
                        ModelState.AddModelError(
                            nameof(model.Amount),
                            "Insufficient funds for this withdrawal.");
                    }
                }
            }

            if (model.Operation != "Credit Card Withdrawal" &&
                model.Operation != "Remittance to Another Bank" &&
                model.Operation != "Withdrawal in Cash")
            {
                ModelState.AddModelError(
                    nameof(model.Operation),
                    "Select a valid withdrawal operation.");
            }

            if (model.Amount.HasValue && decimal.Round(model.Amount.Value, 2) != model.Amount.Value)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Enter an amount with no more than two decimal places.");
            }

            if (!ModelState.IsValid || model.Amount is not decimal validatedAmount)
            {
                return View(model);
            }

            var transaction = await _accountService.WithdrawalAsync(
                model.AccountId, validatedAmount, model.Operation);

            if (transaction is null)
            {
                ModelState.AddModelError(
                    nameof(model.Amount),
                    "Insufficient funds for this withdrawal.");

                return View(model);
            }

            var confirmation = new WithdrawalConfirmationViewModel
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

            TempData["WithdrawalConfirmation"] = JsonSerializer.Serialize(confirmation);

            return RedirectToAction(nameof(WithdrawalConfirmation));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult WithdrawalConfirmation()
        {
            if (TempData["WithdrawalConfirmation"] is not string json)
            {
                return RedirectToAction(nameof(Withdrawal));
            }

            var model =
                JsonSerializer.Deserialize<WithdrawalConfirmationViewModel>(json);

            if (model is null)
            {
                return RedirectToAction(nameof(Withdrawal));
            }

            return View(model);
        }

        private async Task LoadTransferAccountsAsync(TransferViewModel model)
        {
            model.SenderCustomerNames = new();
            model.ReceiverCustomerNames = new();
            model.SenderBalance = 0;
            model.ReceiverBalance = 0;

            if (model.SenderAccountId > 0)
            {
                var sender = await _accountService
                    .GetWithdrawalAccountAsync(model.SenderAccountId);

                if (sender is null)
                {
                    ModelState.AddModelError(
                        nameof(model.SenderAccountId),
                        "The sender account does not exist.");
                }
                else
                {
                    model.SenderCustomerNames = sender.CustomerNames;
                    model.SenderBalance = sender.Balance;
                }
            }

            if (model.ReceiverAccountId > 0)
            {
                var receiver = await _accountService
                    .GetDepositAccountAsync(model.ReceiverAccountId);

                if (receiver is null)
                {
                    ModelState.AddModelError(
                        nameof(model.ReceiverAccountId),
                        "The receiver account does not exist.");
                }
                else
                {
                    model.ReceiverCustomerNames = receiver.CustomerNames;
                    model.ReceiverBalance = receiver.Balance;
                }
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Transfer(int? id, int? receiverId)
        {
            var model = new TransferViewModel
            {
                SenderAccountId = id ?? 0,
                ReceiverAccountId = receiverId ?? 0
            };

            await LoadTransferAccountsAsync(model);

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult TransferConfirmation()
        {
            if (TempData["TransferConfirmation"] is not string json)
            {
                return RedirectToAction(nameof(Transfer));
            }

            var model =
                JsonSerializer.Deserialize<TransferConfirmationViewModel>(json);

            if (model is null)
            {
                return RedirectToAction(nameof(Transfer));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Transfer(TransferViewModel model)
        {
            await LoadTransferAccountsAsync(model);

            if (model.SenderAccountId > 0 &&
                model.SenderAccountId == model.ReceiverAccountId)
            {
                ModelState.AddModelError(
                    nameof(model.ReceiverAccountId),
                    "Choose a different receiver account.");
            }

            if (model.Amount.HasValue)
            {
                var amount = model.Amount.Value;

                if (decimal.Round(amount, 2) != amount)
                {
                    ModelState.AddModelError(
                        nameof(model.Amount),
                        "Enter an amount with no more than two decimal places.");
                }

                if (ModelState.IsValid)
                {
                    if (amount > model.SenderBalance)
                    {
                        ModelState.AddModelError(
                            nameof(model.Amount),
                            "Insufficient funds for this transfer.");
                    }

                    if (amount > 99999999999.99m - model.ReceiverBalance)
                    {
                        ModelState.AddModelError(
                            nameof(model.Amount),
                            "The transfer would exceed the receiver's maximum balance.");
                    }
                }
            }

            if (!ModelState.IsValid || model.Amount is not decimal validatedAmount)
            {
                return View(model);
            }

            var result = await _accountService.TransferAsync(
                model.SenderAccountId, model.ReceiverAccountId, validatedAmount);

            if (result is null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The transfer could not be completed. " +
                    "Check both accounts and their balances, then try again.");

                return View(model);
            }

            var confirmation = new TransferConfirmationViewModel
            {
                SenderAccountId = model.SenderAccountId,
                ReceiverAccountId = model.ReceiverAccountId,
                SenderCustomerNames = model.SenderCustomerNames,
                ReceiverCustomerNames = model.ReceiverCustomerNames,

                SenderTransaction = _mapper.Map<AccountTransactionViewModel>(
                    result.SenderTransaction),

                ReceiverTransaction = _mapper.Map<AccountTransactionViewModel>(
                    result.ReceiverTransaction)
            };

            TempData["TransferConfirmation"] =
                JsonSerializer.Serialize(confirmation);

            return RedirectToAction(nameof(TransferConfirmation));
        }


    }
}
