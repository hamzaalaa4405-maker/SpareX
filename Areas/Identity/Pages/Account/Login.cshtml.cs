using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpareX.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet() => ReturnUrl ??= Url.Content("~/");

    public async Task<IActionResult> OnPostAsync()
    {
        ReturnUrl ??= Url.Content("~/");
        if (Input.LogInAsAdmin == Input.LogInAsUser)
        {
            ModelState.AddModelError(string.Empty, "Choose exactly one account type.");
        }
        if (!ModelState.IsValid) return Page();

        var result = await _signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(Input.Email);
            var selectedRole = Input.LogInAsAdmin ? "Admin" : "User";

            // Choosing a role never grants it; the saved account must already have that role.
            if (user is not null && await _userManager.IsInRoleAsync(user, selectedRole))
            {
                return LocalRedirect(ReturnUrl);
            }

            await _signInManager.SignOutAsync();
            ModelState.AddModelError(string.Empty, "This account is not assigned to the selected role.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
        return Page();
    }

    public class LoginInput
    {
        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool LogInAsAdmin { get; set; }

        public bool LogInAsUser { get; set; } = true;

        [Display(Name = "Keep me signed in")]
        public bool RememberMe { get; set; }
    }
}
