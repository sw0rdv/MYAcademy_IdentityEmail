using System.ComponentModel.DataAnnotations;

namespace MYAcademy_IdentityEmail.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "Lütfen adınızı girin. Boş Olamaz")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Lütfen soyadınızı girin.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Lütfen e-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin. Örnek xx@gmail.com")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lütfen kullanıcı adınızı girin.")]
        [StringLength(20, ErrorMessage = "Kullanıcı adı en fazla 20 karakter olabilir.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Lütfen şifrenizi girin.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter ve Büyük/Küçük harf içermeli 1 adet özel karakter olmalıdır.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Lütfen şifrenizi tekrar girin.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
        public string ConfirmPassword { get; set; }

    }
}
