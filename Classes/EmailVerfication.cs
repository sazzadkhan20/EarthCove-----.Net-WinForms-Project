using System;
using System.Net;
using System.Net.Mail;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    class EmailVerification
    {
        private static string GenerateVerificationCode()
        {
            Random random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        public static string SendVerificationEmail(string toEmail)
        {
            string verificationCode = GenerateVerificationCode();

            try
            {
                // Configure SMTP client
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("mail.earthcove@gmail.com", "satd bmwm pwzt mwra"), // Use App Password here
                    EnableSsl = true,
                };

                // Create email message
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress("mail.earthcove@gmail.com"),
                    Subject = "Email Verification Code",
                    Body = $"Your verification code is: {verificationCode}",
                    IsBodyHtml = false,
                };
                mail.To.Add(toEmail);

                // Send email
                smtpClient.Send(mail);

                Console.WriteLine("Verification email sent successfully.");
                return verificationCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
                return null;
            }
        }
    }
}