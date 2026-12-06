using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Utils;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;
using MYAcademy_IdentityEmail.Services;
using System.Security.Cryptography;
namespace MYAcademy_IdentityEmail.Controllers;

public class RegisterController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _emailService;

    public RegisterController(UserManager<AppUser> userManager, IEmailService emailService)
    {
        _userManager = userManager;
        _emailService = emailService;
    }

    public IActionResult SignUp() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> SignUp(UserRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        { 
            return View(model);
        }
        int code = RandomNumberGenerator.GetInt32(100000, 1000000);

        var appUser = new AppUser
        {
            Name = model.Name,
            SurName = model.Surname,
            Email = model.Email,
            UserName = model.Username,
            ValidCode = code,
            ValidCodeExpireAt = DateTime.Now.AddSeconds(120)
        };

        var result = await _userManager.CreateAsync(appUser, model.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);
            return View(model);
        }

        await _emailService.SendActivationMailAsync(model.Email,model.Name+" "+model.Surname, code);
        TempData["Email"] = model.Email;
        return RedirectToAction("Index", "ConfirmMail");
    }


}