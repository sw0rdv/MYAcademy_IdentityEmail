using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Services;
using System.Security.Cryptography;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class ConfirmMailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;


        public ConfirmMailController(UserManager<AppUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;

        }
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Email = TempData["Email"];
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string email, int code)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ModelState.AddModelError("", "Doğrulama yapılamadı. Lütfen tekrar deneyin.");
                ViewBag.Email = email;
                return View();
            }
            if (user.ValidCode != code || user.ValidCodeExpireAt < DateTime.Now)
            {
                ModelState.AddModelError("", "Kod hatalı ya da süresi dolmuş. Süre dolduysa yeni kod isteyin.");
                ViewBag.Email = email;
                return View();
            }
            user.EmailConfirmed = true;
            user.ValidCode = null;
            user.ValidCodeExpireAt = null;
            await _userManager.UpdateAsync(user);
            return RedirectToAction("SignIn", "Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resend(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || user.EmailConfirmed == true)
            {
                    TempData["Info"] = "Bu adres kayıtlıysa ve doğrulanmamışsa yeni kod gönderildi.";
                    TempData["Email"] = email;
                    return RedirectToAction("Index");
            }

            if (user.ValidCodeExpireAt > DateTime.Now)
            {
                TempData["Info"] = "Mevcut kodunuzun süresi dolmadı, mailinizi kontrol edin.";
                TempData["Email"] = email;
                return RedirectToAction("Index");
            }

            int code = RandomNumberGenerator.GetInt32(100000, 1000000);
            user.ValidCode = code;
            user.ValidCodeExpireAt = DateTime.Now.AddSeconds(120);
            await _userManager.UpdateAsync(user);

            await _emailService.SendActivationMailAsync(user.Email, user.Name + " " + user.SurName, code);
            TempData["Info"] = "Yeni kod gönderildi.";
            TempData["Email"] = email;
            return RedirectToAction("Index");
        }
    }
}
