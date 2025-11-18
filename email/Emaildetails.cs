using Microsoft.OpenApi.Any;
using System.Net;
using System.Net.Mail;

namespace MyFlutterAPI.email
{
    public class Emaildetails
    {


        public async Task<bool> SendOtpToEmail(string email ,string otp)
        {
            try
            {
                // 1. Email settings
                string fromEmail = "ankitgohil83@gmail.com";  // your email
                string password = "password";     // Gmail App Password

                // 2. Email Body
                string subject = "Your OTP Code";
                string body = $"Your OTP is: {otp}\nIt is valid for 5 days.";

                // 3. SMTP Client
                using (var client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(fromEmail, password);

                    var message = new MailMessage();
                    message.From = new MailAddress(fromEmail);
                    message.To.Add(email);
                    message.Subject = subject;
                    message.Body = body;

                    await client.SendMailAsync(message);
                }

                // 5. OTP return/store (You can save into DB)
                Console.WriteLine("OTP Sent: " + otp);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }


        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var mail = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}
