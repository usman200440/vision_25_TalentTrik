using System.Net.Mail;
using System.Net;

namespace Vision_2025__GigHire_.Models.Mails
{
    public class PaymentMail
    {
        public PaymentMail(string applicantEmail, string msg, int gigId, string gigOwnerUsername)
        {
            // Dynamic message
            string body = $@"
<div style='font-family:Segoe UI, sans-serif; background-color:#f1f5ff; padding:40px;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:12px; padding:30px; box-shadow:0 0 12px rgba(0,0,0,0.08);'>

        <!-- Logo -->
        <div style='text-align:center; margin-bottom:25px;'>
            <img src='https://i.ibb.co/HfgNzvSS/logo3.png' alt='TalentTrik Logo' style='width:160px;' />
        </div>

        <!-- Heading -->
        <h2 style='text-align:center; color:#007bff;'>Payment Update</h2>

        <!-- Dynamic Message -->
        <p style='text-align:center; font-size:16px; color:#333; margin:20px 0;'>
            Hello <strong>{gigOwnerUsername}</strong>,<br/><br/>
            {msg}<br/><br/>
            <strong>Gig ID:</strong> {gigId}
        </p>

        <!-- Footer -->
        <p style='text-align:center; font-size:13px; color:#999;'>
            Thank you for using TalentTrik!<br/>– TalentTrik Team
        </p>
    </div>
</div>";

            try
            {
                // Email Sending
                using (SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential("usmaniqra2004@gmail.com", "hlwmzlnyxtjnwjta") // ⚠️ Store in secrets
                })
                {
                    using (MailMessage mail = new MailMessage
                    {
                        From = new MailAddress("usmaniqra2004@gmail.com", "TalentTrik"),
                        Subject = "TalentTrik Payment Notification",
                        Body = body,
                        IsBodyHtml = true
                    })
                    {
                        mail.To.Add(applicantEmail);
                        smtp.Send(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Email sending failed: {ex.Message}");
            }
        }
    }
}
