using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using MYAcademy_IdentityEmail.Models;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var email = user.Email ?? string.Empty;

            var model = new DashboardViewModel();

            model.InboxCount = await _context.Messages.CountAsync(x =>
                x.ReceiverEmail == email && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver);

            model.SentCount = await _context.Messages.CountAsync(x =>
                x.SenderEmail == email && !x.IsTrashedBySender && !x.IsDeletedBySender);

            model.UnreadCount = await _context.Messages.CountAsync(x =>
                x.ReceiverEmail == email && !x.IsRead && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver);

            model.StarredCount = await _context.Messages.CountAsync(x =>
                (x.ReceiverEmail == email && x.IsStarredByReceiver && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
             || (x.SenderEmail == email && x.IsStarredBySender && !x.IsTrashedBySender && !x.IsDeletedBySender));

            model.TrashCount = await _context.Messages.CountAsync(x =>
                (x.ReceiverEmail == email && x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
             || (x.SenderEmail == email && x.IsTrashedBySender && !x.IsDeletedBySender));

            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Today.AddDays(-i);
                var next = day.AddDays(1);

                model.Days.Add(day.ToString("dd MMM", Tr));
                model.IncomingPerDay.Add(await _context.Messages.CountAsync(x =>
                    x.ReceiverEmail == email && x.SendDate >= day && x.SendDate < next));
                model.OutgoingPerDay.Add(await _context.Messages.CountAsync(x =>
                    x.SenderEmail == email && x.SendDate >= day && x.SendDate < next));
            }

            return View(model);
        }
    }
}
