namespace Web.Validation;

public static class StaffEmailValidation
{
    public const string Pattern = @"^[^@\s]+@[^@\s.]+(?:\.[^@\s.]+)+$";
    public const string ErrorMessage = "Enter an email address with a domain ending, such as name@example.com or name@example.se.";
}
