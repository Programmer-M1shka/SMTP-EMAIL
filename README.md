📧 SMTP Email Sender 

This project is a C# .NET Console Application that allows you to manage employees and send automated HTML emails using SMTP (Gmail).

🚀 Features
👥 Employee Management

Add new employees

Update employee information

Delete employees

Search employees

View employee list

Export employee data to CSV

✉ Email Sending

Send emails to:

A single selected employee

All employees

Email types:

Meeting Invitation

Happy Birthday

Salary Alert

Each email uses a custom HTML template
📡 SMTP Configuration

Email sending is handled in EmailSender.cs:

SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
smtpClient.EnableSsl = true;
smtpClient.Credentials =
    new NetworkCredential("yourgmail@gmail.com", "XXXX XXXX XXXX XXXX");

    
