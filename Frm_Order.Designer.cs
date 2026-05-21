namespace TeaShopMIS
{
    partial class Frm_Order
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
            groupBox1 = new GroupBox();
            btn_AddOrder = new Button();
            txt_Quantity = new NumericUpDown();
            txt_Remark1 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            lbl_Price_Large = new Label();
            lbl_Price_Medium = new Label();
            lbl_Price_Small = new Label();
            label4 = new Label();
            panel1 = new Panel();
            rb_Large = new RadioButton();
            rb_Medium = new RadioButton();
            rb_Small = new RadioButton();
            lbl_TeaName = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            lv_TeaInfo = new ListView();
            imageList1 = new ImageList(components);
            groupBox2 = new GroupBox();
            txt_DiscountMoney = new TextBox();
            txt_DiscountRate = new NumericUpDown();
            txt_PaidUpMoney = new TextBox();
            txt_DueMoney = new TextBox();
            txt_MemberNumber = new TextBox();
            txt_Remark2 = new TextBox();
            btn_Cancel = new Button();
            btn_Pay = new Button();
            panel2 = new Panel();
            rb_Payway4 = new RadioButton();
            rb_Payway3 = new RadioButton();
            rb_Payway2 = new RadioButton();
            rb_Payway1 = new RadioButton();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            btn_Remove = new Button();
            btn_Decrease1 = new Button();
            btn_Increase1 = new Button();
            lv_OrderInfo = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            label3 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_Quantity).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_DiscountRate).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_AddOrder);
            groupBox1.Controls.Add(txt_Quantity);
            groupBox1.Controls.Add(txt_Remark1);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(lbl_Price_Large);
            groupBox1.Controls.Add(lbl_Price_Medium);
            groupBox1.Controls.Add(lbl_Price_Small);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(lbl_TeaName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(lv_TeaInfo);
            groupBox1.Location = new Point(12, 44);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(602, 630);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "选择饮品信息";
            // 
            // btn_AddOrder
            // 
            btn_AddOrder.Location = new Point(479, 551);
            btn_AddOrder.Name = "btn_AddOrder";
            btn_AddOrder.Size = new Size(94, 42);
            btn_AddOrder.TabIndex = 14;
            btn_AddOrder.Text = "加入订单";
            btn_AddOrder.UseVisualStyleBackColor = true;
            btn_AddOrder.Click += btn_AddOrder_Click;
            // 
            // txt_Quantity
            // 
            txt_Quantity.Location = new Point(292, 536);
            txt_Quantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            txt_Quantity.Name = "txt_Quantity";
            txt_Quantity.ReadOnly = true;
            txt_Quantity.Size = new Size(150, 31);
            txt_Quantity.TabIndex = 13;
            txt_Quantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txt_Remark1
            // 
            txt_Remark1.Location = new Point(292, 577);
            txt_Remark1.Name = "txt_Remark1";
            txt_Remark1.Size = new Size(150, 31);
            txt_Remark1.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(231, 580);
            label9.Name = "label9";
            label9.Size = new Size(61, 24);
            label9.TabIndex = 10;
            label9.Text = "备注：";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(231, 538);
            label8.Name = "label8";
            label8.Size = new Size(61, 24);
            label8.TabIndex = 9;
            label8.Text = "数量：";
            // 
            // lbl_Price_Large
            // 
            lbl_Price_Large.AutoSize = true;
            lbl_Price_Large.Location = new Point(457, 496);
            lbl_Price_Large.Name = "lbl_Price_Large";
            lbl_Price_Large.Size = new Size(67, 24);
            lbl_Price_Large.TabIndex = 8;
            lbl_Price_Large.Text = "(价格）";
            // 
            // lbl_Price_Medium
            // 
            lbl_Price_Medium.AutoSize = true;
            lbl_Price_Medium.Location = new Point(380, 496);
            lbl_Price_Medium.Name = "lbl_Price_Medium";
            lbl_Price_Medium.Size = new Size(67, 24);
            lbl_Price_Medium.TabIndex = 7;
            lbl_Price_Medium.Text = "(价格）";
            // 
            // lbl_Price_Small
            // 
            lbl_Price_Small.AutoSize = true;
            lbl_Price_Small.Location = new Point(303, 496);
            lbl_Price_Small.Name = "lbl_Price_Small";
            lbl_Price_Small.Size = new Size(67, 24);
            lbl_Price_Small.TabIndex = 6;
            lbl_Price_Small.Text = "(价格）";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(231, 496);
            label4.Name = "label4";
            label4.Size = new Size(61, 24);
            label4.TabIndex = 5;
            label4.Text = "价格：";
            // 
            // panel1
            // 
            panel1.Controls.Add(rb_Large);
            panel1.Controls.Add(rb_Medium);
            panel1.Controls.Add(rb_Small);
            panel1.Location = new Point(292, 462);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 35);
            panel1.TabIndex = 4;
            // 
            // rb_Large
            // 
            rb_Large.AutoSize = true;
            rb_Large.Location = new Point(153, 3);
            rb_Large.Name = "rb_Large";
            rb_Large.Size = new Size(65, 28);
            rb_Large.TabIndex = 2;
            rb_Large.Text = "大份";
            rb_Large.UseVisualStyleBackColor = true;
            // 
            // rb_Medium
            // 
            rb_Medium.AutoSize = true;
            rb_Medium.Checked = true;
            rb_Medium.Location = new Point(78, 3);
            rb_Medium.Name = "rb_Medium";
            rb_Medium.Size = new Size(65, 28);
            rb_Medium.TabIndex = 1;
            rb_Medium.TabStop = true;
            rb_Medium.Text = "中份";
            rb_Medium.UseVisualStyleBackColor = true;
            // 
            // rb_Small
            // 
            rb_Small.AutoSize = true;
            rb_Small.Location = new Point(3, 3);
            rb_Small.Name = "rb_Small";
            rb_Small.Size = new Size(65, 28);
            rb_Small.TabIndex = 0;
            rb_Small.Text = "小份";
            rb_Small.UseVisualStyleBackColor = true;
            // 
            // lbl_TeaName
            // 
            lbl_TeaName.AutoSize = true;
            lbl_TeaName.Location = new Point(292, 430);
            lbl_TeaName.Name = "lbl_TeaName";
            lbl_TeaName.Size = new Size(78, 24);
            lbl_TeaName.TabIndex = 3;
            lbl_TeaName.Text = "（名称）";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(197, 430);
            label2.Name = "label2";
            label2.Size = new Size(95, 24);
            label2.TabIndex = 2;
            label2.Text = "饮品名称：";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(13, 430);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(166, 175);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lv_TeaInfo
            // 
            lv_TeaInfo.LargeImageList = imageList1;
            lv_TeaInfo.Location = new Point(13, 31);
            lv_TeaInfo.MultiSelect = false;
            lv_TeaInfo.Name = "lv_TeaInfo";
            lv_TeaInfo.Size = new Size(577, 387);
            lv_TeaInfo.TabIndex = 0;
            lv_TeaInfo.UseCompatibleStateImageBehavior = false;
            lv_TeaInfo.SelectedIndexChanged += lv_TeaInfo_SelectedIndexChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(48, 48);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_DiscountMoney);
            groupBox2.Controls.Add(txt_DiscountRate);
            groupBox2.Controls.Add(txt_PaidUpMoney);
            groupBox2.Controls.Add(txt_DueMoney);
            groupBox2.Controls.Add(txt_MemberNumber);
            groupBox2.Controls.Add(txt_Remark2);
            groupBox2.Controls.Add(btn_Cancel);
            groupBox2.Controls.Add(btn_Pay);
            groupBox2.Controls.Add(panel2);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(btn_Remove);
            groupBox2.Controls.Add(btn_Decrease1);
            groupBox2.Controls.Add(btn_Increase1);
            groupBox2.Controls.Add(lv_OrderInfo);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(620, 44);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(387, 630);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "订单信息";
            // 
            // txt_DiscountMoney
            // 
            txt_DiscountMoney.Location = new Point(101, 469);
            txt_DiscountMoney.Name = "txt_DiscountMoney";
            txt_DiscountMoney.Size = new Size(193, 31);
            txt_DiscountMoney.TabIndex = 20;
            // 
            // txt_DiscountRate
            // 
            txt_DiscountRate.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            txt_DiscountRate.Location = new Point(101, 436);
            txt_DiscountRate.Name = "txt_DiscountRate";
            txt_DiscountRate.Size = new Size(193, 31);
            txt_DiscountRate.TabIndex = 19;
            txt_DiscountRate.Leave += txt_DiscountRate_Leave;
            // 
            // txt_PaidUpMoney
            // 
            txt_PaidUpMoney.Location = new Point(101, 502);
            txt_PaidUpMoney.Name = "txt_PaidUpMoney";
            txt_PaidUpMoney.Size = new Size(193, 31);
            txt_PaidUpMoney.TabIndex = 17;
            // 
            // txt_DueMoney
            // 
            txt_DueMoney.Location = new Point(101, 403);
            txt_DueMoney.Name = "txt_DueMoney";
            txt_DueMoney.Size = new Size(193, 31);
            txt_DueMoney.TabIndex = 15;
            // 
            // txt_MemberNumber
            // 
            txt_MemberNumber.Location = new Point(101, 370);
            txt_MemberNumber.Name = "txt_MemberNumber";
            txt_MemberNumber.Size = new Size(193, 31);
            txt_MemberNumber.TabIndex = 14;
            // 
            // txt_Remark2
            // 
            txt_Remark2.Location = new Point(101, 337);
            txt_Remark2.Name = "txt_Remark2";
            txt_Remark2.Size = new Size(193, 31);
            txt_Remark2.TabIndex = 13;
            // 
            // btn_Cancel
            // 
            btn_Cancel.Location = new Point(228, 592);
            btn_Cancel.Name = "btn_Cancel";
            btn_Cancel.Size = new Size(94, 29);
            btn_Cancel.TabIndex = 12;
            btn_Cancel.Text = "取消订单";
            btn_Cancel.UseVisualStyleBackColor = true;
            btn_Cancel.Click += btn_Cancel_Click;
            // 
            // btn_Pay
            // 
            btn_Pay.Location = new Point(84, 592);
            btn_Pay.Name = "btn_Pay";
            btn_Pay.Size = new Size(94, 29);
            btn_Pay.TabIndex = 11;
            btn_Pay.Text = "确定支付";
            btn_Pay.UseVisualStyleBackColor = true;
            btn_Pay.Click += btn_Pay_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(rb_Payway4);
            panel2.Controls.Add(rb_Payway3);
            panel2.Controls.Add(rb_Payway2);
            panel2.Controls.Add(rb_Payway1);
            panel2.Location = new Point(101, 536);
            panel2.Name = "panel2";
            panel2.Size = new Size(264, 53);
            panel2.TabIndex = 10;
            // 
            // rb_Payway4
            // 
            rb_Payway4.AutoSize = true;
            rb_Payway4.Location = new Point(157, 27);
            rb_Payway4.Name = "rb_Payway4";
            rb_Payway4.Size = new Size(82, 28);
            rb_Payway4.TabIndex = 3;
            rb_Payway4.Text = "支付宝";
            rb_Payway4.UseVisualStyleBackColor = true;
            // 
            // rb_Payway3
            // 
            rb_Payway3.AutoSize = true;
            rb_Payway3.Checked = true;
            rb_Payway3.Location = new Point(22, 27);
            rb_Payway3.Name = "rb_Payway3";
            rb_Payway3.Size = new Size(65, 28);
            rb_Payway3.TabIndex = 2;
            rb_Payway3.TabStop = true;
            rb_Payway3.Text = "微信";
            rb_Payway3.UseVisualStyleBackColor = true;
            // 
            // rb_Payway2
            // 
            rb_Payway2.AutoSize = true;
            rb_Payway2.Location = new Point(157, 3);
            rb_Payway2.Name = "rb_Payway2";
            rb_Payway2.Size = new Size(82, 28);
            rb_Payway2.TabIndex = 1;
            rb_Payway2.Text = "银行卡";
            rb_Payway2.UseVisualStyleBackColor = true;
            // 
            // rb_Payway1
            // 
            rb_Payway1.AutoSize = true;
            rb_Payway1.Location = new Point(22, 3);
            rb_Payway1.Name = "rb_Payway1";
            rb_Payway1.Size = new Size(65, 28);
            rb_Payway1.TabIndex = 0;
            rb_Payway1.Text = "现金";
            rb_Payway1.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(11, 541);
            label15.Name = "label15";
            label15.Size = new Size(95, 24);
            label15.TabIndex = 9;
            label15.Text = "付款方式：";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(11, 505);
            label14.Name = "label14";
            label14.Size = new Size(95, 24);
            label14.TabIndex = 8;
            label14.Text = "实付金额：";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(11, 438);
            label13.Name = "label13";
            label13.Size = new Size(95, 24);
            label13.TabIndex = 7;
            label13.Text = "折扣比例：";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(11, 406);
            label12.Name = "label12";
            label12.Size = new Size(95, 24);
            label12.TabIndex = 6;
            label12.Text = "订单金额：";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(11, 373);
            label11.Name = "label11";
            label11.Size = new Size(95, 24);
            label11.TabIndex = 5;
            label11.Text = "会员卡号：";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(11, 340);
            label10.Name = "label10";
            label10.Size = new Size(95, 24);
            label10.TabIndex = 4;
            label10.Text = "订单备注：";
            // 
            // btn_Remove
            // 
            btn_Remove.Location = new Point(287, 298);
            btn_Remove.Name = "btn_Remove";
            btn_Remove.Size = new Size(94, 29);
            btn_Remove.TabIndex = 3;
            btn_Remove.Text = "移除";
            btn_Remove.UseVisualStyleBackColor = true;
            btn_Remove.Click += btn_Remove_Click;
            // 
            // btn_Decrease1
            // 
            btn_Decrease1.Location = new Point(149, 298);
            btn_Decrease1.Name = "btn_Decrease1";
            btn_Decrease1.Size = new Size(94, 29);
            btn_Decrease1.TabIndex = 2;
            btn_Decrease1.Text = "减一份";
            btn_Decrease1.UseVisualStyleBackColor = true;
            btn_Decrease1.Click += btn_Decrease1_Click;
            // 
            // btn_Increase1
            // 
            btn_Increase1.Location = new Point(11, 298);
            btn_Increase1.Name = "btn_Increase1";
            btn_Increase1.Size = new Size(94, 29);
            btn_Increase1.TabIndex = 1;
            btn_Increase1.Text = "加一份";
            btn_Increase1.UseVisualStyleBackColor = true;
            btn_Increase1.Click += btn_Increase1_Click;
            // 
            // lv_OrderInfo
            // 
            lv_OrderInfo.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader6, columnHeader4, columnHeader5 });
            lv_OrderInfo.FullRowSelect = true;
            lv_OrderInfo.GridLines = true;
            lv_OrderInfo.Location = new Point(11, 28);
            lv_OrderInfo.MultiSelect = false;
            lv_OrderInfo.Name = "lv_OrderInfo";
            lv_OrderInfo.Size = new Size(370, 264);
            lv_OrderInfo.TabIndex = 0;
            lv_OrderInfo.UseCompatibleStateImageBehavior = false;
            lv_OrderInfo.View = View.Details;
            lv_OrderInfo.SelectedIndexChanged += lv_OrderInfo_SelectedIndexChanged;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "饮品编号";
            columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "饮品名称";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 80;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "规格";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "单价";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 50;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "数量";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 50;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "备注";
            columnHeader5.Width = 80;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 472);
            label3.Name = "label3";
            label3.Size = new Size(95, 24);
            label3.TabIndex = 21;
            label3.Text = "折扣金额：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font(".萍方-简", 18F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(440, 9);
            label1.Name = "label1";
            label1.Size = new Size(138, 42);
            label1.TabIndex = 2;
            label1.Text = "点餐收银";
            // 
            // Frm_Order
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1019, 678);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Frm_Order";
            Text = "点餐收银";
            Load += Frm_Order_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_Quantity).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_DiscountRate).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private ListView lv_TeaInfo;
        private ListView lv_OrderInfo;
        private ImageList imageList1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Panel panel1;
        private RadioButton rb_Large;
        private RadioButton rb_Medium;
        private RadioButton rb_Small;
        private Label lbl_TeaName;
        private Label label2;
        private PictureBox pictureBox1;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Label lbl_Price_Large;
        private Label lbl_Price_Medium;
        private Label lbl_Price_Small;
        private Label label4;
        private TextBox txt_Remark1;
        private Label label9;
        private Label label8;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Button btn_Remove;
        private Button btn_Decrease1;
        private Button btn_Increase1;
        private Label label14;
        private Button btn_Cancel;
        private Button btn_Pay;
        private Panel panel2;
        private RadioButton rb_Payway4;
        private RadioButton rb_Payway3;
        private RadioButton rb_Payway2;
        private RadioButton rb_Payway1;
        private Label label15;
        private TextBox txt_DueMoney;
        private TextBox txt_MemberNumber;
        private TextBox txt_Remark2;
        private TextBox txt_PaidUpMoney;
        private DomainUpDown domainUpDown2;
        private NumericUpDown txt_Quantity;
        private NumericUpDown txt_DiscountRate;
        private Button btn_AddOrder;
        private ColumnHeader columnHeader6;
        private TextBox txt_DiscountMoney;
        private Label label3;
    }
}