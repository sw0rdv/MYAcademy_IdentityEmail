namespace MYAcademy_IdentityEmail.Services
{
    public interface IEmailService
    {
        Task SendActivationMailAsync(string toEmail, string fullName, int code);
        Task SendPasswordResetMailAsync(string toEmail, string fullName, string resetLink);
    }
}
