
namespace API.services.interfaceService
{
 
 public interface IEmailService
 {
     Task SendEmailAsync(string toEmail, string subject, string body);
 }


}