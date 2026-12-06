using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;

        public LoginController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(
                userLoginViewModel.Username,
                userLoginViewModel.Password,
                userLoginViewModel.RememberMe,
                true);

            if (result.IsLockedOut) {

                ModelState.AddModelError("", "Çok fazla hatalı deneme yaptınız. Hesabınız 2 dakika kilitlendi, sonra tekrar deneyin.");
                return View(userLoginViewModel);
            }

            if(result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Giriş yapabilmek için önce e-posta adresinizi doğrulamalısınız.");
                return View(userLoginViewModel);
            }


            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(userLoginViewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("SignIn");
        }
    }
}