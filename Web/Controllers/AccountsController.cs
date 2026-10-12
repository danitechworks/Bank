using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Web.ViewModels.Accounts;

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
    }
}
