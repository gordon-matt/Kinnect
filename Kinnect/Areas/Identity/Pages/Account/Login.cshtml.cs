using System.ComponentModel.DataAnnotations;
using Kinnect.Localization;
using Localize;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kinnect.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel(
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [LocalizedRequired(KinnectStrings.Identity.Required)]
        [LocalizedDisplayName(KinnectStrings.Common.Email)]
        public string Email { get; set; } = string.Empty;

        [LocalizedRequired(KinnectStrings.Identity.Required)]
        [DataType(DataType.Password)]
        [LocalizedDisplayName(KinnectStrings.Identity.Password)]
        public string Password { get; set; } = string.Empty;

        [LocalizedDisplayName(KinnectStrings.Identity.RememberMe)]
        public bool RememberMe { get; set; }
    }

    public Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
        return Task.CompletedTask;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await userManager.FindByEmailAsync(Input.Email)
            ?? await userManager.FindByNameAsync(Input.Email);

        if (user?.UserName is string userName)
        {
            var result = await signInManager.PasswordSignInAsync(
                userName,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                logger.LogInformation("User {UserName} signed in", userName);
                return LocalRedirect(ReturnUrl);
            }

            if (result.RequiresTwoFactor)
            {
                return RedirectToPage("./LoginWith2fa", new { ReturnUrl, Input.RememberMe });
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, KinnectText.Text(KinnectStrings.Identity.Locked));
                return Page();
            }
        }

        ModelState.AddModelError(string.Empty, KinnectText.Text(KinnectStrings.Identity.InvalidLogin));
        return Page();
    }
}
