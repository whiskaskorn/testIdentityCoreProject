using testIdentity.Api.Handlers;

namespace testIdentity.Api.Endpoints;

public static class MapUserEndpoints
{
    public static void UserEndpoints(WebApplication app)
    {
        var auth = app.MapGroup("/auth");
        
        auth.MapPost("/registration", UserHandler.Registration);
        auth.MapPost("/login",UserHandler.Login);
        auth.MapGet("/confirm-email",UserHandler.ConfirmEmail);
        auth.MapPost("/logout",UserHandler.Logout).RequireAuthorization();
        auth.MapGet("/me",UserHandler.Me).RequireAuthorization();
        auth.MapPost("/forgot-password",UserHandler.ForgotPassword);
        auth.MapPost("/reset-password",UserHandler.ResetPassword);
    }
}