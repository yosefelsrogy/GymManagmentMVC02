using GymManagmentMVC02.MailHelpers;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
