namespace DataAccessLayer.DTOs;

public class StaffUserEditDTO
{
    public string UserId { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool IsProtected { get; set; }
}
