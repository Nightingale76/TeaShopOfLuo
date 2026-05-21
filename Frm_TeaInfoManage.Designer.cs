namespace TeaShopMIS
{
    partial class Frm_TeaInfoManage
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
            cbb_Status = new ComboBox();
            txt_Price_Large = new TextBox();
            txt_Price_Medium = new TextBox();
            txt_Price_Small = new TextBox();
            lbl_Operation = new Label();
            btn_Cancel = new Button();
            btn_Save = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txt_TeaName = new TextBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            pictureBox1 = new PictureBox();
            btn_SelectImage = new Button();
            groupBox2 = new GroupBox();
            btn_Discontinued = new Button();
            btn_Soldout = new Button();
            btn_OnSale = new Button();
            lv_TeaInfo = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            btn_Delete = new Button();
            lbl_Note = new Label();
            openFileDialog1 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbb_Status);
            groupBox1.Controls.Add(txt_Price_Large);
            groupBox1.Controls.Add(txt_Price_Medium);
            groupBox1.Controls.Add(txt_Price_Small);
            groupBox1.Controls.Add(lbl_Operation);
            groupBox1.Controls.Add(btn_Cancel);
            groupBox1.Controls.Add(btn_Save);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txt_TeaName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(585, 282);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "编辑饮品信息  当前操作：";
            // 
            // cbb_Status
            // 
            cbb_Status.FormattingEnabled = true;
            cbb_Status.Items.AddRange(new object[] { "在售", "售完", "停售" });
            cbb_Status.Location = new Point(114, 187);
            cbb_Status.Name = "cbb_Status";
            cbb_Status.Size = new Size(175, 32);
            cbb_Status.TabIndex = 14;
            // 
            // txt_Price_Large
            // 
            txt_Price_Large.Location = new Point(114, 148);
            txt_Price_Large.Name = "txt_Price_Large";
            txt_Price_Large.Size = new Size(125, 31);
            txt_Price_Large.TabIndex = 13;
            txt_Price_Large.KeyPress += txt_Price_Large_KeyPress;
            // 
            // txt_Price_Medium
            // 
            txt_Price_Medium.Location = new Point(114, 109);
            txt_Price_Medium.Name = "txt_Price_Medium";
            txt_Price_Medium.Size = new Size(125, 31);
            txt_Price_Medium.TabIndex = 12;
            txt_Price_Medium.KeyPress += txt_Price_Medium_KeyPress;
            // 
            // txt_Price_Small
            // 
            txt_Price_Small.Location = new Point(114, 70);
            txt_Price_Small.Name = "txt_Price_Small";
            txt_Price_Small.Size = new Size(125, 31);
            txt_Price_Small.TabIndex = 11;
            txt_Price_Small.KeyPress += txt_Price_Small_KeyPress;
            // 
            // lbl_Operation
            // 
            lbl_Operation.AutoSize = true;
            lbl_Operation.Location = new Point(209, 0);
            lbl_Operation.Name = "lbl_Operation";
            lbl_Operation.Size = new Size(44, 24);
            lbl_Operation.TabIndex = 10;
            lbl_Operation.Text = "添加";
            // 
            // btn_Cancel
            // 
            btn_Cancel.Location = new Point(209, 234);
            btn_Cancel.Name = "btn_Cancel";
            btn_Cancel.Size = new Size(94, 29);
            btn_Cancel.TabIndex = 9;
            btn_Cancel.Text = "重置";
            btn_Cancel.UseVisualStyleBackColor = true;
            btn_Cancel.Click += btn_Cancel_Click;
            // 
            // btn_Save
            // 
            btn_Save.Location = new Point(57, 234);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(94, 29);
            btn_Save.TabIndex = 8;
            btn_Save.Text = "保存";
            btn_Save.UseVisualStyleBackColor = true;
            btn_Save.Click += btn_Save_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(49, 190);
            label6.Name = "label6";
            label6.Size = new Size(70, 24);
            label6.TabIndex = 7;
            label6.Text = "状态*：";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(245, 151);
            label5.Name = "label5";
            label5.Size = new Size(44, 24);
            label5.TabIndex = 6;
            label5.Text = "大份";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(245, 112);
            label4.Name = "label4";
            label4.Size = new Size(53, 24);
            label4.TabIndex = 5;
            label4.Text = "中份*";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(245, 72);
            label3.Name = "label3";
            label3.Size = new Size(44, 24);
            label3.TabIndex = 4;
            label3.Text = "小份";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 73);
            label2.Name = "label2";
            label2.Size = new Size(95, 24);
            label2.TabIndex = 3;
            label2.Text = "饮品价格：";
            // 
            // txt_TeaName
            // 
            txt_TeaName.Location = new Point(114, 31);
            txt_TeaName.Name = "txt_TeaName";
            txt_TeaName.Size = new Size(175, 31);
            txt_TeaName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 34);
            label1.Name = "label1";
            label1.Size = new Size(104, 24);
            label1.TabIndex = 1;
            label1.Text = "饮品名称*：";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(btn_SelectImage);
            groupBox3.Location = new Point(359, 15);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(220, 248);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "饮品图片";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(9, 55);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 187);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btn_SelectImage
            // 
            btn_SelectImage.Location = new Point(6, 23);
            btn_SelectImage.Name = "btn_SelectImage";
            btn_SelectImage.Size = new Size(94, 29);
            btn_SelectImage.TabIndex = 0;
            btn_SelectImage.Text = "选择图片";
            btn_SelectImage.UseVisualStyleBackColor = true;
            btn_SelectImage.Click += btn_SelectImage_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Discontinued);
            groupBox2.Controls.Add(btn_Soldout);
            groupBox2.Controls.Add(btn_OnSale);
            groupBox2.Controls.Add(lv_TeaInfo);
            groupBox2.Controls.Add(btn_Delete);
            groupBox2.Location = new Point(12, 324);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(585, 314);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "饮品信息列表";
            // 
            // btn_Discontinued
            // 
            btn_Discontinued.Location = new Point(314, 29);
            btn_Discontinued.Name = "btn_Discontinued";
            btn_Discontinued.Size = new Size(94, 29);
            btn_Discontinued.TabIndex = 7;
            btn_Discontinued.Text = "停售";
            btn_Discontinued.UseVisualStyleBackColor = true;
            btn_Discontinued.Click += btn_Discontinued_Click;
            // 
            // btn_Soldout
            // 
            btn_Soldout.Location = new Point(179, 29);
            btn_Soldout.Name = "btn_Soldout";
            btn_Soldout.Size = new Size(94, 29);
            btn_Soldout.TabIndex = 6;
            btn_Soldout.Text = "售完";
            btn_Soldout.UseVisualStyleBackColor = true;
            btn_Soldout.Click += btn_Soldout_Click;
            // 
            // btn_OnSale
            // 
            btn_OnSale.Location = new Point(44, 29);
            btn_OnSale.Name = "btn_OnSale";
            btn_OnSale.Size = new Size(94, 29);
            btn_OnSale.TabIndex = 5;
            btn_OnSale.Text = "在售";
            btn_OnSale.UseVisualStyleBackColor = true;
            btn_OnSale.Click += btn_OnSale_Click;
            // 
            // lv_TeaInfo
            // 
            lv_TeaInfo.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            lv_TeaInfo.FullRowSelect = true;
            lv_TeaInfo.GridLines = true;
            lv_TeaInfo.Location = new Point(6, 64);
            lv_TeaInfo.MultiSelect = false;
            lv_TeaInfo.Name = "lv_TeaInfo";
            lv_TeaInfo.Size = new Size(573, 244);
            lv_TeaInfo.TabIndex = 4;
            lv_TeaInfo.UseCompatibleStateImageBehavior = false;
            lv_TeaInfo.View = View.Details;
            lv_TeaInfo.SelectedIndexChanged += lv_TeaInfo_SelectedIndexChanged;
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
            // btn_Delete
            // 
            btn_Delete.Location = new Point(449, 29);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(94, 29);
            btn_Delete.TabIndex = 3;
            btn_Delete.Text = "删除";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // lbl_Note
            // 
            lbl_Note.AutoSize = true;
            lbl_Note.ForeColor = Color.FromArgb(192, 0, 0);
            lbl_Note.Location = new Point(15, 297);
            lbl_Note.Name = "lbl_Note";
            lbl_Note.Size = new Size(16, 24);
            lbl_Note.TabIndex = 2;
            lbl_Note.Text = " ";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Frm_TeaInfoManage
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(609, 650);
            Controls.Add(lbl_Note);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Frm_TeaInfoManage";
            Text = "饮品信息管理";
            Load += Frm_TeaInfoManage_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Label lbl_Operation;
        private Button btn_Cancel;
        private Button btn_Save;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txt_TeaName;
        private Label label1;
        private ComboBox cbb_Status;
        private TextBox txt_Price_Large;
        private TextBox txt_Price_Medium;
        private TextBox txt_Price_Small;
        private PictureBox pictureBox1;
        private Button btn_SelectImage;
        private Label lbl_Note;
        private ListView lv_TeaInfo;
        private Button btn_Delete;
        private OpenFileDialog openFileDialog1;
        private Button btn_Soldout;
        private Button btn_OnSale;
        private Button btn_Discontinued;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
    }
}