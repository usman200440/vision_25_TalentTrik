using System.Net.Mail;
using System.Net;

namespace Vision_2025__GigHire_.Models.Mails
{
    public class Applied_Job_mail
    {
        public Applied_Job_mail(string employerEmail, string applicantName, string jobTitle, string jobLink, string applicantEmail)
        {
            string body = $@"
<div style='font-family:Segoe UI, sans-serif; background-color:#f9f9f9; padding:40px;'>
    <div style='max-width:600px; margin:auto; background:#ffffff; border-radius:10px; padding:30px; box-shadow:0 0 10px rgba(0,0,0,0.1);'>

        <div style='text-align:center; margin-bottom:20px;'>
            <img src='https://i.ibb.co/HfgNzvSS/logo3.png' alt='TalentTrik Logo' style='width:160px;' />
        </div>

        <h2 style='color:#007bff; text-align:center;'>New Job Application Received</h2>

        <p style='font-size:16px; color:#333; text-align:center;'>
            <strong>{applicantName}</strong> has applied to your job post: 
            <strong>{jobTitle}</strong>.
        </p>

        <div style='text-align:center; margin:20px 0;'>
            <a href='{jobLink}' style='background:#007bff; color:#fff; padding:10px 20px; border-radius:6px; text-decoration:none; font-weight:bold;'>
                View Job Details
            </a>
        </div>

        <p style='font-size:14px; color:#555; text-align:center;'>
            You can reach out to the applicant at: <a href='mailto:{applicantEmail}' style='color:#007bff;'>{applicantEmail}</a>
        </p>

        <hr style='border:none; border-top:1px solid #eee; margin:30px 0;' />

        <p style='font-size:12px; color:#999; text-align:center;'>This is an automated email from TalentTrik.</p>
    </div>
</div>";

            
            SmtpClient smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential("usmaniqra2004@gmail.com", "hlwmzlnyxtjnwjta") // ❗ Secure this
            };

            MailMessage mail = new MailMessage
            {
                From = new MailAddress("usmaniqra2004@gmail.com", "TalentTrik"),
                Subject = "New Job Application - TalentTrik",
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(employerEmail);

            smtp.Send(mail);
        }
    }
}
