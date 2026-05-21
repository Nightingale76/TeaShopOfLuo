namespace TeaShopMIS
{
    partial class Frm_MemberInfoManage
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
            panel2 = new Panel();
            rbtn_Male = new RadioButton();
            rbtn_Female = new RadioButton();
            panel1 = new Panel();
            rbtn_Available = new RadioButton();
            rbtn_Banned = new RadioButton();
            btn_Clear = new Button();
            btn_Save = new Button();
            txt_Remark = new TextBox();
            txt_MemberName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txt_TelePhone = new TextBox();
            label3 = new Label();
            txt_MemberNumber = new TextBox();
            label2 = new Label();
            lbl_Operation = new Label();
            groupBox2 = new GroupBox();
            btn_Delete = new Button();
            lv_MemberInfo = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            btn_ban = new Button();
            btn_Available = new Button();
            lbl_Note = new Label();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel2);
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(btn_Clear);
            groupBox1.Controls.Add(btn_Save);
            groupBox1.Controls.Add(txt_Remark);
            groupBox1.Controls.Add(txt_MemberName);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txt_TelePhone);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_MemberNumber);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lbl_Operation);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(562, 209);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "编辑会员信息  状态：";
            // 
            // panel2
            // 
            panel2.Controls.Add(rbtn_Male);
            panel2.Controls.Add(rbtn_Female);
            panel2.Location = new Point(374, 67);
            panel2.Name = "panel2";
            panel2.Size = new Size(129, 29);
            panel2.TabIndex = 18;
            // 
            // rbtn_Male
            // 
            rbtn_Male.AutoSize = true;
            rbtn_Male.Location = new Point(7, -2);
            rbtn_Male.Name = "rbtn_Male";
            rbtn_Male.Size = new Size(48, 28);
            rbtn_Male.TabIndex = 11;
            rbtn_Male.TabStop = true;
            rbtn_Male.Text = "男";
            rbtn_Male.UseVisualStyleBackColor = true;
            // 
            // rbtn_Female
            // 
            rbtn_Female.AutoSize = true;
            rbtn_Female.Location = new Point(61, -2);
            rbtn_Female.Name = "rbtn_Female";
            rbtn_Female.Size = new Size(48, 28);
            rbtn_Female.TabIndex = 12;
            rbtn_Female.TabStop = true;
            rbtn_Female.Text = "女";
            rbtn_Female.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(rbtn_Available);
            panel1.Controls.Add(rbtn_Banned);
            panel1.Location = new Point(133, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(136, 33);
            panel1.TabIndex = 17;
            // 
            // rbtn_Available
            // 
            rbtn_Available.AutoSize = true;
            rbtn_Available.Location = new Point(3, 1);
            rbtn_Available.Name = "rbtn_Available";
            rbtn_Available.Size = new Size(65, 28);
            rbtn_Available.TabIndex = 9;
            rbtn_Available.TabStop = true;
            rbtn_Available.Text = "正常";
            rbtn_Available.UseVisualStyleBackColor = true;
            // 
            // rbtn_Banned
            // 
            rbtn_Banned.AutoSize = true;
            rbtn_Banned.Location = new Point(68, 1);
            rbtn_Banned.Name = "rbtn_Banned";
            rbtn_Banned.Size = new Size(65, 28);
            rbtn_Banned.TabIndex = 10;
            rbtn_Banned.TabStop = true;
            rbtn_Banned.Text = "禁用";
            rbtn_Banned.UseVisualStyleBackColor = true;
            // 
            // btn_Clear
            // 
            btn_Clear.Location = new Point(301, 151);
            btn_Clear.Name = "btn_Clear";
            btn_Clear.Size = new Size(94, 29);
            btn_Clear.TabIndex = 16;
            btn_Clear.Text = "重置";
            btn_Clear.UseVisualStyleBackColor = true;
            btn_Clear.Click += btn_Clear_Click;
            // 
            // btn_Save
            // 
            btn_Save.Location = new Point(153, 151);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(94, 29);
            btn_Save.TabIndex = 15;
            btn_Save.Text = "保存";
            btn_Save.UseVisualStyleBackColor = true;
            btn_Save.Click += btn_Save_Click;
            // 
            // txt_Remark
            // 
            txt_Remark.Location = new Point(374, 100);
            txt_Remark.Name = "txt_Remark";
            txt_Remark.Size = new Size(125, 31);
            txt_Remark.TabIndex = 14;
            // 
            // txt_MemberName
            // 
            txt_MemberName.Location = new Point(374, 28);
            txt_MemberName.Name = "txt_MemberName";
            txt_MemberName.Size = new Size(125, 31);
            txt_MemberName.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(325, 103);
            label7.Name = "label7";
            label7.Size = new Size(61, 24);
            label7.TabIndex = 8;
            label7.Text = "备注：";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(325, 67);
            label6.Name = "label6";
            label6.Size = new Size(61, 24);
            label6.TabIndex = 7;
            label6.Text = "性别：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(316, 31);
            label5.Name = "label5";
            label5.Size = new Size(70, 24);
            label5.TabIndex = 6;
            label5.Text = "姓名*：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 104);
            label4.Name = "label4";
            label4.Size = new Size(61, 24);
            label4.TabIndex = 5;
            label4.Text = "状态：";
            // 
            // txt_TelePhone
            // 
            txt_TelePhone.Location = new Point(133, 65);
            txt_TelePhone.Name = "txt_TelePhone";
            txt_TelePhone.Size = new Size(125, 31);
            txt_TelePhone.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 68);
            label3.Name = "label3";
            label3.Size = new Size(61, 24);
            label3.TabIndex = 3;
            label3.Text = "电话：";
            // 
            // txt_MemberNumber
            // 
            txt_MemberNumber.Location = new Point(133, 29);
            txt_MemberNumber.Name = "txt_MemberNumber";
            txt_MemberNumber.Size = new Size(125, 31);
            txt_MemberNumber.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 32);
            label2.Name = "label2";
            label2.Size = new Size(104, 24);
            label2.TabIndex = 1;
            label2.Text = "会员卡号*：";
            // 
            // lbl_Operation
            // 
            lbl_Operation.AutoSize = true;
            lbl_Operation.Location = new Point(167, 0);
            lbl_Operation.Name = "lbl_Operation";
            lbl_Operation.Size = new Size(44, 24);
            lbl_Operation.TabIndex = 0;
            lbl_Operation.Text = "添加";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Delete);
            groupBox2.Controls.Add(lv_MemberInfo);
            groupBox2.Controls.Add(btn_ban);
            groupBox2.Controls.Add(btn_Available);
            groupBox2.Location = new Point(12, 251);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(562, 339);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "会员信息列表";
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(389, 30);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(94, 29);
            btn_Delete.TabIndex = 4;
            btn_Delete.Text = "删除";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // lv_MemberInfo
            // 
            lv_MemberInfo.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            lv_MemberInfo.FullRowSelect = true;
            lv_MemberInfo.GridLines = true;
            lv_MemberInfo.Location = new Point(19, 76);
            lv_MemberInfo.MultiSelect = false;
            lv_MemberInfo.Name = "lv_MemberInfo";
            lv_MemberInfo.Size = new Size(525, 245);
            lv_MemberInfo.TabIndex = 3;
            lv_MemberInfo.UseCompatibleStateImageBehavior = false;
            lv_MemberInfo.View = View.Details;
            lv_MemberInfo.SelectedIndexChanged += lv_MemberInfo_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "编号";
            columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "会员姓名";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 80;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "会员卡号";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "性别";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 50;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "电话";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "状态";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "备注";
            columnHeader7.Width = 100;
            // 
            // btn_ban
            // 
            btn_ban.Location = new Point(238, 30);
            btn_ban.Name = "btn_ban";
            btn_ban.Size = new Size(94, 29);
            btn_ban.TabIndex = 1;
            btn_ban.Text = "禁用";
            btn_ban.UseVisualStyleBackColor = true;
            btn_ban.Click += btn_ban_Click;
            // 
            // btn_Available
            // 
            btn_Available.Location = new Point(89, 30);
            btn_Available.Name = "btn_Available";
            btn_Available.Size = new Size(94, 29);
            btn_Available.TabIndex = 0;
            btn_Available.Text = "设为正常";
            btn_Available.UseVisualStyleBackColor = true;
            btn_Available.Click += btn_Available_Click;
            // 
            // lbl_Note
            // 
            lbl_Note.AutoSize = true;
            lbl_Note.Location = new Point(20, 224);
            lbl_Note.Name = "lbl_Note";
            lbl_Note.Size = new Size(16, 24);
            lbl_Note.TabIndex = 2;
            lbl_Note.Text = " ";
            // 
            // Frm_MemberInfoManage
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(586, 604);
            Controls.Add(lbl_Note);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Frm_MemberInfoManage";
            Text = "会员信息管理";
            Load += Frm_MemberInfoManage_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btn_Clear;
        private Button btn_Save;
        private TextBox txt_Remark;
        private TextBox txt_MemberName;
        private RadioButton rbtn_Female;
        private RadioButton rbtn_Male;
        private RadioButton rbtn_Banned;
        private RadioButton rbtn_Available;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txt_TelePhone;
        private Label label3;
        private TextBox txt_MemberNumber;
        private Label label2;
        private Label lbl_Operation;
        private GroupBox groupBox2;
        private ListView lv_MemberInfo;
        private Button btn_ban;
        private Button btn_Available;
        private Button btn_Delete;
        private Label lbl_Note;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Panel panel1;
        private Panel panel2;
    }
}