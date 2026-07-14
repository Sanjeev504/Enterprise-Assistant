namespace EnterpriseAssistant.Api.Tools;
public class EmailTool
{
    public async Task<string> SendEmailAsync(
        string recipient,
        string subject,
        string attachment)
    {
        var message = new MimeMessage();

        message.To.Add(
            MailboxAddress.Parse(recipient));

        message.Subject = subject;

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            "smtp.office365.com",
            587,
            false);

        await smtp.SendAsync(message);

        return "Email Sent";
    }
}
