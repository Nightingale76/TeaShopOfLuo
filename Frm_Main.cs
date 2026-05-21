using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace TeaShopMIS
{
    public partial class Frm_Main : Form
    {
        public Frm_Main()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbl_Time.Text = DateTime.Now.ToString();
        }

        private void 查询中心ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Frm_Main_Load(object sender, EventArgs e)
        {
            lbl_Name.Text = ConfigurationManager.AppSettings["RealName"];
        }

        private void Frm_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("确实要退出吗", "退出提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Dispose();
                Application.Exit();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void menu_TeaInfoManage_Click(object sender, EventArgs e)
        {
            Frm_TeaInfoManage frm_teaInfoManage = new Frm_TeaInfoManage();
            frm_teaInfoManage.Show();
        }

        private void btn_TeaInfoMana_Click(object sender, EventArgs e)
        {
            Frm_TeaInfoManage frm_teaInfoManage = new Frm_TeaInfoManage();
            frm_teaInfoManage.Show();
        }

        private void menu_MemberInfoManage_Click(object sender, EventArgs e)
        {
            Frm_MemberInfoManage frm_memberInfoManage = new Frm_MemberInfoManage();
            frm_memberInfoManage.Show();
        }

        private void btn_MemberInfo_Click(object sender, EventArgs e)
        {
            Frm_MemberInfoManage frm_memberInfoManage = new Frm_MemberInfoManage();
            frm_memberInfoManage.Show();
        }

        private void menu_UserInfoManage_Click(object sender, EventArgs e)
        {
            Frm_UserInfoManage frm_userInfoManage = new Frm_UserInfoManage();
            frm_userInfoManage.Show();
        }

        private void menu_TeaPriceManage_Click(object sender, EventArgs e)
        {
            Frm_TeaPriceManage frm_teaPriceManage = new Frm_TeaPriceManage();
            frm_teaPriceManage.Show();
        }

        private void menu_Order_Click(object sender, EventArgs e)
        {
            Frm_Order frm_order = new Frm_Order();
            frm_order.Show();
        }
        private void btn_Order_Click(object sender, EventArgs e)
        {
            Frm_Order frm_order = new Frm_Order();
            frm_order.Show();
        }

        private void menu_PlayMusic_Click(object sender, EventArgs e)
        {
            Frm_PlayMusic frm_playMusic = new Frm_PlayMusic();
            frm_playMusic.Show();
        }

        private void btn_PlayMusic_Click(object sender, EventArgs e)
        {
            Frm_PlayMusic frm_playMusic = new Frm_PlayMusic();
            frm_playMusic.Show();
        }

        private void menu_TeaInfoQuery_Click(object sender, EventArgs e)
        {
            Frm_TeaInfoQuery frm_teaInfoQuery = new Frm_TeaInfoQuery();
            frm_teaInfoQuery.Show();
        }

        private void menu_MemberInfoQuery_Click(object sender, EventArgs e)
        {
            Frm_MemberInfoQuery frm_memberInfoQuery = new Frm_MemberInfoQuery();
            frm_memberInfoQuery.Show();
        }

        private void menu_OrderInfoQuery_Click(object sender, EventArgs e)
        {
            Frm_OrderInfoQuery frm_orderInfoQuery = new Frm_OrderInfoQuery();
            frm_orderInfoQuery.Show();
        }

        private void menu_BusinessChart_Click(object sender, EventArgs e)
        {
            Frm_BusinessChart frm_businessChart = new Frm_BusinessChart();
            frm_businessChart.Show();
        }

        private void menu_ChangePassword_Click(object sender, EventArgs e)
        {
            Frm_ChangePassword frm_changePassword = new Frm_ChangePassword();
            frm_changePassword.Show();
        }
    }
}