using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using System.Configuration;

namespace AppCNPM.BLL.Account
{
    internal class ForgetPass
    {
        public static int sendOTPToEmail(string email) 
        {
            if (string.IsNullOrEmpty(email) || email == "") 
            {
                MessageBox.Show("Không được để email trống", "Thông Báo");
                return 0;
            }
            if (email.Length > 50)
            {
                MessageBox.Show("Email quá dài", "Thông Báo");
                return 0;

            }
            if (!DAO.Account.checkEmailDB(email))
            {
                MessageBox.Show("Email không tồn tại", "Thông Báo");
                return 0;
            }
            
            int codeOTP = new Random().Next(100000, 1000000);
            try
            {
                //var fromAddress = new MailAddress("minhtruongb16@gmail.com");
                var fromAddress = new MailAddress(ConfigurationManager.AppSettings["EmailAppConfig"]);

                var toAddress = new MailAddress(email);
                const string subject = "OTP code";
                const string frompass = "qtbnwfphcipyguyl";
                string body = codeOTP.ToString();

                var smtp = new SmtpClient()
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, frompass),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
                MessageBox.Show("OTP đã gửi tới email của bạn");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi OTP " + ex.Message);
                return 0;
            }
            return codeOTP;
        }
        public static bool sendPassToEmail(string email)
        {
            int pass = new Random().Next(100000, 1000000);
            try
            {
                //var fromAddress = new MailAddress("minhtruongb16@gmail.com");
                var fromAddress = new MailAddress(ConfigurationManager.AppSettings["EmailAppConfig"]);

                var toAddress = new MailAddress(email);
                string subject = "Mật khẩu mới của"+ DAO.Account.getUserFormEmail(email);
                const string frompass = "qtbnwfphcipyguyl";
                string body = pass.ToString();

                var smtp = new SmtpClient()
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, frompass),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
                MessageBox.Show("Mật khẩu đã được gửi tới: "+email,"Thông Báo");
                
                return DAO.Account.updateNewPass(email, pass.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi mật khẩu " + ex.Message);
                return false;
            }
        }
        public static bool sendPassToEmailNonRandom(string email,string pass)
        {
            try
            {
                //var fromAddress = new MailAddress("minhtruongb16@gmail.com");
                var fromAddress = new MailAddress(ConfigurationManager.AppSettings["EmailAppConfig"]);

                var toAddress = new MailAddress(email);
                string subject = "Mật khẩu mới của" + DAO.Account.getUserFormEmail(email);
                const string frompass = "qtbnwfphcipyguyl";
                string body = pass.ToString();

                var smtp = new SmtpClient()
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, frompass),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
                MessageBox.Show("Mật khẩu đã được gửi tới: "+email,"Thông Báo");

                return DAO.Account.updateNewPass(email, pass.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi mật khẩu " + ex.Message);
                return false;
            }
        }
        public static bool AuthenticationOTP(string email, int inputOTP, int codeOTP)
        {
            if (inputOTP != codeOTP)
            {
                return false;
            }
            return sendPassToEmail(email);
        }

    }
}
