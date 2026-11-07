using DataAccessLayer.Context;
using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace DataAccessLayer.Repositories
{
    public class StaffUserRepository : IStaffUserRepository
    {
        private readonly BankDbContext _context;

        private readonly UserManager<IdentityUser> _userManager;

        private readonly HashSet<string> _protectedAdminIds;

        public StaffUserRepository(
            BankDbContext context,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;

            var protectedIds = configuration
                .GetSection("ProtectedAdmins:UserIds")
                .Get<string[]>() ?? Array.Empty<string>();

            _protectedAdminIds = new HashSet<string>(
                protectedIds, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<List<StaffUserSearchResultDTO>> SearchAsync(
            string searchTerm,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new List<StaffUserSearchResultDTO>();
            }

            var term = searchTerm.Trim().ToUpperInvariant();
            var now = DateTimeOffset.UtcNow;

            return await _context.Users
                .AsNoTracking()
                .Where(user =>
                    (user.NormalizedEmail != null && user.NormalizedEmail.Contains(term)) ||
                    (user.NormalizedUserName != null && user.NormalizedUserName.Contains(term)))
                .OrderBy(user => user.NormalizedUserName)
                .ThenBy(user => user.Id)
                .Take(50)
                .Select(user => new StaffUserSearchResultDTO
                {
                    UserId = user.Id,
                    IsProtected = _protectedAdminIds.Contains(user.Id),
                    UserName = user.UserName,
                    Email = user.Email,
                    IsLockedOut = user.LockoutEnabled && user.LockoutEnd > now,
                    Roles = (
                        from membership in _context.UserRoles
                        join role in _context.Roles on membership.RoleId equals role.Id
                        where membership.UserId == user.Id && role.Name != null
                        select role.Name!
                    ).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public Task<StaffUserEditDTO?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return _context.Users
                .AsNoTracking()
                .Where(user => user.Id == userId)
                .Select(user => new StaffUserEditDTO
                {
                    UserId = user.Id,
                    IsProtected = _protectedAdminIds.Contains(user.Id),
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = (
                        from membership in _context.UserRoles
                        join role in _context.Roles on membership.RoleId equals role.Id
                        where membership.UserId == user.Id && role.Name != null
                        select role.Name!
                    ).ToList()
                })
                .SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<IdentityResult> UpdateAsync(string userId, string email, string selectedRole, CancellationToken cancellationToken = default)
        {
            if (selectedRole != "Admin" && selectedRole != "Cashier")
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Select Administrator or Cashier."
                });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "This staff account could not be found."
                });
            }

            var newEmail = email.Trim();

            if (_protectedAdminIds.Contains(userId) && (selectedRole != "Admin" ||
                 !string.Equals(user.Email, newEmail, StringComparison.Ordinal) ||
                 !string.Equals(user.UserName, newEmail, StringComparison.Ordinal)))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "This administrator account is protected. Its role and sign-in address cannot be changed."
                });
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            var roleToRemove = selectedRole == "Admin" ? "Cashier" : "Admin";

            if (currentRoles.Contains("Admin") && roleToRemove == "Admin")
            {
                var administrators = await _userManager.GetUsersInRoleAsync("Admin");

                if (!administrators.Any(admin => admin.Id != user.Id))
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Assign another administrator before changing this administrator's role."
                    });
                }
            }

            if (user.Email != newEmail || user.UserName != newEmail || !user.EmailConfirmed)
            {
                // An administrator's save approves the staff account's sign-in address.
                user.Email = newEmail;
                user.UserName = newEmail;
                user.EmailConfirmed = true;
                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return result;
                }
            }

            if (!currentRoles.Contains(selectedRole))
            {
                var result = await _userManager.AddToRoleAsync(user, selectedRole);

                if (!result.Succeeded)
                {
                    return result;
                }
            }

            if (currentRoles.Contains(roleToRemove))
            {
                var result = await _userManager.RemoveFromRoleAsync(user, roleToRemove);

                if (!result.Succeeded)
                {
                    return result;
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(string userId, string actingUserId, CancellationToken cancellationToken = default)
        {
            if (_protectedAdminIds.Contains(userId))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "This administrator account is protected and cannot be deleted."
                });
            }

            if (string.IsNullOrWhiteSpace(actingUserId))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "The signed-in administrator could not be identified."
                });
            }

            if (userId == actingUserId)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "You cannot delete your own account."
                });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "This staff account could not be found."
                });
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var administrators = await _userManager.GetUsersInRoleAsync("Admin");

                if (!administrators.Any(admin => admin.Id != user.Id))
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "You cannot delete the last administrator."
                    });
                }
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return result;
            }

            await transaction.CommitAsync(cancellationToken);
            return IdentityResult.Success;
        }
    }
}
