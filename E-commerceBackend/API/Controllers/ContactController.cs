
using API.Entities.Contact;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace ContactUs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly GmailSmtp _emailSettings;

        public ContactController(IConfiguration configuration)
        {
            _emailSettings = configuration.GetSection("GmailSmtp").Get<GmailSmtp>();
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendContactEmail([FromBody] Contact contact)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = new MailMessage();
                message.From = new MailAddress(_emailSettings.UserName, contact.Name ?? "User");
                message.To.Add(new MailAddress(_emailSettings.UserName)); // ترسل لنفس الإيميل في JSON

                message.Subject = $"New Contact Message from {contact.Name}";
                message.Body = $"Name: {contact.Name}\nEmail: {contact.Email}\n\nMessage:\n{contact.Message}";
                message.IsBodyHtml = false;

                using var smtp = new SmtpClient(_emailSettings.Host, _emailSettings.Port);
                smtp.Credentials = new NetworkCredential(_emailSettings.UserName, _emailSettings.Password);
                smtp.EnableSsl = true;

                await smtp.SendMailAsync(message);

                return Ok(new { message = "Email sent successfully" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Failed to send email", details = ex.Message });
            }
        }
    }
}
