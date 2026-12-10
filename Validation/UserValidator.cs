using FluentValidation;
using testIdentity.Api.DTOs;

namespace testIdentity.Api.Validation;

public class ValidatorUserRegistration : AbstractValidator<UserRegistrationDTO>
{
    public ValidatorUserRegistration()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Поле не може бути пустим!").Length(3,30).WithMessage("Ім'я має бути від 3 до 30 символів");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}

public class ValidatorUserLogin : AbstractValidator<UserLoginDTO>
{
    public ValidatorUserLogin()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}

public class ValidatorUserForgotPassword : AbstractValidator<UserForgotPasswordDTO>
{
    public ValidatorUserForgotPassword()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
    }
}

public class ValidatorUserResetPassword : AbstractValidator<UserResetPasswordDTO>
{
    public ValidatorUserResetPassword()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Поле не може бути пустим!").EmailAddress().WithMessage("Некоретний формат пошти!");
        RuleFor(x => x.Token).NotEmpty().WithMessage("Поле не може бути пустим!");
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage("Поле не може бути пустим!");
    }
}