namespace Web.ViewModels.StaffUsers;

public class StaffUserDeleteViewModel
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public bool IsProtected { get; set; }
    public List<string> Roles { get; set; } = new();
    public StaffUserSearchViewModel Search { get; set; } = new();
}