using System.Net.Mail;
using System.Net;

namespace FinEaseIndia.Models
{
    public class DataService
    {
        public bool SendContactFormEmail(IConfiguration configuration, string subject, ContactUs contact)
        {
            try
            {
                // Read admin emails from configuration
                var adminEmails = new List<string>
                {
                    configuration["AppSettings:AdminEmail1"],
                    configuration["AppSettings:AdminEmail2"]
                };

                var body = GetContactFormEmailBody(contact.FirstName,contact.LastName,contact.EmailAddress,contact.PhoneNumber,contact.Message);

                SendEmail(configuration, subject, body);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email send failed: {ex.Message}");
                return false;
            }
        }

      

        public bool SendEmail(IConfiguration configuration, string subject, string body)
        {
            try
            {
                var sourceEmail = configuration["AppSettings:SmtpEmailId"];
                var password = configuration["AppSettings:SmtpEmailPassword"];

                var adminEmails = new List<string>
                {
                    configuration["AppSettings:AdminEmail1"],
                    configuration["AppSettings:AdminEmail2"]
                };

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(sourceEmail, "FinEase Contact Form"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                foreach (var email in adminEmails)
                {
                    if (!string.IsNullOrWhiteSpace(email))
                        mail.To.Add(new MailAddress(email));
                }

                SmtpClient smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(sourceEmail, password),
                    EnableSsl = true
                };

                smtp.Send(mail);
                Console.WriteLine(" Email sent successfully to all admins.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error while sending email: " + ex.Message);
                return false;
            }
        }


        //public bool SendEmail(IConfiguration configuration, string targetEmailId, string subject, string body)
        //{
        //    try
        //    {
        //        var sourceEmail = configuration["AppSettings:SmtpEmailId"];
        //        var password = configuration["AppSettings:SmtpEmailPassword"];

        //        MailMessage mail = new MailMessage
        //        {
        //            From = new MailAddress(sourceEmail, "FinEase Contact Form"),
        //            Subject = subject,
        //            Body = body,
        //            IsBodyHtml = true
        //        };

        //        mail.To.Add(new MailAddress(targetEmailId));

        //        SmtpClient smtp = new SmtpClient("smtp.gmail.com")
        //        {
        //            Port = 587,
        //            Credentials = new NetworkCredential(sourceEmail, password),
        //            EnableSsl = true
        //        };

        //        smtp.Send(mail);
        //        Console.WriteLine("✅ Email sent successfully to client.");
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("❌ Error while sending email: " + ex.Message);
        //        return false;
        //    }
        //}

        private static string GetContactFormEmailBody(string firstName, string lastName, string email, string phone, string message)
        {
            return $@"
            <html>
              <head>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        background-color: #f9f9f9;
                        padding: 20px;
                    }}
                    .container {{
                        max-width: 600px;
                        background-color: #ffffff;
                        border-radius: 8px;
                        padding: 20px;
                        margin: auto;
                        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
                    }}
                    .header {{
                        text-align: center;
                        font-size: 22px;
                        font-weight: bold;
                        color: #2C3E50;
                    }}
                    .content {{
                        font-size: 16px;
                        color: #555555;
                        text-align: left;
                        margin-top: 10px;
                        line-height: 1.6;
                    }}
                    .details {{
                        font-size: 16px;
                        color: #333333;
                        margin-top: 20px;
                        padding: 15px;
                        background: #f2f2f2;
                        border-radius: 8px;
                    }}
                    .footer {{
                        font-size: 14px;
                        color: #888888;
                        text-align: center;
                        margin-top: 25px;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'> New Contact Form Submission</div>

                    <div class='content'>
                        <p>Dear Team,</p>
                        <p>A user has submitted the contact form on <strong>Finturea</strong>. Below are the details:</p>
                    </div>

                    <div class='details'>
                        <p><strong> User Information:</strong></p>
                        <p><strong>Name:</strong> {firstName} {lastName}</p>
                        <p><strong>Email:</strong> {email}</p>
                        <p><strong>Phone:</strong> {phone}</p>
                        <p><strong> Message:</strong></p>
                        <p>{message}</p>
                    </div>

                    <div class='content'>
                        <p>Please follow up with the user as needed.</p>
                    </div>
                    <div class='footer'>
                        <p>Best Regards,</p>
                        <p><strong>Finturea Team</strong></p>
                    </div>
                </div>
            </body>
            </html>";
        }

    }
}
