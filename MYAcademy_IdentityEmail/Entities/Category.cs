using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_IdentityEmail.Entities
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string OwnerId { get; set; } = string.Empty;
    }
    }
