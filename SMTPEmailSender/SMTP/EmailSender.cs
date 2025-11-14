using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace ConsoleApp10.SMTP
{
    internal class EmailSender
    {
        public void sendMail(string to, string subject, string content)
        {
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);

            smtpClient.EnableSsl = true;
            smtpClient.UseDefaultCredentials = false;

            smtpClient.Credentials = new NetworkCredential("yourgmail@gmail.com", "XXXX XXXX XXXX XXXX"); // update your SMTP 
            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress("yourgmail@gmail.com"); // update you gmail
            mailMessage.To.Add(to);
            mailMessage.Subject = subject;
            mailMessage.Body = content;
            mailMessage.IsBodyHtml = true; 

            smtpClient.Send(mailMessage);
        }
    }
}
