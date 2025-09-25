using System.Net.Mail;
using System.Net;

namespace Vision_2025__GigHire_.Models.Mails
{
    public class Freelance_Sendmsg
    {
        public Freelance_Sendmsg(string applicantEmail)
        {
            string body = @"
<div style='font-family:Segoe UI, sans-serif; background-color:#f1f5ff; padding:40px;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:12px; padding:30px; box-shadow:0 0 12px rgba(0,0,0,0.08);'>

        <!-- Logo -->
        <div style='text-align:center; margin-bottom:25px;'>
            <img src='https://i.ibb.co/HfgNzvSS/logo3.png' alt='TalentTrik Logo' style='width:160px;' />
        </div>

        <!-- Heading -->
        <h2 style='text-align:center; color:#007bff;'>File Received!</h2>

        <!-- Message -->
        <p style='text-align:center; font-size:16px; color:#333; margin:20px 0;'>
            We have successfully received your MP4 file submission. 
            You can review your submission and track the status on your TalentTrik client portal.
        </p>


        <!-- Footer -->
        <p style='text-align:center; font-size:13px; color:#999;'>Thank you for using TalentTrik!<br/>– TalentTrik Team</p>
    </div>
</div>";


            // Email Sending
            SmtpClient smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential("usmaniqra2004@gmail.com", "hlwmzlnyxtjnwjta") // ⚠️ Use secret config
            };

            MailMessage mail = new MailMessage
            {
                From = new MailAddress("usmaniqra2004@gmail.com", "TalentTrik"),
                Subject = "TalentTrik",
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(applicantEmail);

            smtp.Send(mail);
        }
    }
}
