using System.ComponentModel.DataAnnotations;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Poizdui.Domain.Entities;

namespace Poizdui.IdentityServer.Pages.Account;

public class LoginModel(
    SignInManager<User> signInManager,
    IIdentityServerInteractionService interaction,
    ILogger<LoginModel> logger) : PageModel
{
    [BindProperty] public LoginInputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        logger.LogInformation("Login attempt for {Email}, ReturnUrl={ReturnUrl}", Input.Email, ReturnUrl);

        if (!ModelState.IsValid)
            return Page();

        var result = await signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            logger.LogInformation("Login succeeded. ReturnUrl={ReturnUrl}, IsValid={IsValid}, IsLocal={IsLocal}",
                ReturnUrl,
                interaction.IsValidReturnUrl(ReturnUrl),
                Url.IsLocalUrl(ReturnUrl));

            if (interaction.IsValidReturnUrl(ReturnUrl) || Url.IsLocalUrl(ReturnUrl))
                return Redirect(ReturnUrl!);

            return Redirect("~/");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Обліковий запис заблокований. Спробуйте пізніше.");
        else
            ModelState.AddModelError(string.Empty, "Невірний email або пароль.");

        return Page();
    }
}

public class LoginInputModel
{
    [Required(ErrorMessage = "Введіть email")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}