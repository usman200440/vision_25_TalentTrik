using System.Net.Mail;
using System.Net;

namespace Vision_2025__GigHire_.Models.Mails
{
    public class VerifyCode
    {
        public VerifyCode(string email, string code , string type , string page)
        {
            string body = $@"
<div style='font-family: Arial, sans-serif; padding: 20px; text-align: center; background-color: #f9f9f9;'>
    
    <!-- Centered Logo -->
    <div style='text-align: center;'>
        <img src='https://i.ibb.co/HfgNzvSS/logo3.png' alt='TalentTrik Logo' style='max-width: 200px; height: auto; margin-bottom: 20px;' />
    </div>

    <h2 style='color: #333;'>Welcome to <span style='color: #007bff'>Talent</span>Trik!</h2>

    <p style='font-size: 16px; color: #555; max-width: 600px; margin: 0 auto 20px;'>
        To complete your {type}, please enter the verification code below on the TalentTrik {page} page.
    </p>

    <!-- Code Boxes -->
    <table align='center' cellpadding='5' cellspacing='0' style='margin: 30px auto;'>
        <tr>
            {string.Join("", code.ToCharArray().Select(c => $@"
                <td style='
                    width: 50px;
                    height: 60px;
                    background-color: #007bff;
                    border-radius: 8px;
                    font-size: 28px;
                    font-weight: bold;
                    color: white;
                    text-align: center;
                    vertical-align: middle;
                    border: 1px solid white;
                '>{c}</td>"))}
        </tr>
    </table>

    <p style='color: #888; font-size: 14px;'>This code is only valid for a limited time.</p>
</div>";



            SmtpClient mail = new SmtpClient();
            mail.Host = "smtp.gmail.com";
            mail.Port = 587;
            mail.EnableSsl = true;
            mail.Credentials = new NetworkCredential("usmaniqra2004@gmail.com", "hlwmzlnyxtjnwjta");
            MailMessage message = new MailMessage();
            message.From = new MailAddress("usmaniqra2004@gmail.com");
            message.To.Add(email);
            message.Subject = "TalentTrik Code Verification";
            message.Body = body;
            message.IsBodyHtml = true;
            mail.Send(message);
        }
    }
}
