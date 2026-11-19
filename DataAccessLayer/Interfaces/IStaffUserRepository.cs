using DataAccessLayer.DTOs;
using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Interfaces
{
    public interface IStaffUserRepository
    {
        // <param name="searchTerm">The term to search for in user names and emails.</param>
        // <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        Task<List<StaffUserSearchResultDTO>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
        Task<StaffUserEditDTO?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<IdentityResult> UpdateAsync(string userId, string email, string selectedRole, CancellationToken cancellationToken = default);
        Task<IdentityResult> DeleteAsync(string userId, string actingUserId, CancellationToken cancellationToken = default);
    }
}
