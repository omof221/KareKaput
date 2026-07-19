using System.ComponentModel.DataAnnotations;
using KareKaput.Persistence.MsSql.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Parola zorunludur."), DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string Password { get; set; } = default!;

    public bool RememberMe { get; set; }
}

public class AuthController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager) : Controller
{
    [Route("/giris")]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost("/giris")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
                return LocalRedirect(returnUrl is { Length: > 0 } && Url.IsLocalUrl(returnUrl) ? returnUrl : "/Admin/Dashboard");
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme; hesap geçici olarak kilitlendi.");
                return View(model);
            }
        }

        ModelState.AddModelError(string.Empty, "E-posta veya parola hatalı.");
        return View(model);
    }

    [Authorize]
    [HttpPost("/cikis")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
