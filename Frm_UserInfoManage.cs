using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeaShopMIS
{
    public partial class Frm_UserInfoManage : Form
    {
        string userid;
        public Frm_UserInfoManage()
        {
            InitializeComponent();
        }
        private void Frm_UserInfoManage_Load(object sender, EventArgs e)
        {
            DataBind_UserInfo();
        }

        protected void DataBind_UserInfo()
        {
            try
            {
                string sqlstr = "select * from User_Info";
                DataTable dt = DataWork.DataQuery(sqlstr);
                lv_UserInfo.Items.Clear();

                foreach (DataRow dr in dt.Rows)
                {
                    ListViewItem myitem = new ListViewItem(dr["UserID"].ToString());
                    myitem.SubItems.Add(dr["UserName"].ToString());
                    myitem.SubItems.Add(dr["Password"].ToString());
                    myitem.SubItems.Add(dr["RealName"].ToString());

                    switch (dr["UserType"].ToString())
                    {
                        case "1":
                            myitem.SubItems.Add("职员");
                            break;
                        case "2":
                            myitem.SubItems.Add("店长");
                            break;
                        default:
                            myitem.SubItems.Add("未知");
                            break;
                    }
                    switch (dr["Status"].ToString())
                    {
                        case "0":
                            myitem.SubItems.Add("启用");
                            break;
                        case "1":
                            myitem.SubItems.Add("禁用");
                            break;
                        default:
                            myitem.SubItems.Add("未知");
                            break;
                    }

                    lv_UserInfo.Items.Add(myitem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据绑定出错：" + ex.Message);
            }
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            string userName = txt_UserName.Text.Trim();
            string password = txt_Password.Text.Trim();
            string realName = txt_RealName.Text.Trim();

            int userType = cbox_UserType.SelectedIndex + 1;
            int status = rbtn_Available.Checked ? 0 : 1;

            if (userName == "")
            {
                lbl_Note.Text = "用户名不能为空！";
                lbl_Note.ForeColor = Color.Red;
                txt_UserName.Focus();
            }
            else if (lbl_Operation.Text == "添加")
            {
                string sqlstr = string.Format("insert into User_Info values('{0}','{1}','{2}',{3},{4})", userName, password, realName, userType, status);
                int i = DataWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "用户信息添加成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    DataBind_UserInfo();
                    ClearTextBox();
                }
                else
                {
                    lbl_Note.Text = "用户信息添加失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
            else if (lbl_Operation.Text == "修改")
            {
                string sqlstr = string.Format("update User_Info set UserName='{0}', Password='{1}',RealName = '{2}', UserType = {3}, Status = {4} where UserID = {5}",
                userName, password, realName, userType, status, userid);
                int i = DataWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "用户信息修改成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    ClearTextBox();
                    DataBind_UserInfo();
                }
                else
                {
                    lbl_Note.Text = "用户信息修改失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
        }
        protected void ClearTextBox()
        {
            txt_UserName.Text = "";
            txt_Password.Text = "";
            txt_RealName.Text = "";
            cbox_UserType.SelectedIndex = 0;
            rbtn_Available.Checked = true;

            lbl_Operation.Text = "添加";
            userid = "";
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearTextBox();
            lbl_Note.Text = "";
            userid = "";
        }

        private void lv_UserInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_UserInfo.SelectedItems.Count > 0)
            {
                ListViewItem myitem = lv_UserInfo.SelectedItems[0];
                userid = myitem.SubItems[0].Text;
                string str = string.Format("select * from User_Info where UserID={0}", userid);
                DataTable dt = DataWork.DataQuery(str);

                if (dt.Rows.Count > 0)
                {
                    txt_UserName.Text = dt.Rows[0]["UserName"].ToString();
                    txt_Password.Text = dt.Rows[0]["Password"].ToString();
                    txt_RealName.Text = dt.Rows[0]["RealName"].ToString();
                    int userTypeValue = Convert.ToInt32(dt.Rows[0]["UserType"]);
                    cbox_UserType.SelectedIndex = userTypeValue - 1;
                    switch (dt.Rows[0]["Status"].ToString())
                    {
                        case "0":
                            rbtn_Available.Checked = true;
                            break;
                        case "1":
                            rbtn_Banned.Checked = true;
                            break;
                        default:
                            rbtn_Available.Checked = true;
                            break;
                    }
                    lbl_Operation.Text = "修改";
                }
            }
        }

        private void btn_Available_Click(object sender, EventArgs e)
        {
            if (userid == "")
            {
                MessageBox.Show("请先选择要设置的用户信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要将该用户状态设置为启用吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update User_Info set Status = 0 where UserID = {0}", userid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "用户状态成功设为启用 ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_UserInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "用户状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_Ban_Click_1(object sender, EventArgs e)
        {
            if (userid == "")
            {
                MessageBox.Show("请先选择要设置的用户信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要将该用户状态设置为禁用吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update User_Info set Status = 1 where UserID = {0}", userid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "用户状态成功设为禁用 ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_UserInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "用户状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_ResetPassword_Click_1(object sender, EventArgs e)
        {
            if (userid == "")
            {
                MessageBox.Show("请先选择要设置的用户信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要将该用户密码重置为初始密码“123456”吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update User_Info set Password = '123456' where UserID = {0}", userid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "用户密码重置成功 ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_UserInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "用户密码重置失败 ！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_Delete_Click_1(object sender, EventArgs e)
        {
            if (userid == "")
            {
                MessageBox.Show("请先选择要删除的用户信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要删除选中的用户信息？ ", "删除提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("delete from User_Info where UserID = {0}", userid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "用户信息删除成功！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_UserInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "用户信息删除失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }
    }
}
