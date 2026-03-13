using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using SIPSale.Insfrastructure.Repositories; // <- you might not need this here

public class EmailService : IEmailService
{
    private readonly SmtpClient _smtpClient;
    private readonly string _fromAddress;

    public EmailService()
    {
        _smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential("tntbeachhouse@gmail.com", "bexbnhypoqldlljy"),
            EnableSsl = true
        };

        _fromAddress = "tntbeachhouse@gmail.com";
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
    {
        using var mailMessage = new MailMessage(_fromAddress, to, subject, body);
        mailMessage.IsBodyHtml = isHtml; // if you want HTML support
        await _smtpClient.SendMailAsync(mailMessage);
    }

    public async Task SendEmailWithAttachmentAsync(string to, string subject, string body, byte[] attachment, string fileName)
    {
        using var mailMessage = new MailMessage(_fromAddress, to, subject, body);
        mailMessage.IsBodyHtml = true;

        using var stream = new MemoryStream(attachment);
        mailMessage.Attachments.Add(new Attachment(stream, fileName, "application/pdf"));

        await _smtpClient.SendMailAsync(mailMessage);
    }
}