using System.Security.Claims;
using FluentValidation;
using MailKit;
using Microsoft.AspNetCore.Identity;
using testIdentity.Api.Data;
using testIdentity.Api.DTOs;
using testIdentity.Api.Models;
using testIdentity.Api.Services;

namespace testIdentity.Api.Handlers;

public class UserHandler
{
    public static async Task<IResult> Registration(MyMailService myMailService,HttpRequest request,UserRegistrationDTO dto,IValidator<UserRegistrationDTO> validator, AppDbContext db,UserManager<AppUser> userManager)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        using var transaction = await db.Database.BeginTransactionAsync();

        var user = new AppUser
        {
            UserName = dto.Username,
            Email = dto.Email
        };
        var result = await userManager.CreateAsync(user,dto.Password!);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }

        await transaction.CommitAsync();

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var link = $"{request.Scheme}://{request.Host}/auth/confirm-email" +
               $"?userId={user.Id}&token={Uri.EscapeDataString(token)}";
        
        await myMailService.MessageEmail(1,user.UserName!,user.Email!,link);

        return Results.Created();
    }

    public static async Task<IResult> Login(UserLoginDTO dto,IValidator<UserLoginDTO> validator, UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
    {
        var validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }
        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.Unauthorized();
        }

        var result = await signInManager.PasswordSignInAsync(user,dto.Password!,isPersistent: dto.RememberMe,lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            return Results.Problem("Забагато спроб. Спробуйте пізніше.",statusCode: 423);
        }

        if(result.IsNotAllowed)
        {
            return Results.Problem("Підтвердіть пошту", statusCode: 403);
        }
        
        if (!result.Succeeded)
        {
            return Results.Unauthorized();
        }
        
        return Results.Ok();
    }

    public static async Task<IResult> ConfirmEmail(string userId,string token,UserManager<AppUser> userManager)
    {
        var user = await userManager.FindByIdAsync(userId);
        if(user == null)
        {
            return Results.BadRequest("Користувача не знайдено!");
        }
        var result = await userManager.ConfirmEmailAsync(user,token);
        if (!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }

        return Results.Ok("Пошту підтверджено");
    }

    public static async Task<IResult> Logout(SignInManager<AppUser> signInManager)
    {
        await signInManager.SignOutAsync();
        return Results.NoContent();
    }

    public static IResult Me(ClaimsPrincipal claimsUser)
    {
        return Results.Ok(claimsUser.Identity?.Name);
    }

    public static async Task<IResult> ForgotPassword(MyMailService myMailService,HttpRequest request,IValidator<UserForgotPasswordDTO> validator,UserForgotPasswordDTO dto,UserManager<AppUser> userManager)
    {
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Користувач не знайден.");
        }
        bool isConfirmedEmail = await userManager.IsEmailConfirmedAsync(user);
        if (!isConfirmedEmail)
        {
            return Results.BadRequest("Пошта не підтверджена!");
        }
        var resetPasswordToken = await userManager.GeneratePasswordResetTokenAsync(user);
        
        await myMailService.MessageEmail(2,user.UserName!,user.Email!,resetPasswordToken);
        return Results.Ok();
    }

    public static async Task<IResult> ResetPassword(IValidator<UserResetPasswordDTO> validator,UserResetPasswordDTO dto,UserManager<AppUser> userManager)
    {
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }
        var user = await userManager.FindByEmailAsync(dto.Email!);
        if(user == null)
        {
            return Results.BadRequest("Користувач не знайден.");
        }
        var result = await userManager.ResetPasswordAsync(user,dto.Token!, dto.NewPassword!);
        if(!result.Succeeded)
        {
            return Results.BadRequest(result.Errors);
        }
        return Results.Ok();
    }
}