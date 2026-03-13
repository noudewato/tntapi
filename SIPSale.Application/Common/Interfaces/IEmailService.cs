namespace SIPSale.Insfrastructure.Repositories;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body, bool isHtml = false);
    
    Task SendEmailWithAttachmentAsync(string to, string subject, string body, byte[] attachment, string fileName);
}