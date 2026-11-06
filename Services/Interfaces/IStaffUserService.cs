using DataAccessLayer.DTOs;

namespace Services.Interfaces;

public interface IStaffUserService
{
    Task<List<StaffUserSearchResultDTO>> SearchAsync(
        string searchTerm,
        CancellationToken cancellationToken = default);
}
