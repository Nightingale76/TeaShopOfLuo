namespace TeaShopMIS
{
    partial class Frm_UserInfoManage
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
            groupBox1 = new GroupBox();
            cbox_UserType = new ComboBox();
            btn_Clear = new Button();
            btn_Save = new Button();
            txt_Password = new TextBox();
            label6 = new Label();
            label5 = new Label();
            rbtn_Banned = new RadioButton();
            rbtn_Available = new RadioButton();
            label4 = new Label();
            txt_RealName = new TextBox();
            label3 = new Label();
            txt_UserName = new TextBox();
            label2 = new Label();
            lbl_Operation = new Label();
            groupBox2 = new GroupBox();
            lv_UserInfo = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            btn_Delete = new Button();
            btn_ResetPassword = new Button();
            btn_Ban = new Button();
            btn_Available = new Button();
            lbl_Note = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbox_UserType);
            groupBox1.Controls.Add(btn_Clear);
            groupBox1.Controls.Add(btn_Save);
            groupBox1.Controls.Add(txt_Password);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(rbtn_Banned);
            groupBox1.Controls.Add(rbtn_Available);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txt_RealName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_UserName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lbl_Operation);
            groupBox1.Location = new Point(14, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(534, 239);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "编辑员工信息  状态：";
            // 
            // cbox_UserType
            // 
            cbox_UserType.FormattingEnabled = true;
            cbox_UserType.Items.AddRange(new object[] { "职员", "店长" });
            cbox_UserType.Location = new Point(357, 82);
            cbox_UserType.Name = "cbox_UserType";
            cbox_UserType.Size = new Size(125, 32);
            cbox_UserType.TabIndex = 14;
            // 
            // btn_Clear
            // 
            btn_Clear.Location = new Point(330, 182);
            btn_Clear.Name = "btn_Clear";
            btn_Clear.Size = new Size(94, 29);
            btn_Clear.TabIndex = 13;
            btn_Clear.Text = "重置";
            btn_Clear.UseVisualStyleBackColor = true;
            btn_Clear.Click += btn_Clear_Click;
            // 
            // btn_Save
            // 
            btn_Save.Location = new Point(133, 182);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(94, 29);
            btn_Save.TabIndex = 12;
            btn_Save.Text = "保存";
            btn_Save.UseVisualStyleBackColor = true;
            btn_Save.Click += btn_Save_Click;
            // 
            // txt_Password
            // 
            txt_Password.Location = new Point(357, 39);
            txt_Password.Name = "txt_Password";
            txt_Password.Size = new Size(125, 31);
            txt_Password.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(268, 85);
            label6.Name = "label6";
            label6.Size = new Size(95, 24);
            label6.TabIndex = 9;
            label6.Text = "用户类别：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(302, 43);
            label5.Name = "label5";
            label5.Size = new Size(61, 24);
            label5.TabIndex = 8;
            label5.Text = "密码：";
            // 
            // rbtn_Banned
            // 
            rbtn_Banned.AutoSize = true;
            rbtn_Banned.Location = new Point(183, 119);
            rbtn_Banned.Name = "rbtn_Banned";
            rbtn_Banned.Size = new Size(65, 28);
            rbtn_Banned.TabIndex = 7;
            rbtn_Banned.TabStop = true;
            rbtn_Banned.Text = "禁用";
            rbtn_Banned.UseVisualStyleBackColor = true;
            // 
            // rbtn_Available
            // 
            rbtn_Available.AutoSize = true;
            rbtn_Available.Location = new Point(112, 119);
            rbtn_Available.Name = "rbtn_Available";
            rbtn_Available.Size = new Size(65, 28);
            rbtn_Available.TabIndex = 6;
            rbtn_Available.TabStop = true;
            rbtn_Available.Text = "启用";
            rbtn_Available.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 121);
            label4.Name = "label4";
            label4.Size = new Size(61, 24);
            label4.TabIndex = 5;
            label4.Text = "状态：";
            // 
            // txt_RealName
            // 
            txt_RealName.Location = new Point(112, 79);
            txt_RealName.Name = "txt_RealName";
            txt_RealName.Size = new Size(125, 31);
            txt_RealName.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 82);
            label3.Name = "label3";
            label3.Size = new Size(61, 24);
            label3.TabIndex = 3;
            label3.Text = "姓名：";
            // 
            // txt_UserName
            // 
            txt_UserName.Location = new Point(112, 39);
            txt_UserName.Name = "txt_UserName";
            txt_UserName.Size = new Size(125, 31);
            txt_UserName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 43);
            label2.Name = "label2";
            label2.Size = new Size(78, 24);
            label2.TabIndex = 1;
            label2.Text = "用户名：";
            // 
            // lbl_Operation
            // 
            lbl_Operation.AutoSize = true;
            lbl_Operation.Location = new Point(174, 0);
            lbl_Operation.Name = "lbl_Operation";
            lbl_Operation.Size = new Size(44, 24);
            lbl_Operation.TabIndex = 0;
            lbl_Operation.Text = "添加";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lv_UserInfo);
            groupBox2.Controls.Add(btn_Delete);
            groupBox2.Controls.Add(btn_ResetPassword);
            groupBox2.Controls.Add(btn_Ban);
            groupBox2.Controls.Add(btn_Available);
            groupBox2.Location = new Point(14, 280);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(534, 295);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "员工信息列表";
            // 
            // lv_UserInfo
            // 
            lv_UserInfo.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lv_UserInfo.FullRowSelect = true;
            lv_UserInfo.GridLines = true;
            lv_UserInfo.Location = new Point(16, 69);
            lv_UserInfo.MultiSelect = false;
            lv_UserInfo.Name = "lv_UserInfo";
            lv_UserInfo.Size = new Size(497, 211);
            lv_UserInfo.TabIndex = 4;
            lv_UserInfo.UseCompatibleStateImageBehavior = false;
            lv_UserInfo.View = View.Details;
            lv_UserInfo.SelectedIndexChanged += lv_UserInfo_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "编号";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "用户名";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "密码";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "姓名";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 80;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "类别";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 80;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "状态";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 80;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(407, 34);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(94, 29);
            btn_Delete.TabIndex = 3;
            btn_Delete.Text = "删除";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click_1;
            // 
            // btn_ResetPassword
            // 
            btn_ResetPassword.Location = new Point(285, 34);
            btn_ResetPassword.Name = "btn_ResetPassword";
            btn_ResetPassword.Size = new Size(94, 29);
            btn_ResetPassword.TabIndex = 2;
            btn_ResetPassword.Text = "重置密码";
            btn_ResetPassword.UseVisualStyleBackColor = true;
            btn_ResetPassword.Click += btn_ResetPassword_Click_1;
            // 
            // btn_Ban
            // 
            btn_Ban.Location = new Point(163, 34);
            btn_Ban.Name = "btn_Ban";
            btn_Ban.Size = new Size(94, 29);
            btn_Ban.TabIndex = 1;
            btn_Ban.Text = "禁用";
            btn_Ban.UseVisualStyleBackColor = true;
            btn_Ban.Click += btn_Ban_Click_1;
            // 
            // btn_Available
            // 
            btn_Available.Location = new Point(41, 34);
            btn_Available.Name = "btn_Available";
            btn_Available.Size = new Size(94, 29);
            btn_Available.TabIndex = 0;
            btn_Available.Text = "启用";
            btn_Available.UseVisualStyleBackColor = true;
            btn_Available.Click += btn_Available_Click;
            // 
            // lbl_Note
            // 
            lbl_Note.AutoSize = true;
            lbl_Note.Location = new Point(20, 253);
            lbl_Note.Name = "lbl_Note";
            lbl_Note.Size = new Size(16, 24);
            lbl_Note.TabIndex = 2;
            lbl_Note.Text = " ";
            // 
            // Frm_UserInfoManage
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(562, 586);
            Controls.Add(lbl_Note);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Frm_UserInfoManage";
            Text = "员工信息管理";
            Load += Frm_UserInfoManage_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private RadioButton rbtn_Banned;
        private RadioButton rbtn_Available;
        private Label label4;
        private TextBox txt_RealName;
        private Label label3;
        private TextBox txt_UserName;
        private Label label2;
        private Label lbl_Operation;
        private GroupBox groupBox2;
        private Button btn_Clear;
        private Button btn_Save;
        private TextBox txt_Password;
        private Button btn_Delete;
        private Button btn_ResetPassword;
        private Button btn_Ban;
        private Button btn_Available;
        private ListView lv_UserInfo;
        private Label lbl_Note;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ComboBox cbox_UserType;
    }
}