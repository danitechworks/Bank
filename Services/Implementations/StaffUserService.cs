using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Identity;
using Services.Interfaces;

namespace Services.Implementations;

public class StaffUserService : IStaffUserService
{
    private readonly IStaffUserRepository _repository;

    public StaffUserService(IStaffUserRepository repository)
    {
        _repository = repository;
    }

    public Task<List<StaffUserSearchResultDTO>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        return _repository.SearchAsync(searchTerm, cancellationToken);
    }

    public Task<StaffUserEditDTO?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(userId, cancellationToken);
    }

    public Task<IdentityResult> UpdateAsync(string userId, string email, string selectedRole, CancellationToken cancellationToken = default)
    {
        return _repository.UpdateAsync(userId, email, selectedRole, cancellationToken);
    }

    public Task<IdentityResult> DeleteAsync(string userId, string actingUserId, CancellationToken cancellationToken = default)
    {
        return _repository.DeleteAsync(userId, actingUserId, cancellationToken);
    }
}
