using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Services;
using System.Security.Cryptography;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class ConfirmMailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly EmailContext _context;

        public ConfirmMailController(UserManager<AppUser> userManager, IEmailService emailService, EmailContext context)
        {
            _userManager = userManager;
            _emailService = emailService;
            _context = context;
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

            var defaults = new[] { "İş", "Kişisel", "Önemli", "Eğitim", "Finans", "Diğer" };
            foreach (var name in defaults)
            {
                _context.Categories.Add(new Category
                {
                    CategoryName = name,
                    OwnerId = user.Id
                });
            }
            await _context.SaveChangesAsync();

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
