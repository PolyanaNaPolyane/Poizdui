using System.Security.Claims;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Poizdui.Domain.Entities;

namespace Poizdui.IdentityServer.Pages.Account;

public class ExternalLoginModel(
    SignInManager<User> signInManager,
    UserManager<User> userManager,
    IIdentityServerInteractionService interaction) : PageModel
{
    public IActionResult OnPost(string provider, string? returnUrl = null)
    {
        var callbackUrl = Url.Page("/Account/ExternalLogin",
            pageHandler: "Callback",
            values: new { returnUrl });

        var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, callbackUrl);
        return Challenge(properties, provider);
    }

    public async Task<IActionResult> OnGetCallbackAsync(string? returnUrl = null, string? remoteError = null)
    {
        if (remoteError != null)
            return RedirectToPage("/Account/Login", new { returnUrl });

        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info == null)
            return RedirectToPage("/Account/Login", new { returnUrl });

        var result = await signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

        if (result.Succeeded)
            return RedirectAfterLogin(returnUrl);

        var email = info.Principal.FindFirstValue(ClaimTypes.Email)
                    ?? info.Principal.FindFirstValue("email");

        if (string.IsNullOrEmpty(email))
            return RedirectToPage("/Account/Login", new { returnUrl });

        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? string.Empty;
            var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? string.Empty;

            user = new User
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                RegistrationDate = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow,
                EmailConfirmed = true,
            };

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return RedirectToPage("/Account/Login", new { returnUrl });

            await userManager.AddClaimsAsync(user,
            [
                new Claim("given_name", firstName),
                new Claim("family_name", lastName),
                new Claim("name", $"{firstName} {lastName}".Trim()),
            ]);
        }

        await userManager.AddLoginAsync(user, info);
        await signInManager.SignInAsync(user, isPersistent: false);

        return RedirectAfterLogin(returnUrl);
    }

    private IActionResult RedirectAfterLogin(string? returnUrl)
    {
        if (interaction.IsValidReturnUrl(returnUrl) || Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl!);

        return Redirect("~/");
    }
}