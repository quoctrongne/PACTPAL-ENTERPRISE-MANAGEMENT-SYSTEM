using AppCNPM.GUI.HomePage;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using AppCNPM.DAO;
using System.Runtime.CompilerServices;
using DocumentFormat.OpenXml.Office2016.Drawing.Charts;
namespace AppCNPM.BLL.Account
{
    internal class Login
    {
        private static int MaxLoginLose = int.Parse(ConfigurationManager.AppSettings["MaxLoginLose"]);
        private static int MaxCountDown = int.Parse(ConfigurationManager.AppSettings["MaxCountDown"]);
        // Handle Login
        public static bool handleLogin(string username, string password)
        {
            if (username == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản", "Thông Báo");
                return false;
            }

            if (password == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu", "Thông Báo");
                return false;
            }
            
            if (DAO.Account.checkAccountUsername(username) == false)
            {
                MessageBox.Show("Không tìm khấy tài khoản", "Thông Báo");
                return false;
            }

            int LoginLose = DAO.Account.getNumLoginLose(username);
            if (LoginLose >= MaxLoginLose)
            {
                DialogResult result = MessageBox.Show("Tài khoản của bạn đã bị khóa, bạn có muốn đợi để mở lại tài khoản không ?", "Xác Nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (LockFormLogin(MaxCountDown, username))
                    {
                        MessageBox.Show("Tài khoản đã mở khóa thành công, vui lòng đăng nhập lại ", "Thông Báo");
                        return false;
                        
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản vẫn bị khóa.");
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("Tài khoản của bạn vẫn bị khóa ", "Thông Báo");
                    return false;
                }
            }
            
            if (DAO.Account.checkAccountPassword(username, password))
            {
                DAO.Account.setNumLogin(username, 0);
                return true;
            }
            else
            {
                MessageBox.Show("Đăng nhập sai mật khẩu còn " + (MaxLoginLose - 1 - LoginLose) + " lần thử", "Thông Báo");
                DAO.Account.setNumLogin(username, LoginLose + 1);
                return false;
            }
            MessageBox.Show("Lỗi đăng nhập");
            return false;
        }
        private static bool LockFormLogin(int num,string username)
        {

            int countDown = MaxCountDown;
            bool checkLogin = false;
            System.Windows.Forms.Timer time = new System.Windows.Forms.Timer();

            // Form
            Form frm = new Form();
            frm.Size = new Size(300, 200);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Text = "Lock Login";

            Label lb = new Label();
            lb.Location = new Point(50, 30);
            lb.AutoSize = true;
            lb.Text = "Thời Gian Còn Lại: "+countDown+" Giây";
            frm.Controls.Add(lb);

            Button btn = new Button();
            btn.Location = new Point(100, 100);
            btn.Text = "Dừng";
            btn.Click += (sender, e) =>
            {
                checkLogin = false;
                frm.Close();
            };
            frm.Controls.Add(btn);

            time.Tick += new EventHandler((sender, e) =>
            {
                countDown--;
                if (countDown <= 0)
                {
                    time.Stop();
                    DAO.Account.setNumLogin(username, 0);
                    checkLogin = true;
                    frm.Close();

                }
                lb.Text = "Thời Gian Còn Lại: " + countDown + " Giây";

            });
            time.Interval = 1000; // 1s
            time.Start();

            frm.ShowDialog();
            return checkLogin;
        }



    }
}
