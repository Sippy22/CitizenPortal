using MsunduziCitizenPortal.Models;
using MsunduziCitizenPortal.ViewModel;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using MsunduziCitizenPortal.Models;

namespace MsunduziCitizenPortal.Interfaces
{
    public interface IEmailService
    {

        //  Task SendEmailAsync(string recipientEmail, string subject, string message);
        //Task SendOrderConfirmationEmailAsync(email, model);
        // Task SendOrderConfirmationEmailAsync(string recipientEmail);
        //  Task SendOrderConfirmationEmailAsync(string recipientEmail);
        // Send the review invitation email
    

    /*    Task SendSignUpConfirmationEmail(
                  string reviewLink,
                  string safeLink,
                  string Name,
                  string Email
       
               );*/


        Task SendSignUpConfirmationEmail(
              
                 string Name,
                 string Email

              );

        //  Task SendOrderConfirmationEmailAsync(string recipientEmail, List<CartItem> cartItems);
        Task SendEmailAsync(MimeMessage message);
        // Update your interface to match the implementation
        Task RefundRequestCustomer(string name, string recipientEmail);
        Task RefundRequestAdmin(string name, string recipientEmail, string reviewLink, string safeLink);
        Task AdminReviewEmail(string reviewLink, string safeLink, string reviewText, string SubmittedDate, int rating, string productName, string userName, string recipientEmail);
        Task ReviewEmail(string reviewLink, string safeLink, string name, string recipientEmail);
        Task SendReviewEmail(string reviewLink, string safeLink, string name, string recipientEmail);
        Task SendForgotPasswordEmailAsync(string email, string subject, string resetToken);
        //    Task SendEmailAsync(string email,string subject,string messageBody, bool tokenbool);
        Task SendEmailAsync(
           string token,
           string confirmationLink,
           string safeLink,
           bool isConfirmationEmail,
           string name,
           string recipientEmail
       );
      //  Task  SendEmailSignUpConfirmationAsync(MimeMessage message);

       // Task SendConfirmationEmail(string Email,ApplicationUser user);
    }
}
