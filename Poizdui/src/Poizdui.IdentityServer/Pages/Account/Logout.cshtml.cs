using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Poizdui.Domain.Entities;

namespace Poizdui.IdentityServer.Pages.Account;

public class LogoutModel(
    SignInManager<User> signInManager,
    IIdentityServerInteractionService interaction) : PageModel
{
    public string? PostLogoutRedirectUri { get; set; }

    public async Task<IActionResult> OnGetAsync(string? logoutId = null)
    {
        await signInManager.SignOutAsync();

        var context = await interaction.GetLogoutContextAsync(logoutId);
        PostLogoutRedirectUri = context?.PostLogoutRedirectUri;

        if (!string.IsNullOrEmpty(PostLogoutRedirectUri))
            return Redirect(PostLogoutRedirectUri);

        return Page();
    }
}
