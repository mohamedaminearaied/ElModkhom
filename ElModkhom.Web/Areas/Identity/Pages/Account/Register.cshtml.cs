using System.Net.Mail;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElModkhom.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager, ILogger<RegisterModel> logger) : PageModel
{
    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty] public string ConfirmPassword { get; set; } = "";
    [BindProperty] public string? Website { get; set; }   // honeypot: real people never fill this hidden field
    public string ReturnUrl { get; set; } = "/";
    public List<string> Errors { get; set; } = new();

    public void OnGet(string? returnUrl = null) => ReturnUrl = Safe(returnUrl);

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = Safe(returnUrl);
        var lang = LanguageHelper.Current(Request);
        string T(string en, string fr) => L.T(lang, en, fr);

        if (!string.IsNullOrWhiteSpace(Website))
        {
            logger.LogWarning("SECURITY honeypot triggered on registration from {Ip}", HttpContext.Connection.RemoteIpAddress);
            Errors.Add(T("Registration could not be completed.", "L'inscription n'a pas pu être finalisée."));
            return Page();
        }

        Email = (Email ?? "").Trim();
        if (!IsEmail(Email)) Errors.Add(T("Enter a valid e-mail address.", "Saisissez une adresse e-mail valide."));
        if (Password != ConfirmPassword) Errors.Add(T("The two passwords do not match.", "Les deux mots de passe ne correspondent pas."));
        if (Errors.Count > 0) return Page();

        var user = new IdentityUser { UserName = Email, Email = Email };
        var result = await userManager.CreateAsync(user, Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) Errors.Add(Map(e, lang));
            return Page();
        }

        if (await roleManager.RoleExistsAsync("Customer")) await userManager.AddToRoleAsync(user, "Customer");
        logger.LogInformation("SECURITY account created: user {UserId}", user.Id);
        await signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(ReturnUrl);
    }

    private static bool IsEmail(string s)
    {
        try { return s.Length <= 200 && new MailAddress(s).Address == s; } catch { return false; }
    }

    private static string Map(IdentityError e, string lang) => e.Code switch
    {
        "PasswordTooShort" => L.T(lang, "The password must have at least 8 characters.", "Le mot de passe doit contenir au moins 8 caractères."),
        "PasswordRequiresDigit" => L.T(lang, "The password needs at least one digit.", "Le mot de passe doit contenir au moins un chiffre."),
        "PasswordRequiresLower" => L.T(lang, "The password needs at least one lowercase letter.", "Le mot de passe doit contenir au moins une minuscule."),
        "PasswordRequiresUpper" => L.T(lang, "The password needs at least one uppercase letter.", "Le mot de passe doit contenir au moins une majuscule."),
        "DuplicateUserName" or "DuplicateEmail" => L.T(lang, "An account with this e-mail already exists.", "Un compte avec cet e-mail existe déjà."),
        _ => e.Description
    };

    private string Safe(string? url) => !string.IsNullOrWhiteSpace(url) && Url.IsLocalUrl(url) ? url : "/";
}
