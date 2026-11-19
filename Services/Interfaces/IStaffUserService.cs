using DataAccessLayer.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Services.Interfaces;

public interface IStaffUserService
{
    Task<List<StaffUserSearchResultDTO>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<StaffUserEditDTO?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<IdentityResult> UpdateAsync(string userId, string email, string selectedRole, CancellationToken cancellationToken = default);
    Task<IdentityResult> DeleteAsync(string userId, string actingUserId, CancellationToken cancellationToken = default);
}
