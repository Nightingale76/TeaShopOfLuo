namespace TeaShopMIS
{
    partial class Frm_TeaInfoQuery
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
            button2 = new Button();
            btn_Search = new Button();
            cbb_Status = new ComboBox();
            chb_Status = new CheckBox();
            txt_Price_Large = new TextBox();
            cbb_Price_Large = new ComboBox();
            chb_Price_Large = new CheckBox();
            txt_Price_Medium = new TextBox();
            cbb_Price_Medium = new ComboBox();
            chb_Price_Medium = new CheckBox();
            txt_Price_Small = new TextBox();
            cbb_Price_Small = new ComboBox();
            chb_Price_Small = new CheckBox();
            groupBox2 = new GroupBox();
            lv_TeaInfo = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(btn_Search);
            groupBox1.Controls.Add(cbb_Status);
            groupBox1.Controls.Add(chb_Status);
            groupBox1.Controls.Add(txt_Price_Large);
            groupBox1.Controls.Add(cbb_Price_Large);
            groupBox1.Controls.Add(chb_Price_Large);
            groupBox1.Controls.Add(txt_Price_Medium);
            groupBox1.Controls.Add(cbb_Price_Medium);
            groupBox1.Controls.Add(chb_Price_Medium);
            groupBox1.Controls.Add(txt_Price_Small);
            groupBox1.Controls.Add(cbb_Price_Small);
            groupBox1.Controls.Add(chb_Price_Small);
            groupBox1.Location = new Point(13, 9);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(742, 121);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "查询条件";
            // 
            // button2
            // 
            button2.Location = new Point(622, 65);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 12;
            button2.Text = "清空";
            button2.UseVisualStyleBackColor = true;
            // 
            // btn_Search
            // 
            btn_Search.Location = new Point(622, 29);
            btn_Search.Name = "btn_Search";
            btn_Search.Size = new Size(94, 29);
            btn_Search.TabIndex = 11;
            btn_Search.Text = "查询";
            btn_Search.UseVisualStyleBackColor = true;
            btn_Search.Click += btn_Search_Click;
            // 
            // cbb_Status
            // 
            cbb_Status.FormattingEnabled = true;
            cbb_Status.Items.AddRange(new object[] { "全部", "在售", "售完", "停售" });
            cbb_Status.Location = new Point(393, 62);
            cbb_Status.Name = "cbb_Status";
            cbb_Status.Size = new Size(151, 32);
            cbb_Status.TabIndex = 10;
            // 
            // chb_Status
            // 
            chb_Status.AutoSize = true;
            chb_Status.Location = new Point(310, 64);
            chb_Status.Name = "chb_Status";
            chb_Status.Size = new Size(66, 28);
            chb_Status.TabIndex = 9;
            chb_Status.Text = "状态";
            chb_Status.UseVisualStyleBackColor = true;
            // 
            // txt_Price_Large
            // 
            txt_Price_Large.Location = new Point(165, 62);
            txt_Price_Large.Name = "txt_Price_Large";
            txt_Price_Large.Size = new Size(125, 31);
            txt_Price_Large.TabIndex = 8;
            // 
            // cbb_Price_Large
            // 
            cbb_Price_Large.FormattingEnabled = true;
            cbb_Price_Large.Items.AddRange(new object[] { "=", "<", ">" });
            cbb_Price_Large.Location = new Point(111, 62);
            cbb_Price_Large.Name = "cbb_Price_Large";
            cbb_Price_Large.Size = new Size(48, 32);
            cbb_Price_Large.TabIndex = 7;
            // 
            // chb_Price_Large
            // 
            chb_Price_Large.AutoSize = true;
            chb_Price_Large.Location = new Point(6, 64);
            chb_Price_Large.Name = "chb_Price_Large";
            chb_Price_Large.Size = new Size(117, 28);
            chb_Price_Large.TabIndex = 6;
            chb_Price_Large.Text = "价格（大）";
            chb_Price_Large.UseVisualStyleBackColor = true;
            // 
            // txt_Price_Medium
            // 
            txt_Price_Medium.Location = new Point(475, 28);
            txt_Price_Medium.Name = "txt_Price_Medium";
            txt_Price_Medium.Size = new Size(125, 31);
            txt_Price_Medium.TabIndex = 5;
            // 
            // cbb_Price_Medium
            // 
            cbb_Price_Medium.FormattingEnabled = true;
            cbb_Price_Medium.Items.AddRange(new object[] { "=", "<", ">" });
            cbb_Price_Medium.Location = new Point(421, 28);
            cbb_Price_Medium.Name = "cbb_Price_Medium";
            cbb_Price_Medium.Size = new Size(48, 32);
            cbb_Price_Medium.TabIndex = 4;
            // 
            // chb_Price_Medium
            // 
            chb_Price_Medium.AutoSize = true;
            chb_Price_Medium.Location = new Point(310, 30);
            chb_Price_Medium.Name = "chb_Price_Medium";
            chb_Price_Medium.Size = new Size(117, 28);
            chb_Price_Medium.TabIndex = 3;
            chb_Price_Medium.Text = "价格（中）";
            chb_Price_Medium.UseVisualStyleBackColor = true;
            // 
            // txt_Price_Small
            // 
            txt_Price_Small.Location = new Point(165, 26);
            txt_Price_Small.Name = "txt_Price_Small";
            txt_Price_Small.Size = new Size(125, 31);
            txt_Price_Small.TabIndex = 2;
            // 
            // cbb_Price_Small
            // 
            cbb_Price_Small.FormattingEnabled = true;
            cbb_Price_Small.Items.AddRange(new object[] { "=", "<", ">" });
            cbb_Price_Small.Location = new Point(111, 26);
            cbb_Price_Small.Name = "cbb_Price_Small";
            cbb_Price_Small.Size = new Size(48, 32);
            cbb_Price_Small.TabIndex = 1;
            // 
            // chb_Price_Small
            // 
            chb_Price_Small.AutoSize = true;
            chb_Price_Small.Location = new Point(6, 30);
            chb_Price_Small.Name = "chb_Price_Small";
            chb_Price_Small.Size = new Size(117, 28);
            chb_Price_Small.TabIndex = 0;
            chb_Price_Small.Text = "价格（小）";
            chb_Price_Small.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lv_TeaInfo);
            groupBox2.Location = new Point(13, 136);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(742, 448);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "饮品信息列表";
            // 
            // lv_TeaInfo
            // 
            lv_TeaInfo.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            lv_TeaInfo.FullRowSelect = true;
            lv_TeaInfo.GridLines = true;
            lv_TeaInfo.Location = new Point(6, 30);
            lv_TeaInfo.MultiSelect = false;
            lv_TeaInfo.Name = "lv_TeaInfo";
            lv_TeaInfo.Size = new Size(730, 412);
            lv_TeaInfo.TabIndex = 5;
            lv_TeaInfo.UseCompatibleStateImageBehavior = false;
            lv_TeaInfo.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "编号";
            columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "饮品名称";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "价格（小）";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "价格（中）";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "价格（大）";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "状态";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "图片路径";
            columnHeader7.Width = 150;
            // 
            // Frm_TeaInfoQuery
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(767, 596);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Frm_TeaInfoQuery";
            Text = "饮品信息查询";
            Load += Frm_TeaInfoQuery_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txt_Price_Small;
        private ComboBox cbb_Price_Small;
        private CheckBox chb_Price_Small;
        private GroupBox groupBox2;
        private TextBox txt_Price_Medium;
        private ComboBox cbb_Price_Medium;
        private CheckBox chb_Price_Medium;
        private ComboBox comboBox4;
        private CheckBox chb_Status;
        private TextBox txt_Price_Large;
        private ComboBox comboBox3;
        private CheckBox chb_Price_Large;
        private ComboBox cbb_Status;
        private ComboBox cbb_Price_Large;
        private Button button2;
        private Button btn_Search;
        private ListView lv_TeaInfo;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
    }
}