using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using testIdentity.Api.Data;
using testIdentity.Api.DTOs;
using testIdentity.Api.Models;

namespace testIdentity.Api.Handlers;

public class UserHandler
{
    public static async Task<IResult> Registration(UserRegistrationDTO dto,IValidator<UserRegistrationDTO> validator, AppDbContext db,UserManager<AppUser> userManager)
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

        if (!result.Succeeded)
        {
            return Results.Unauthorized();
        }
        
        return Results.Ok();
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
}