using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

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

        private static IQueryable<Message> ApplySearch(IQueryable<Message> query, string? q, int? categoryId)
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
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }
            return query;
        }

        // ---------------- Klasörler ----------------

        public async Task<IActionResult> Inbox(string? q, int? categoryId)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.Category)
                .Where(x => x.ReceiverEmail == email && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver);

            ViewBag.Query = q;
            return View(await ApplySearch(query, q, categoryId).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Sendbox(string? q, int? categoryId)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.Category)
                .Where(x => x.SenderEmail == email && !x.IsTrashedBySender && !x.IsDeletedBySender);

            ViewBag.Query = q;
            return View(await ApplySearch(query, q, categoryId).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Starred(string? q)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.Category)
                .Where(x => (x.ReceiverEmail == email && x.IsStarredByReceiver && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                         || (x.SenderEmail == email && x.IsStarredBySender && !x.IsTrashedBySender && !x.IsDeletedBySender));

            ViewBag.Query = q;
            ViewBag.Folder = "Starred";
            return View("Folder", await ApplySearch(query, q, null).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        public async Task<IActionResult> Trash(string? q)
        {
            var email = await CurrentEmailAsync();
            var query = _context.Messages.Include(x => x.Category)
                .Where(x => (x.ReceiverEmail == email && x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                         || (x.SenderEmail == email && x.IsTrashedBySender && !x.IsDeletedBySender));

            ViewBag.Query = q;
            ViewBag.Folder = "Trash";
            return View("Folder", await ApplySearch(query, q, null).OrderByDescending(x => x.SendDate).ToListAsync());
        }

        // ---------------- Detay ----------------

        public async Task<IActionResult> MessageDetail(int id)
        {
            var email = await CurrentEmailAsync();
            var message = await _context.Messages.Include(x => x.Category).FirstOrDefaultAsync(x => x.MessageID == id);

            if (message == null || (email != message.SenderEmail && email != message.ReceiverEmail))
            {
                return NotFound();
            }

            var isReceiver = message.ReceiverEmail == email;
            ViewBag.IsReceiver = isReceiver;
            ViewBag.IsTrashed = isReceiver ? message.IsTrashedByReceiver : message.IsTrashedBySender;

            if (isReceiver && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return View("MessageDetails", message);
        }

        // ---------------- Tekil işlemler ----------------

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

        // ---------------- Toplu işlemler (liste sayfaları) ----------------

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

        // ---------------- Yeni mesaj / yanıtla / ilet ----------------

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
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var email = await CurrentEmailAsync();

            // Sunucu tarafında doldurulan alanlar formdan gelmez
            ModelState.Remove(nameof(Message.SenderEmail));
            ModelState.Remove(nameof(Message.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.SenderEmail = email;
                return View(message);
            }

            // Varsayılan kategori yoksa oluştur (FK hatasını önler)
            var category = await _context.Categories.OrderBy(x => x.CategoryID).FirstOrDefaultAsync();
            if (category == null)
            {
                category = new Category { CategoryName = "Genel" };
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }

            message.MessageID = 0;
            message.SenderEmail = email;
            message.SendDate = DateTime.Now;
            message.IsRead = false;
            message.CategoryId = category.CategoryID;

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesajınız gönderildi.";
            return RedirectToAction("Sendbox");
        }
    }
}
