using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace WebScholarship.Models
{
    public class EmailTemplate
    {


        public bool mailsend(string tomail, string message, string subject, bool mb)
        {
            try
            {
                MailMessage mc = new MailMessage(System.Configuration.ConfigurationManager.AppSettings["Email"].ToString(), tomail);
                mc.Subject = subject;
                mc.Body = message;
                if (mb == true)
                {
                    mc.IsBodyHtml = true;
                }
                SmtpClient smtp = new SmtpClient(System.Configuration.ConfigurationManager.AppSettings["smtpserver"].ToString(), 587);
                smtp.Timeout = 1000000;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                NetworkCredential nc = new NetworkCredential(System.Configuration.ConfigurationManager.AppSettings["Email"].ToString(), System.Configuration.ConfigurationManager.AppSettings["Password"].ToString());
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = nc;
                smtp.Send(mc);
                //return true;
            }
            catch (Exception ex)
            {
                //Session["mailerror"] = ex.Message;
                //errorlog err = new errorlog();
                //err.actionname = "Mailsend";
                //err.errormessage = ex.Message;
                //err.createdate = DateTime.Now;
                //db.errorlogs.Add(err);
                //db.SaveChanges();
            }

            return true;

        }
        public string Registration(string name, string Username, string Password)
        {
            var template = "<p><b>Dear " + name + ",</b></p>"
            + "<p>Thank you for registering for the HG Scholarship. We are excited to have you as part of our program.</p>"
            + "<p><b>Below are your login credentials for accessing your scholarship portal:</b></p>"
            + "<ul><li>Username: "+ Username + "</li><li>Password: "+Password+"</li></ul>"
            + "<p>You can log in using the following link:</p>"
            + "<a href='https://hgfoundation.in/'>https://hgfoundation.in/</a>"
            + "<p>Please keep your login details safe and do not share them with anyone. If you face any issues, feel free to contact us at info@hgfoundation.in.</p>"
            + "<p><b>We wish you all the best in your journey toward academic excellence!</b></p>"
             + "<p><b>Warm Regards</b></p>"
            + "<table width='600' cellspacing='0' cellpadding='0' border='0' style='padding: 32px 0; font-size:13px;font-weight: 500; font-family:-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol';>"
                + "<tbody>"
                    + "<tr>"
                        + "<td width='120'' style='vertical-align:top;padding:0 16px'>"
                            + "<a href='https://hgfoundation.in/' data-external='true'><img width='100%' style='border:none' src='https://hgfoundation.in/assets/images/hg_foundation.png'></a>"
                        + "</td>"
                        + "<td style='border-left:solid #d4d4d4 1px' width='16'></td>"
                        + "<td style='vertical-align: top; text-align:left;color:#002060; text-align:left'> <span style='display: block; padding-top: 20px; line-height:0px;color:#002060;font-size:16px; font-weight: bold;'>Team H.G. Foundation </span>"                          
                            + "<br/>"
                          + "<p style='border-bottom: 1px solid black;width:300px;'></p>"                       
                            + "<p>Board: +91-141-4106040 / 41</p>"
                              + "<p>Fax: +91-141 - 4106 044</p>"
                          + "<p>V Floor, Sheel Mohar Plaza, A-1, Tilak Marg, C-Scheme, Jaipur, Rajasthan – 302001</p>"
                          + "<a href='https://hgfoundation.in/'>www.hgfoundation.in</a>"
                            + "<br/>"
                        + "</td></td>"
                    + "</tr>"
                + "</tbody>"
            + "</table>"

            + "<p style='font-size:10px;color:#adadad;'>Disclaimer: The information contained herein (including any accompanying documents) is confidential and is intended solely"
+ "for the addressee(s). If you have erroneously received this message, please immediately delete it and notify the sender.Also, if"
+ "you are not the intended recipient, you are hereby notified that any disclosure, copying, distribution or taking any action in"
+ "reliance on the contents of this message or any accompanying document is strictly prohibited and is unlawful.The organization"
+ "is not responsible for any damage caused by a virus or alteration of the e - mail by a third party or otherwise.The contents of this"
+ "message may not necessarily represent the views or policies of H.G.Infra Engineering Limited.</p>";


            return template;
        }

    }
}