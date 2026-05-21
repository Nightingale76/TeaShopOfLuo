namespace TeaShopMIS
{
    partial class Frm_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            系统管理ToolStripMenuItem = new ToolStripMenuItem();
            menu_TeaInfoManage = new ToolStripMenuItem();
            menu_TeaPriceManage = new ToolStripMenuItem();
            menu_MemberInfoManage = new ToolStripMenuItem();
            menu_UserInfoManage = new ToolStripMenuItem();
            menu_ChangePassword = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            menu_Exit = new ToolStripMenuItem();
            点餐服务ToolStripMenuItem = new ToolStripMenuItem();
            menu_Order = new ToolStripMenuItem();
            menu_PlayMusic = new ToolStripMenuItem();
            查询中心ToolStripMenuItem = new ToolStripMenuItem();
            menu_TeaInfoQuery = new ToolStripMenuItem();
            menu_MemberInfoQuery = new ToolStripMenuItem();
            menu_OrderInfoQuery = new ToolStripMenuItem();
            menu_BusinessChart = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btn_TeaInfoMana = new ToolStripButton();
            btn_MemberInfo = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btn_Order = new ToolStripButton();
            btn_PlayMusic = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lbl_Name = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lbl_Time = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 系统管理ToolStripMenuItem, 点餐服务ToolStripMenuItem, 查询中心ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1261, 32);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // 系统管理ToolStripMenuItem
            // 
            系统管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menu_TeaInfoManage, menu_TeaPriceManage, menu_MemberInfoManage, menu_UserInfoManage, menu_ChangePassword, toolStripSeparator2, menu_Exit });
            系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            系统管理ToolStripMenuItem.Size = new Size(92, 28);
            系统管理ToolStripMenuItem.Text = "系统管理";
            // 
            // menu_TeaInfoManage
            // 
            menu_TeaInfoManage.Name = "menu_TeaInfoManage";
            menu_TeaInfoManage.Size = new Size(196, 28);
            menu_TeaInfoManage.Text = "饮品信息管理";
            menu_TeaInfoManage.Click += menu_TeaInfoManage_Click;
            // 
            // menu_TeaPriceManage
            // 
            menu_TeaPriceManage.Name = "menu_TeaPriceManage";
            menu_TeaPriceManage.Size = new Size(196, 28);
            menu_TeaPriceManage.Text = "饮品价格管理";
            menu_TeaPriceManage.Click += menu_TeaPriceManage_Click;
            // 
            // menu_MemberInfoManage
            // 
            menu_MemberInfoManage.Name = "menu_MemberInfoManage";
            menu_MemberInfoManage.Size = new Size(196, 28);
            menu_MemberInfoManage.Text = "会员信息管理";
            menu_MemberInfoManage.Click += menu_MemberInfoManage_Click;
            // 
            // menu_UserInfoManage
            // 
            menu_UserInfoManage.Name = "menu_UserInfoManage";
            menu_UserInfoManage.Size = new Size(196, 28);
            menu_UserInfoManage.Text = "员工信息管理";
            menu_UserInfoManage.Click += menu_UserInfoManage_Click;
            // 
            // menu_ChangePassword
            // 
            menu_ChangePassword.Name = "menu_ChangePassword";
            menu_ChangePassword.Size = new Size(196, 28);
            menu_ChangePassword.Text = "修改密码";
            menu_ChangePassword.Click += menu_ChangePassword_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(193, 6);
            // 
            // menu_Exit
            // 
            menu_Exit.Name = "menu_Exit";
            menu_Exit.Size = new Size(196, 28);
            menu_Exit.Text = "退出系统";
            // 
            // 点餐服务ToolStripMenuItem
            // 
            点餐服务ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menu_Order, menu_PlayMusic });
            点餐服务ToolStripMenuItem.Name = "点餐服务ToolStripMenuItem";
            点餐服务ToolStripMenuItem.Size = new Size(92, 28);
            点餐服务ToolStripMenuItem.Text = "点餐服务";
            // 
            // menu_Order
            // 
            menu_Order.Name = "menu_Order";
            menu_Order.Size = new Size(162, 28);
            menu_Order.Text = "点餐收银";
            menu_Order.Click += menu_Order_Click;
            // 
            // menu_PlayMusic
            // 
            menu_PlayMusic.Name = "menu_PlayMusic";
            menu_PlayMusic.Size = new Size(162, 28);
            menu_PlayMusic.Text = "播放音乐";
            menu_PlayMusic.Click += menu_PlayMusic_Click;
            // 
            // 查询中心ToolStripMenuItem
            // 
            查询中心ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menu_TeaInfoQuery, menu_MemberInfoQuery, menu_OrderInfoQuery, menu_BusinessChart });
            查询中心ToolStripMenuItem.Name = "查询中心ToolStripMenuItem";
            查询中心ToolStripMenuItem.Size = new Size(92, 28);
            查询中心ToolStripMenuItem.Text = "查询中心";
            查询中心ToolStripMenuItem.Click += 查询中心ToolStripMenuItem_Click;
            // 
            // menu_TeaInfoQuery
            // 
            menu_TeaInfoQuery.Name = "menu_TeaInfoQuery";
            menu_TeaInfoQuery.Size = new Size(224, 28);
            menu_TeaInfoQuery.Text = "饮品信息查询";
            menu_TeaInfoQuery.Click += menu_TeaInfoQuery_Click;
            // 
            // menu_MemberInfoQuery
            // 
            menu_MemberInfoQuery.Name = "menu_MemberInfoQuery";
            menu_MemberInfoQuery.Size = new Size(224, 28);
            menu_MemberInfoQuery.Text = "会员信息查询";
            menu_MemberInfoQuery.Click += menu_MemberInfoQuery_Click;
            // 
            // menu_OrderInfoQuery
            // 
            menu_OrderInfoQuery.Name = "menu_OrderInfoQuery";
            menu_OrderInfoQuery.Size = new Size(224, 28);
            menu_OrderInfoQuery.Text = "营业信息统计";
            menu_OrderInfoQuery.Click += menu_OrderInfoQuery_Click;
            // 
            // menu_BusinessChart
            // 
            menu_BusinessChart.Name = "menu_BusinessChart";
            menu_BusinessChart.Size = new Size(224, 28);
            menu_BusinessChart.Text = "业绩统计分析";
            menu_BusinessChart.Click += menu_BusinessChart_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btn_TeaInfoMana, btn_MemberInfo, toolStripSeparator1, btn_Order, btn_PlayMusic });
            toolStrip1.Location = new Point(0, 32);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1261, 51);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // btn_TeaInfoMana
            // 
            btn_TeaInfoMana.Image = Properties.Resources.饮品信息管理图标;
            btn_TeaInfoMana.ImageTransparentColor = Color.Magenta;
            btn_TeaInfoMana.Name = "btn_TeaInfoMana";
            btn_TeaInfoMana.Size = new Size(116, 48);
            btn_TeaInfoMana.Text = "饮品信息管理";
            btn_TeaInfoMana.TextImageRelation = TextImageRelation.ImageAboveText;
            btn_TeaInfoMana.Click += btn_TeaInfoMana_Click;
            // 
            // btn_MemberInfo
            // 
            btn_MemberInfo.Image = Properties.Resources.会员信息管理图标;
            btn_MemberInfo.ImageTransparentColor = Color.Magenta;
            btn_MemberInfo.Name = "btn_MemberInfo";
            btn_MemberInfo.Size = new Size(116, 48);
            btn_MemberInfo.Text = "会员信息管理";
            btn_MemberInfo.TextImageRelation = TextImageRelation.ImageAboveText;
            btn_MemberInfo.Click += btn_MemberInfo_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 51);
            // 
            // btn_Order
            // 
            btn_Order.Image = Properties.Resources.点餐收银图标;
            btn_Order.ImageTransparentColor = Color.Magenta;
            btn_Order.Name = "btn_Order";
            btn_Order.Size = new Size(82, 48);
            btn_Order.Text = "点餐收银";
            btn_Order.TextImageRelation = TextImageRelation.ImageAboveText;
            btn_Order.Click += btn_Order_Click;
            // 
            // btn_PlayMusic
            // 
            btn_PlayMusic.Image = Properties.Resources.播放音乐图标;
            btn_PlayMusic.ImageTransparentColor = Color.Magenta;
            btn_PlayMusic.Name = "btn_PlayMusic";
            btn_PlayMusic.Size = new Size(82, 48);
            btn_PlayMusic.Text = "播放音乐";
            btn_PlayMusic.TextImageRelation = TextImageRelation.ImageAboveText;
            btn_PlayMusic.Click += btn_PlayMusic_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, lbl_Name, toolStripStatusLabel5, toolStripStatusLabel2, lbl_Time });
            statusStrip1.Location = new Point(0, 765);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1261, 30);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(112, 24);
            toolStripStatusLabel1.Text = "当前操作员：";
            // 
            // lbl_Name
            // 
            lbl_Name.Name = "lbl_Name";
            lbl_Name.Size = new Size(76, 24);
            lbl_Name.Text = "           ";
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(887, 24);
            toolStripStatusLabel5.Spring = true;
            toolStripStatusLabel5.Text = "     ";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.RightToLeft = RightToLeft.No;
            toolStripStatusLabel2.Size = new Size(95, 24);
            toolStripStatusLabel2.Text = "当前时间：";
            // 
            // lbl_Time
            // 
            lbl_Time.Name = "lbl_Time";
            lbl_Time.Size = new Size(76, 24);
            lbl_Time.Text = "           ";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Frm_Main
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.生成奶茶店海报图;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1261, 795);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Frm_Main";
            Text = "系统主界面";
            FormClosing += Frm_Main_FormClosing;
            Load += Frm_Main_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStrip toolStrip1;
        private StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer1;
        private ToolStripMenuItem 系统管理ToolStripMenuItem;
        private ToolStripMenuItem 点餐服务ToolStripMenuItem;
        private ToolStripMenuItem 查询中心ToolStripMenuItem;
        private ToolStripButton btn_TeaInfoMana;
        private ToolStripButton btn_MemberInfo;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btn_Order;
        private ToolStripButton btn_PlayMusic;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripMenuItem menu_TeaInfoManage;
        private ToolStripMenuItem menu_TeaPriceManage;
        private ToolStripMenuItem menu_MemberInfoManage;
        private ToolStripMenuItem menu_UserInfoManage;
        private ToolStripMenuItem menu_ChangePassword;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem menu_Exit;
        private ToolStripMenuItem menu_Order;
        private ToolStripMenuItem menu_PlayMusic;
        private ToolStripMenuItem menu_TeaInfoQuery;
        private ToolStripMenuItem menu_MemberInfoQuery;
        private ToolStripMenuItem menu_OrderInfoQuery;
        private ToolStripMenuItem menu_BusinessChart;
        private ToolStripStatusLabel lbl_Name;
        private ToolStripStatusLabel toolStripStatusLabel5;
        private ToolStripStatusLabel lbl_Time;
    }
}