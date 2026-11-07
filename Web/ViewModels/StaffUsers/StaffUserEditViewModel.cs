namespace Web.ViewModels.StaffUsers;

public class StaffUserEditViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string? UserName { get; set; }
    [System.ComponentModel.DataAnnotations.RegularExpression(
        Web.Validation.StaffEmailValidation.Pattern,
        ErrorMessage = Web.Validation.StaffEmailValidation.ErrorMessage)]
    public string? Email { get; set; }
    public List<string> Roles { get; set; } = new();
    public string? SelectedRole { get; set; }
    public StaffUserSearchViewModel Search { get; set; } = new();
    public bool IsProtected { get; set; }
}
