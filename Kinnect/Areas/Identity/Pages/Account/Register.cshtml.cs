using System.ComponentModel.DataAnnotations;
using Kinnect.Localization;
using Localize;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kinnect.Areas.Identity.Pages.Account;

public class RegisterModel(
    UserManager<ApplicationUser> userManager,
    IUserStore<ApplicationUser> userStore,
    SignInManager<ApplicationUser> signInManager,
    ILogger<RegisterModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; } = [];

    public class InputModel
    {
        [LocalizedRequired(KinnectStrings.Identity.Required)]
        [LocalizedEmailAddress(KinnectStrings.Identity.EmailInvalid)]
        [LocalizedDisplayName(KinnectStrings.Common.Email)]
        public string Email { get; set; } = string.Empty;

        [LocalizedRequired(KinnectStrings.Identity.Required)]
        [LocalizedStringLength(100, KinnectStrings.Identity.PasswordLength, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [LocalizedDisplayName(KinnectStrings.Identity.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [LocalizedDisplayName(KinnectStrings.Identity.ConfirmPassword)]
        [LocalizedCompare("Password", KinnectStrings.Identity.PasswordMismatch)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");
        ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new ApplicationUser();
        await userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);

        if (userStore is IUserEmailStore<ApplicationUser> emailStore)
        {
            await emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        }

        var result = await userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            logger.LogInformation("New user {Email} registered and is pending admin approval.", Input.Email);

            // Lock the account until an admin approves it
            await userManager.SetLockoutEnabledAsync(user, true);
            await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            return RedirectToPage("RegisterConfirmation");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}
