using Elele.Hrm.Domain.Entities;
using Elele.Hrm.WebUI.Models.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Elele.Hrm.Shared.Constants;

namespace Elele.Hrm.WebUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);

                    if (user == null || !user.IsActive)
                    {
                        ModelState.AddModelError(string.Empty, "Geçersiz giriþ denemesi.");
                        return View(model);
                    }

                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName,
                        model.Password,
                        model.RememberMe,
                        lockoutOnFailure: true);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Kullanýcý giriþ yaptý: {Email}", model.Email);

                        if (user.IsFirstLogin)
                        {
                            return RedirectToAction("ChangePassword");
                        }

                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }

                        if (await _userManager.IsInRoleAsync(user, RoleConstants.Admin))
                        {
                            return RedirectToAction("Index", "Admin");
                        }
                        else if (await _userManager.IsInRoleAsync(user, RoleConstants.Manager))
                        {
                            return RedirectToAction("Index", "Manager");
                        }
                        else if (await _userManager.IsInRoleAsync(user, RoleConstants.Employee))
                        {
                            return RedirectToAction("Index", "Employee");
                        }

                        return RedirectToAction("Index", "Home");
                    }

                    if (result.IsLockedOut)
                    {
                        _logger.LogWarning("Kullanýcý hesabý kilitlendi: {Email}", model.Email);
                        return RedirectToAction("Lockout");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Geçersiz giriþ denemesi.");
                    }
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, "Giriþ sýrasýnda hata oluþtu: {Email}", model.Email);
                    ModelState.AddModelError(string.Empty, "Giriþ sýrasýnda bir hata oluþtu.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                user.IsFirstLogin = false;
                await _userManager.UpdateAsync(user);
                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["Success"] = "Þifre baþarýyla deðiþtirildi.";

                if (await _userManager.IsInRoleAsync(user, RoleConstants.Admin))
                    return RedirectToAction("Index", "Admin");
                if (await _userManager.IsInRoleAsync(user, RoleConstants.Manager))
                    return RedirectToAction("Index", "Manager");
                return RedirectToAction("Index", "Employee");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("Kullanýcý çýkýþ yaptý.");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public IActionResult Lockout() => View();

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    IsActive = true,
                    IsFirstLogin = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, RoleConstants.Employee);
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation("Yeni kullanýcý oluþturuldu: {Email}", model.Email);
                    return RedirectToAction("ChangePassword");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
    }
}