namespace testIdentity.Api.DTOs;

public class UserRegistrationDTO
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}

public class UserLoginDTO
{
    public string? Email { get; set; }
    public string? Password { get; set; }
    public bool RememberMe { get; set; } = false;
}

public class UserForgotPasswordDTO
{
    public string? Email { get; set; }
}

public class UserResetPasswordDTO
{
    public string? Email { get; set; }
    public string? Token { get; set; }
    public string? NewPassword { get; set; }
}