using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_IdentityEmail.Entities
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public string? ImageURL { get; set; }
        public string? Description { get; set; }
        public int? ValidCode { get; set; }
        public DateTime? ValidCodeExpireAt { get; set; }

    }
}
