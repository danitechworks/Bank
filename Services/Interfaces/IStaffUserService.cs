using DataAccessLayer.DTOs;

namespace Services.Interfaces;

public interface IStaffUserService
{
    Task<List<StaffUserSearchResultDTO>> SearchAsync(string searchTerm,CancellationToken cancellationToken = default);

    Task<StaffUserEditDTO?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
}
