using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SIPSale.Application.Common.Models;
using SIPSale.Insfrastructure.Repositories;

namespace SIPSale.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IEmailService _emailService;
    private const string AdminEmail = "tntbeachhouse@gmail.com"; // Replace with your admin email

    public ContactController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<IActionResult> PostContactMessage([FromBody] ContactMessageDTO contactMessage)
    {
        var subject = $"Contact Form: {contactMessage.Subject}";
        var body = $@"
            Name: {contactMessage.FirstName} {contactMessage.LastName}
            Email: {contactMessage.Email}
            Phone: {contactMessage.Phone}
            Message: {contactMessage.Message}";

        await _emailService.SendEmailAsync(AdminEmail, subject, body);

        return Ok(new { status = "Message sent to admin" });
    }
}
