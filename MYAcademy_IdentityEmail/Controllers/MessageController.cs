using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;
using NuGet.Packaging.Signing;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<string> CurrentEmailAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Email ?? string.Empty;
        }

        private static IQueryable<Message> ApplySearch(IQueryable<Message> query, string? q, int? categoryId, bool asReceiver)
        {
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.Subject.Contains(q)
                                      || x.MessageDetail.Contains(q)
                                      || x.SenderEmail.Contains(q)
                                      || x.ReceiverEmail.Contains(q));
            }
            if (categoryId.HasValue)
            {
                query = asReceiver
                    ? query.Where(x => x.ReceiverCategoryId == categoryId.Value)
                    : query.Where(x => x.SenderCategoryId == categoryId.Value);
            }
            return query;
        }

        public async Task<IActionResult> Inbox(string? q, int? categoryId)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.ReceiverCategory)
                .Where(x => x.ReceiverEmail == email && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver);

            ViewBag.Query = q;
            return View(await ApplySearch(query, q, categoryId, asReceiver: true).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Sendbox(string? q, int? categoryId)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.SenderCategory)
                .Where(x => x.SenderEmail == email && !x.IsTrashedBySender && !x.IsDeletedBySender);

            ViewBag.Query = q;
            return View(await ApplySearch(query, q, categoryId, asReceiver: false).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Starred(string? q)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.SenderCategory).Include(x => x.ReceiverCategory)
                .Where(x => (x.ReceiverEmail == email && x.IsStarredByReceiver && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                         || (x.SenderEmail == email && x.IsStarredBySender && !x.IsTrashedBySender && !x.IsDeletedBySender));

            ViewBag.Query = q;
            ViewBag.Folder = "Starred";
            return View("Folder", await ApplySearch(query, q, null, asReceiver: true).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Trash(string? q)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.SenderCategory).Include(x => x.ReceiverCategory)
                .Where(x => (x.ReceiverEmail == email && x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                         || (x.SenderEmail == email && x.IsTrashedBySender && !x.IsDeletedBySender));

            ViewBag.Query = q;
            ViewBag.Folder = "Trash";
            return View("Folder", await ApplySearch(query, q, null, asReceiver: true).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var email = user?.Email ?? string.Empty;
            var message = await _context.Messages.Include(x => x.SenderCategory).Include(x => x.ReceiverCategory).FirstOrDefaultAsync(x => x.MessageID == id);

            if (message == null || (email != message.SenderEmail && email != message.ReceiverEmail))
            {
                return NotFound();
            }

            var isReceiver = message.ReceiverEmail == email;

            ViewBag.IsReceiver = isReceiver;
            ViewBag.IsTrashed = isReceiver ? message.IsTrashedByReceiver : message.IsTrashedBySender;
            ViewBag.Categories = await _context.Categories
           .Where(x => x.OwnerId == user.Id)
           .OrderBy(x => x.CategoryName)
           .ToListAsync();
            ViewBag.CurrentCategoryId = isReceiver ? message.ReceiverCategoryId : message.SenderCategoryId;
            if (isReceiver && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return View("MessageDetails", message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            var email = await CurrentEmailAsync();
            var message = await _context.Messages.FindAsync(id);
            if (message == null || (email != message.SenderEmail && email != message.ReceiverEmail))
            {
                return NotFound();
            }
            if (message.ReceiverEmail == email)
            {
                message.IsRead = false;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Inbox");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStar(int id)
        {
            var email = await CurrentEmailAsync();
            var message = await _context.Messages.FindAsync(id);
            if (message == null || (email != message.SenderEmail && email != message.ReceiverEmail))
            {
                return NotFound();
            }
            if (message.ReceiverEmail == email) message.IsStarredByReceiver = !message.IsStarredByReceiver;
            if (message.SenderEmail == email) message.IsStarredBySender = !message.IsStarredBySender;
            await _context.SaveChangesAsync();
            return RedirectToAction("MessageDetail", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var email = await CurrentEmailAsync();
            var message = await _context.Messages.FindAsync(id);
            if (message == null || (email != message.SenderEmail && email != message.ReceiverEmail))
            {
                return NotFound();
            }
            var wasReceiver = message.ReceiverEmail == email;
            SetTrashed(message, email, true);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj çöp kutusuna taşındı.";
            return RedirectToAction(wasReceiver ? "Inbox" : "Sendbox");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bulk(string operation, int[] ids, string? returnAction)
        {
            var email = await CurrentEmailAsync();
            var messages = await _context.Messages
                .Where(x => ids.Contains(x.MessageID) && (x.SenderEmail == email || x.ReceiverEmail == email))
                .ToListAsync();

            foreach (var m in messages)
            {
                switch (operation)
                {
                    case "read":
                        if (m.ReceiverEmail == email) m.IsRead = true;
                        break;
                    case "unread":
                        if (m.ReceiverEmail == email) m.IsRead = false;
                        break;
                    case "trash":
                        SetTrashed(m, email, true);
                        break;
                    case "restore":
                        SetTrashed(m, email, false);
                        break;
                    case "delete":
                        if (m.ReceiverEmail == email) m.IsDeletedByReceiver = true;
                        if (m.SenderEmail == email) m.IsDeletedBySender = true;
                        break;
                    case "unstar":
                        if (m.ReceiverEmail == email) m.IsStarredByReceiver = false;
                        if (m.SenderEmail == email) m.IsStarredBySender = false;
                        break;
                }
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = operation switch
            {
                "read" => $"{messages.Count} mesaj okundu olarak işaretlendi.",
                "unread" => $"{messages.Count} mesaj okunmadı olarak işaretlendi.",
                "trash" => $"{messages.Count} mesaj çöp kutusuna taşındı.",
                "restore" => $"{messages.Count} mesaj geri yüklendi.",
                "delete" => $"{messages.Count} mesaj kalıcı olarak silindi.",
                "unstar" => $"{messages.Count} mesajın yıldızı kaldırıldı.",
                _ => null
            };

            var allowed = new[] { "Inbox", "Sendbox", "Starred", "Trash" };
            return RedirectToAction(allowed.Contains(returnAction) ? returnAction : "Inbox");
        }

        private static void SetTrashed(Message m, string email, bool value)
        {
            if (m.ReceiverEmail == email) m.IsTrashedByReceiver = value;
            if (m.SenderEmail == email) m.IsTrashedBySender = value;
        }

        private async Task<List<AppUser>> GetRecipientsAsync(string currentEmail)
        {
            return await _userManager.Users
                .Where(x => x.EmailConfirmed && x.Email != currentEmail)
                .OrderBy(x => x.Name).ThenBy(x => x.SurName)
                .ToListAsync();
        }

        public async Task<IActionResult> CreateMessage(int? replyTo, int? forward)
        {
            var email = await CurrentEmailAsync();
            var model = new Message();
            var sourceId = replyTo ?? forward;

            if (sourceId.HasValue)
            {
                var source = await _context.Messages.FindAsync(sourceId.Value);
                if (source != null && (source.SenderEmail == email || source.ReceiverEmail == email))
                {
                    var quoted = $"\n\n----- {source.SendDate:dd.MM.yyyy HH:mm} tarihinde {source.SenderEmail} yazdı -----\n{source.MessageDetail}";
                    if (replyTo.HasValue)
                    {
                        model.ReceiverEmail = source.SenderEmail == email ? source.ReceiverEmail : source.SenderEmail;
                        model.Subject = source.Subject.StartsWith("Ynt:") ? source.Subject : "Ynt: " + source.Subject;
                    }
                    else
                    {
                        model.Subject = source.Subject.StartsWith("İlt:") ? source.Subject : "İlt: " + source.Subject;
                    }
                    model.MessageDetail = quoted;
                }
            }

            ViewBag.SenderEmail = email;
            ViewBag.Recipients = await GetRecipientsAsync(email);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var email = await CurrentEmailAsync();

            ModelState.Remove(nameof(Message.SenderEmail));
            ModelState.Remove(nameof(Message.SenderCategory));
            ModelState.Remove(nameof(Message.ReceiverCategory));

            if (!string.IsNullOrWhiteSpace(message.ReceiverEmail))
            {
                message.ReceiverEmail = message.ReceiverEmail.Trim();
                var receiver = await _userManager.FindByEmailAsync(message.ReceiverEmail);
                if (receiver == null || !receiver.EmailConfirmed)
                {
                    ModelState.AddModelError(nameof(Message.ReceiverEmail), "Bu adres IntraMessage'a kayıtlı bir şirket çalışanına ait değil. Dış adreslere mesaj gönderilemez.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.SenderEmail = email;
                ViewBag.Recipients = await GetRecipientsAsync(email);
                return View(message);
            }

            message.MessageID = 0;
            message.SenderEmail = email;
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            message.SenderCategoryId = null;
            message.ReceiverCategoryId = null;

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesajınız gönderildi.";
            return RedirectToAction("Sendbox");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCategory(int id, int? categoryId)
        {
            var user = await _userManager.GetUserAsync(User);
            var messages = await _context.Messages.Where(x => x.MessageID == id && (x.SenderEmail == user.Email || x.ReceiverEmail == user.Email)).ToListAsync();
            var category = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryID == categoryId && x.OwnerId == user.Id);
            if(categoryId.HasValue && category != null)
            {
                if (messages.Any()) {
                var message = messages.First();
                if (message.SenderEmail == user.Email)
                {
                    message.SenderCategoryId = categoryId;
                }
                if (message.ReceiverEmail == user.Email)
                {
                    message.ReceiverCategoryId = categoryId;
                }
                await _context.SaveChangesAsync();
            }
        }
            return RedirectToAction("MessageDetail", new { id });
        }
    }
}
