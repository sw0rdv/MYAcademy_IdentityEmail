using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.Models
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Bağlantı geçersiz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bağlantı geçersiz.")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen yeni şifrenizi girin.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Lütfen şifrenizi tekrar girin.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}