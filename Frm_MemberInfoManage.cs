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
    public partial class Frm_MemberInfoManage : Form
    {
        string memberid;

        public Frm_MemberInfoManage()
        {
            InitializeComponent();
        }
        private void Frm_MemberInfoManage_Load(object sender, EventArgs e)
        {
            DataBind_MemberInfo();
        }
        protected void DataBind_MemberInfo()
        {
            try
            {
                string sqlstr = "select * from Member_Info";
                DataTable dt = DataWork.DataQuery(sqlstr);
                lv_MemberInfo.Items.Clear();

                foreach (DataRow dr in dt.Rows)
                {
                    ListViewItem myitem = new ListViewItem(dr["MemberID"].ToString());
                    myitem.SubItems.Add(dr["MemberName"].ToString());
                    myitem.SubItems.Add(dr["MemberNumber"].ToString());

                    switch (dr["Sex"].ToString())
                    {
                        case "0":
                            myitem.SubItems.Add("男");
                            break;
                        case "1":
                            myitem.SubItems.Add("女");
                            break;
                        default:
                            myitem.SubItems.Add("未知");
                            break;
                    }

                    myitem.SubItems.Add(dr["Telephone"].ToString());

                    switch (dr["Status"].ToString())
                    {
                        case "0":
                            myitem.SubItems.Add("正常");
                            break;
                        case "1":
                            myitem.SubItems.Add("禁用");
                            break;
                        default:
                            myitem.SubItems.Add("未知");
                            break;
                    }

                    myitem.SubItems.Add(dr["Remark"].ToString());
                    lv_MemberInfo.Items.Add(myitem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据绑定出错：" + ex.Message);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string memberName = txt_MemberName.Text.Trim();
            string memberNumber = txt_MemberNumber.Text.Trim();
            string memberPhone = txt_TelePhone.Text.Trim();

            int sex = rbtn_Male.Checked ? 0 : 1;
            int status = rbtn_Available.Checked ? 0 : 1;

            string remark = txt_Remark.Text;

            if (memberName == "")
            {
                lbl_Note.Text = "会员名称不能为空！";
                lbl_Note.ForeColor = Color.Red;
                txt_MemberName.Focus();
            }
            else if (lbl_Operation.Text == "添加")
            {
                string sqlstr = string.Format("insert into Member_Info values('{0}','{1}',{2},'{3}',{4},'{5}')", memberName, memberNumber, sex, memberPhone, status, remark);
                int i = DataWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "会员信息添加成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    DataBind_MemberInfo();
                    ClearTextBox();
                }
                else
                {
                    lbl_Note.Text = "会员信息添加失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
            else if (lbl_Operation.Text == "修改")
            {
                string sqlstr = string.Format("update Member_Info set MemberName='{0}', MemberNumber='{1}',Sex = {2}, Telephone = '{3}', Status = {4}, Remark = '{5}' where MemberID = {6}",
                memberName, memberNumber, sex, memberPhone, status, remark, memberid);
                int i = DataWork.DataExcute(sqlstr);
                if (i > 0)
                {
                    lbl_Note.Text = "会员信息修改成功！";
                    lbl_Note.ForeColor = Color.Blue;
                    ClearTextBox();
                    DataBind_MemberInfo();
                }
                else
                {
                    lbl_Note.Text = "会员信息修改失败！";
                    lbl_Note.ForeColor = Color.Red;
                }
            }
        }

        protected void ClearTextBox()
        {
            txt_MemberName.Text = "";
            txt_MemberNumber.Text = "";
            txt_TelePhone.Text = "";
            txt_Remark.Text = "";
            rbtn_Available.Checked = true;
            rbtn_Male.Checked = true;

            lbl_Operation.Text = "添加";
            memberid = "";
        }


        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearTextBox();
            //lbl_Operation.Text = "添加";
            lbl_Note.Text = "";
            memberid = "";
        }

        private void lv_MemberInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lv_MemberInfo.SelectedItems.Count > 0)
            {
                ListViewItem myitem = lv_MemberInfo.SelectedItems[0];
                memberid = myitem.SubItems[0].Text;
                string str = string.Format("select * from Member_Info where MemberID={0}", memberid);
                DataTable dt = DataWork.DataQuery(str);

                if (dt.Rows.Count > 0)
                {
                    txt_MemberName.Text = dt.Rows[0]["MemberName"].ToString();
                    txt_MemberNumber.Text = dt.Rows[0]["MemberNumber"].ToString();
                    txt_TelePhone.Text = dt.Rows[0]["Telephone"].ToString();
                    txt_Remark.Text = dt.Rows[0]["Remark"].ToString();
                    switch (dt.Rows[0]["Sex"].ToString())
                    {
                        case "0":
                            rbtn_Male.Checked = true;
                            break;
                        case "1":
                            rbtn_Female.Checked = true;
                            break;
                        default:
                            rbtn_Male.Checked = true;
                            break;
                    }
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
            if (memberid == "")
            {
                MessageBox.Show("请先选择要设置的会员信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要将该会员状态设置为正常吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update Member_Info set Status = 0 where MemberID = {0}", memberid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "会员状态成功设为正常 ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_MemberInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "会员状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void btn_ban_Click(object sender, EventArgs e)
        {
            if (memberid == "")
            {
                MessageBox.Show("请先选择要设置的会员信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要将该会员状态设置为禁用吗？", "操作提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("update Member_Info set Status = 1 where MemberID = {0}", memberid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "会员状态成功设为禁用 ！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_MemberInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "会员状态修改失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (memberid == "")
            {
                MessageBox.Show("请先选择要删除的会员信息！");
            }
            else
            {
                DialogResult result = MessageBox.Show("确定要删除选中的会员信息？ ", "删除提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sqlstr = string.Format("delete from Member_Info where MemberID = {0}", memberid);
                    int i = DataWork.DataExcute(sqlstr);
                    if (i > 0)
                    {
                        lbl_Note.Text = "会员信息删除成功！";
                        lbl_Note.ForeColor = Color.Blue;
                        ClearTextBox();
                        DataBind_MemberInfo();
                    }
                    else
                    {
                        lbl_Note.Text = "会员信息删除失败！";
                        lbl_Note.ForeColor = Color.Red;
                    }
                }
            }
        }
    }
}
