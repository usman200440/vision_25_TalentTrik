using System.Net.Mail;
using System.Net;

namespace Vision_2025__GigHire_.Models.Mails
{
    public class ThankYou_Applicant_Mail
    {
        public ThankYou_Applicant_Mail(string applicantEmail, string applicantName, string jobTitle, string employerName)
        {
            string body = $@"
<div style='font-family:Segoe UI, sans-serif; background-color:#f1f5ff; padding:40px;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:12px; padding:30px; box-shadow:0 0 12px rgba(0,0,0,0.08);'>

        <!-- Logo -->
        <div style='text-align:center; margin-bottom:25px;'>
            <img src='https://i.ibb.co/HfgNzvSS/logo3.png' alt='TalentTrik Logo' style='width:160px;' />
        </div>

        <!-- Heading -->
        <h2 style='text-align:center; color:#007bff;'>Thank You for Applying!</h2>

        <!-- Message -->
        <p style='text-align:center; font-size:16px; color:#333; margin:20px 0;'>
            Dear <strong>{applicantName}</strong>,<br/><br/>
            Thank you for applying to the <strong>{jobTitle}</strong> position at <strong>{employerName}</strong>.
        </p>

        <p style='text-align:center; font-size:15px; color:#555;'>
            The employer has received your application. If shortlisted, they will contact you directly via email.
        </p>

        <div style='text-align:center; margin:30px 0;'>
            <a href='https://localhost:7273/Client/Job' style='background:#007bff; color:#fff; padding:10px 25px; border-radius:6px; text-decoration:none; font-weight:600;'>Explore More Jobs</a>
        </div>

        <!-- Footer -->
        <p style='text-align:center; font-size:13px; color:#999;'>We wish you the best of luck!<br/>– TalentTrik Team</p>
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
                Subject = "Thank You for Applying - TalentTrik",
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(applicantEmail);

            smtp.Send(mail);
        }
    }
}
