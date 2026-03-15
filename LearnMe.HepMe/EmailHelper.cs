using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LearnMe.HepMe
{
    public class EmailHelper
    {
        public static void SendEmail(string p_emailBody, string p_subject = "LearnMe Update", string screenShotFilePath = null)
        {
            try
            {
                var fromAddress = new MailAddress("makatozii@gmail.com", "LearnMe App");
                var toAddress = new MailAddress("makatozii@gmail.com", "Nik Tilak");
                SmtpClient smtpClient = new SmtpClient()
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential()
                    {
                        UserName = "makatozii@gmail.com",
                        Password = "alzg pkhr egoz bgvy"
                    }

                };


                using (var message = new MailMessage(fromAddress, toAddress))
                {
                    message.Subject = p_subject.Length > 40 ? p_subject.Substring(0, 40) : p_subject;
                    message.Body = p_emailBody;
                    message.IsBodyHtml = true;
                    if (screenShotFilePath != null)
                    {
                        message.Attachments.Add(new Attachment(screenShotFilePath));
                    }
                    smtpClient.Send(message);
                    
                }
            }
            catch (Exception ex)
            {
            }

        }

        private static void SmtpClient_SendCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {

        }    
    }
}
