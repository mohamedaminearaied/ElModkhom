using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElModkhom.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, ILogger<LoginModel> logger) : PageModel
{
    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public bool RememberMe { get; set; }
    public string ReturnUrl { get; set; } = "/";
    public string? Error { get; set; }

    public void OnGet(string? returnUrl = null) => ReturnUrl = Safe(returnUrl);

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = Safe(returnUrl);
        var lang = LanguageHelper.Current(Request);
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrEmpty(Password))
        {
            Error = L.T(lang, "Enter your e-mail and your password.", "Saisissez votre e-mail et votre mot de passe.");
            return Page();
        }

        var user = await userManager.FindByEmailAsync(Email.Trim());
        var result = await signInManager.PasswordSignInAsync(user?.UserName ?? Email.Trim(), Password, RememberMe, lockoutOnFailure: true);
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        if (result.Succeeded)
        {
            logger.LogInformation("SECURITY sign-in ok for user {UserId} from {Ip}", user?.Id, ip);
            return LocalRedirect(ReturnUrl);
        }
        if (result.IsLockedOut)
        {
            logger.LogWarning("SECURITY account locked after repeated failures: user {UserId} from {Ip}", user?.Id, ip);
            return RedirectToPage("./Lockout");
        }

        logger.LogWarning("SECURITY sign-in failed from {Ip}", ip);
        // Same message whether the e-mail or the password is wrong: no account enumeration.
        Error = L.T(lang, "Invalid e-mail or password.", "E-mail ou mot de passe incorrect.");
        return Page();
    }

    private string Safe(string? url) => !string.IsNullOrWhiteSpace(url) && Url.IsLocalUrl(url) ? url : "/";
}
