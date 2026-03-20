using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using Humanizer;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using MimeKit.Utils;
using MsunduziCitizenPortal.Interfaces;
using MsunduziCitizenPortal.Models;
using Newtonsoft.Json.Linq;
using Stripe;
using Stripe.Climate;
using System;
using System.IO;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace MsunduziCitizenPortal.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmailSettings _emailSettings;

        private readonly IConfiguration _configuration;

        public EmailService(
            ILogger<EmailService> logger,
           
            IOptions<EmailSettings> emailSettings , IConfiguration configuration)
        {
            _logger = logger;
          //  _httpContextAccessor = httpContextAccessor;
            _emailSettings = emailSettings.Value;
            _configuration = configuration;
        }
        private string SmtpServer => _configuration["EmailSettings:SmtpServer"];
        private int SmtpPort => int.Parse(_configuration["EmailSettings:SmtpPort"]);
        private string SenderEmail => _configuration["EmailSettings:SenderEmail"];
        private string SenderPassword => _configuration["EmailSettings:SenderPassword"];



        public async Task SendEmailAsync(MimeMessage message)
        {
            try
            {
                _logger.LogInformation("🔌 Connecting to SMTP server...");
                _logger.LogInformation("   Server: {SmtpServer}", SmtpServer);
                _logger.LogInformation("   Port: {SmtpPort}", SmtpPort);
                _logger.LogInformation("   Sender: {SenderEmail}", SenderEmail);

                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();

                // Connect and authenticate with the Gmail SMTP server
                await smtpClient.ConnectAsync(SmtpServer, SmtpPort, SecureSocketOptions.StartTls);
                _logger.LogInformation("✅ SMTP connection established");

                await smtpClient.AuthenticateAsync(SenderEmail, SenderPassword);
                _logger.LogInformation("✅ SMTP authentication successful");

                // Send the email
                await smtpClient.SendAsync(message);
                await smtpClient.DisconnectAsync(true);

                _logger.LogInformation("✅ Email sent successfully to {Recipients}", string.Join(", ", message.To));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error sending email: {ErrorMessage}", ex.Message);
                // Note: Not re-throwing the exception - email failure won't break the user creation
            }
        }

        public async Task RefundRequestAdmin(string name, string recipientEmail, string reviewLink, string safeLink)
        {
           _logger.LogInformation($"📧 SendSignUpConfirmationEmail called:");
           _logger.LogInformation($"   Name: {name}");
            _logger.LogInformation($"   Email: {recipientEmail}");

            try{
            // Use a review-specific template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "SignUpConfirmation.html");

            string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

            // Extract first name from full name


            // Replace placeholders in the template
            emailTemplate = emailTemplate
                .Replace("{{UserName}}", name.Split(' ')[0])
                .Replace("{{safeLink}}", safeLink);

            // Construct email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Msunduzi Citizen Portal", SenderEmail));
            message.To.Add(new MailboxAddress(name, recipientEmail));
            message.Subject = " Refund Request";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailTemplate
            };

            message.Body = bodyBuilder.ToMessageBody();

            await SendEmailAsync(message);

                _logger.LogInformation("✅ SendSignUpConfirmationEmail completed successfully");
        }
             catch (Exception ex)
    {
                _logger.LogInformation($"❌ SendSignUpConfirmationEmail failed: {ex.Message}");
                throw; // Re-throw to see the error in controller
            }
        }
        public async Task RefundRequestCustomer( string name, string recipientEmail)
        {
            // Use a review-specific template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "RefundRequestCustomer.html");

            string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

            // Extract first name from full name

            // Replace placeholders in the template
            emailTemplate = emailTemplate
                .Replace("{{UserName}}", name);
       

            // Construct email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
            message.To.Add(new MailboxAddress(name, recipientEmail));
            message.Subject = " Refund Request";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailTemplate
            };

            message.Body = bodyBuilder.ToMessageBody();

            await SendEmailAsync(message);
        }


        //Send Email to user for review
        public async Task SendEmailAsync(string token, string confirmationLink, string safeLink, bool tokenbool, string name, string recipientEmail)
        {
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "SignUpConfirmation.html");
            string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

            // Replace placeholders in the template
            emailTemplate = emailTemplate
                .Replace("{{UserName}}", name.Split(' ')[0])
                .Replace("{{UserSurname}}", name.Split(' ').Length > 1 ? name.Split(' ')[1] : "")
                .Replace("{{safeLink}}", safeLink);

            // Construct email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
            message.To.Add(new MailboxAddress(name, recipientEmail));
            message.Subject = "Sign up confirmation";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailTemplate
            };

            message.Body = bodyBuilder.ToMessageBody();

            await SendEmailAsync(message);
        }


        public async Task SendSignUpConfirmationEmail(string name, string recipientEmail)
        {
            try
            {
                _logger.LogInformation("📧 SendSignUpConfirmationEmail STARTED");
                _logger.LogInformation("   Name: {Name}", name);
                _logger.LogInformation("   Email: {Email}", recipientEmail);

                // Check for null parameters
                if (string.IsNullOrEmpty(name))
                {
                    _logger.LogError("❌ Name parameter is null or empty");
                    throw new ArgumentException("Name cannot be null or empty");
                }

                if (string.IsNullOrEmpty(recipientEmail))
                {
                    _logger.LogError("❌ Email parameter is null or empty");
                    throw new ArgumentException("Email cannot be null or empty");
                }

                _logger.LogInformation("🔍 Reading email template...");

                // Use a review-specific template
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "ResetPasswordConfirmation.html");
                _logger.LogInformation("   Template path: {TemplatePath}", templatePath);

                // Check if template file exists
                if (!System.IO.File.Exists(templatePath))
                {
                    _logger.LogError("❌ Template file not found: {TemplatePath}", templatePath);
                    throw new FileNotFoundException($"Email template not found: {templatePath}");
                }

                string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);
                _logger.LogInformation("✅ Template read successfully");

                // Extract first name from full name
                string firstName = name.Split(' ')[0];
                _logger.LogInformation("   First name extracted: {FirstName}", firstName);

                // Replace placeholders in the template
                emailTemplate = emailTemplate
                    .Replace("{{UserName}}", firstName);

                _logger.LogInformation("✅ Template placeholders replaced");

                // Check configuration values
                _logger.LogInformation("🔧 Checking email configuration...");
                _logger.LogInformation("   SmtpServer: {SmtpServer}", SmtpServer);
                _logger.LogInformation("   SmtpPort: {SmtpPort}", SmtpPort);
                _logger.LogInformation("   SenderEmail: {SenderEmail}", SenderEmail);
                _logger.LogInformation("   SenderPassword: {SenderPasswordStatus}",
                    string.IsNullOrEmpty(SenderPassword) ? "NULL/EMPTY" : "SET");

                // Construct email message
                _logger.LogInformation("📨 Creating MimeMessage...");
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Msunduzi Citizen Portal", SenderEmail));
                message.To.Add(new MailboxAddress(name, recipientEmail));
                message.Subject = "Sign Up Confirmation";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = emailTemplate
                };

                message.Body = bodyBuilder.ToMessageBody();
                _logger.LogInformation("✅ MimeMessage created");

                _logger.LogInformation("🚀 Sending email...");
                await SendEmailAsync(message);
                _logger.LogInformation("✅ Email sent successfully!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 ERROR in SendSignUpConfirmationEmail: {ErrorMessage}", ex.Message);
                throw; // Re-throw to see in controller
            }
        }
        public async Task SendReviewEmail(string reviewLink, string safeLink, string name, string recipientEmail)  
        {
            // Use a review-specific template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "ReviewEmail.html");

            string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

            // Extract first name from full name
            string firstName = name.Split(' ')[0];

            // Replace placeholders in the template
            emailTemplate = emailTemplate
                .Replace("{{UserName}}", firstName)
                .Replace("{{ReviewLink}}", reviewLink)
                .Replace("{{SafeLink}}", safeLink);

            // Construct email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
            message.To.Add(new MailboxAddress(name, recipientEmail));
            message.Subject = "We'd Love Your Feedback!";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailTemplate
            };

            message.Body = bodyBuilder.ToMessageBody();
            _logger.LogInformation("Email for Created Review Sent !");

            await SendEmailAsync(message);
        }


        /*  public async Task AdminReviewEmail(string reviewLink, string safeLink, string reviewText,string SubmittedDate,int rating ,string productName,string userName, string recipientEmail)
          {
              // Use a review-specific template
              string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "AdminReviewNotification.html");

              string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

              // Extract first name from full name
           //  .. string firstName = name.Split(' ')[0];




              // Replace placeholders in the template
              emailTemplate = emailTemplate
                  .Replace("{{UserName}}", userName)
                  .Replace("{{ ProductName}}", productName)
                  .Replace("{{Rating}}", rating.ToString()) 
                  .Replace("{{ReviewText}}", reviewText)
                  .Replace("{{SubmittedDate}}", SubmittedDate)
                  .Replace("{{ReviewLink}}", reviewLink);


          // Construct email message
          var message = new MimeMessage();
              message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
              message.To.Add(new MailboxAddress(userName, recipientEmail));
              message.Subject = "We'd Love Your Feedback!";

              var bodyBuilder = new BodyBuilder
              {
                  HtmlBody = emailTemplate
              };

              message.Body = bodyBuilder.ToMessageBody();
              _logger.LogInformation("Email for Created Review Sent !");

              await SendEmailAsync(message);
          }*/



        public async Task AdminReviewEmail(string reviewLink, string safeLink, string reviewText, string SubmittedDate, int rating, string productName, string userName, string recipientEmail)
        {
            try
            {
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "AdminReviewNotification.html");

                if (!System.IO.File.Exists(templatePath))
                {
                    _logger.LogError($"Email template not found: {templatePath}");
                    return;
                }

                string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

                // Replace placeholders - "Admin" will be used for {{UserName}}
                emailTemplate = emailTemplate
                    .Replace("{{UserName}}", userName)  // This will be "Admin"
                    .Replace("{{ProductName}}", productName ?? "Unknown Product")
                    .Replace("{{Rating}}", rating.ToString())
                    .Replace("{{ReviewText}}", reviewText ?? "No comment provided")
                    .Replace("{{SubmittedDate}}", SubmittedDate ?? DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"))
                    .Replace("{{ReviewLink}}", reviewLink);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
                message.To.Add(new MailboxAddress(userName, recipientEmail));  // Will show "Admin" in email client
                message.Subject = "New Review Submitted - Requires Approval";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = emailTemplate
                };

                message.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(message);
                _logger.LogInformation($"Admin review notification sent to: {recipientEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send admin review email to: {recipientEmail}");
                throw;
            }
        }























        public async Task ReviewEmail(string reviewLink, string safeLink, string name, string recipientEmail)
        {
            // Use a review-specific template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "ReviewSent.html");

            string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);


            // Generate reset link WITH THE EMAIL PARAMETER
         //   string resetLink = $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}/reset-password?token={HttpUtility.UrlEncode(resetToken)}&email={HttpUtility.UrlEncode(email)}";


            // Replace placeholders in the template
            emailTemplate = emailTemplate
                .Replace("{{UserName}}", name)
                .Replace("{{SafeLink}}", safeLink);

            // Construct email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sippies Herbal Tea Blends", SenderEmail));
            message.To.Add(new MailboxAddress(name, recipientEmail));
            message.Subject = "Thank you for your review !";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailTemplate
            };

            message.Body = bodyBuilder.ToMessageBody();

            await SendEmailAsync(message);
        }



       /* public async Task SendOrderConfirmationEmailAsync(string recipientEmail, List<CartItem> cartItems)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(recipientEmail))
                {
                    _logger.LogError("Recipient email is missing.");
                    return;
                }

                // Read email template
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "OrderConfirmation.html");
                string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);

                var storeName = _httpContextAccessor.HttpContext?.Session.GetString("StoreName") ?? "Store Name Not Available";
                var storeAddress = _httpContextAccessor.HttpContext?.Session.GetString("StoreAddress") ?? "Store Address Not Available";

                // Replace placeholders
                emailTemplate = emailTemplate.Replace("{{StoreName}}", storeName)
                                             .Replace("{{StoreAddress}}", storeAddress);

                StringBuilder orderItemsHtml = new StringBuilder();
                var attachments = new List<MimePart>(); // To store inline images

                foreach (var item in cartItems)
                {
                    string productImageHtml = "<span>No Image Available</span>";

                    if (item.Product?.ProductUrl is byte[] imageBytes && imageBytes.Length > 0)
                    {
                        string mimeType = "image/png";
                        if (imageBytes.Length > 4 && imageBytes[0] == 0x89 && imageBytes[1] == 0x50 &&
                            imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
                        {
                            mimeType = "image/png";
                        }

                        var attachment = new MimePart(mimeType.Split('/')[0], mimeType.Split('/')[1])
                        {
                            Content = new MimeContent(new MemoryStream(imageBytes)),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Inline), // Fixed from Attachment to Inline
                            ContentTransferEncoding = ContentEncoding.Base64,
                            ContentId = $"product_image_{cartItems.IndexOf(item)}"
                        };

                        attachments.Add(attachment);

                        productImageHtml = $"<img src='cid:product_image_{cartItems.IndexOf(item)}' alt='{HttpUtility.HtmlEncode(item.Product?.ProductName ?? "Product Unavailable")}' style='width:40px; height:auto;' />";
                    }

                    orderItemsHtml.AppendFormat(@"
                <tr>
                    <td>{0}</td>
                    <td>{1}</td>
                    <td>{2}</td>
                    <td>{3:C}</td>
                </tr>",
                    productImageHtml,
                    HttpUtility.HtmlEncode(item.Product?.ProductName ?? "Product Unavailable"),
                    item.Quantity,
                    item.SubTotal);
                }

                emailTemplate = emailTemplate.Replace("{{OrderItems}}", orderItemsHtml.ToString());

                // Construct email message
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Your Store Name", SenderEmail)); // Uses stored sender email
                message.To.Add(new MailboxAddress("Recipient", recipientEmail));
                message.Subject = "Your Order Confirmation";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = emailTemplate
                };

                foreach (var attachment in attachments)
                {
                    bodyBuilder.Attachments.Add(attachment);
                }

                message.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error sending order confirmation email: {ex.Message}\n{ex.StackTrace}");
            }
        }*/






        public async Task SendForgotPasswordEmailAsync(string email, string subject, string resetToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogError("Recipient email is missing.");
                    return;
                }

                // Read email template
                string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Templates", "ForgotPassword.html");
                string emailTemplate = await System.IO.File.ReadAllTextAsync(templatePath, Encoding.UTF8);
                // Generate reset link WITH THE EMAIL PARAMETER
                string resetLink = "";//{_httpContextAccessor.HttpContext?.Request.Host}/reset-password?token={HttpUtility.UrlEncode(resetToken)}&email={HttpUtility.UrlEncode(email)}";


                // Replace placeholders
                emailTemplate = emailTemplate.Replace("{{ResetLink}}", resetLink);

                // Construct email message
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Herbal Tea Blends", SenderEmail));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = emailTemplate
                };

                message.Body = bodyBuilder.ToMessageBody();

                await SendEmailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error sending forgot password email: {ex.Message}\n{ex.StackTrace}");
            }
        }

    }
}
