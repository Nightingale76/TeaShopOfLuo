using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace TeaShopMIS
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
        }

        protected string StringFilter(string str)
        {
            str = str.Replace("or", "");
            str = str.Replace("and", "");
            str = str.Replace("--", "");
            str = str.Replace(" ", "");
            return str;
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = StringFilter(txt_username.Text);
            string password = StringFilter(txt_password.Text);
            if (username == "")
            {
                lbl_note.Text = "账号不能为空！";
                txt_password.Focus();
            }
            else if (password == "")
            {
                lbl_note.Text = "密码不能为空！";
                txt_password.Focus();
            }
            else
            {
                string sqlstr = string.Format("select * from User_Info where UserName='{0}'", username);
                DataTable dt = DataWork.DataQuery(sqlstr);
                if (dt.Rows.Count == 0)
                {
                    //lbl_note.Text = "用户不存在！";
                    //txt_username.Focus();
                    MessageBox.Show("用户不存在！");
                }
                else if (dt.Rows[0]["Password"].ToString() != password)
                {
                    MessageBox.Show("密码错误！");
                }
                else if (dt.Rows[0]["Status"].ToString() != "0")
                {
                    MessageBox.Show("该用户状态已失效，请联系管理员！");
                }
                else
                {
                    Frm_Main frm_main = new Frm_Main();

                    ConfigurationManager.AppSettings["UserID"] = dt.Rows[0]["UserID"].ToString();
                    ConfigurationManager.AppSettings["UserName"] = dt.Rows[0]["UserName"].ToString();
                    ConfigurationManager.AppSettings["RealName"] = dt.Rows[0]["RealName"].ToString();

                    frm_main.Show();
                    this.Hide();
                }
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Application.Exit();
        }
    }
}
