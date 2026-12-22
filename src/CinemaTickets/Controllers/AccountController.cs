using cinemaTickets.Models;
using cinemaTickets.Models.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginFormModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginFormModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            // After several wrong passwords the account is locked for a few minutes.
            var result = await _signInManager.PasswordSignInAsync(form.Email, form.Password, isPersistent: false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Wrong email or password");
                return View(form);
            }

            // Only addresses in this site are allowed, so nobody can send the user to a fake page.
            return Url.IsLocalUrl(form.ReturnUrl) ? Redirect(form.ReturnUrl) : RedirectToAction("Index", "Movies");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Movies");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
