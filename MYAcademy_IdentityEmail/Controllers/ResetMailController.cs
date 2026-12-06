using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;
using MYAcademy_IdentityEmail.Services;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class ResetMailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;

        public ResetMailController(UserManager<AppUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if(user != null && user.EmailConfirmed)
            {
               var Temptoken = await _userManager.GeneratePasswordResetTokenAsync(user);
               var TokenLink = Url.Action("ResetPassword", "ResetMail", new { email = user.Email, token = Temptoken }, Request.Scheme, Request.Host.ToString());
               await _emailService.SendPasswordResetMailAsync(user.Email, user.Name + " " + user.SurName, TokenLink);
            }
            TempData["Info"] = "Eğer bu adres kayıtlıysa ve doğrulanmışsa, şifre sıfırlama linki gönderildi.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index");
            }

            var model = new ResetPasswordViewModel { Email = email, Token = token };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Bağlantı geçersiz ya da süresi dolmuş.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
            if (result.Succeeded)
            {
                TempData["Success"] = "Şifreniz değiştirildi, giriş yapabilirsiniz.";
                return RedirectToAction("SignIn", "Login");
            }

            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);

            return View(model);
        }



    }
}
