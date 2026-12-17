using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SpareX.Areas.Identity.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;

    public LogoutModel(SignInManager<IdentityUser> signInManager) => _signInManager = signInManager;

    public void OnGet() { }

    public async Task OnPostAsync()
    {
        await _signInManager.SignOutAsync();
        Response.Redirect(Url.Content("~/"));
    }
}
