using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.ViewComponents.MessageLayoutStyleComponentPartial
{
    public class SidebarViewModel
    {
        public int InboxUnread { get; set; }
        public int Starred { get; set; }
        public int Trash { get; set; }
        public List<Category> Categories { get; set; } = new();
        public string ActiveAction { get; set; } = "";
    }

    public class _MessageLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageLayoutSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new SidebarViewModel
            {
                ActiveAction = ViewContext.RouteData.Values["action"]?.ToString() ?? ""
            };

            var user = await _userManager.GetUserAsync(HttpContext.User);
            var email = user?.Email;
            if (email != null)
            {
                // Sayaçlar, Inbox/Starred/Trash sayfalarındaki sorgularla birebir aynı koşulları kullanır
                model.InboxUnread = await _context.Messages.CountAsync(x =>
                    x.ReceiverEmail == email && !x.IsRead && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver);

                model.Starred = await _context.Messages.CountAsync(x =>
                    (x.ReceiverEmail == email && x.IsStarredByReceiver && !x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                 || (x.SenderEmail == email && x.IsStarredBySender && !x.IsTrashedBySender && !x.IsDeletedBySender));

                model.Trash = await _context.Messages.CountAsync(x =>
                    (x.ReceiverEmail == email && x.IsTrashedByReceiver && !x.IsDeletedByReceiver)
                 || (x.SenderEmail == email && x.IsTrashedBySender && !x.IsDeletedBySender));
            }

            model.Categories = await _context.Categories.OrderBy(x => x.CategoryName).ToListAsync();
            return View(model);
        }
    }
}
