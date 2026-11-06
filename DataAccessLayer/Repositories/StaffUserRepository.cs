using DataAccessLayer.Context;
using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class StaffUserRepository : IStaffUserRepository
    {
        private readonly BankDbContext _context;

        public StaffUserRepository(BankDbContext context)
        {
            _context = context;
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
    }
}
