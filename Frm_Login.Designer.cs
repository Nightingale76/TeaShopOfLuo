namespace TeaShopMIS
{
    partial class Frm_Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Login));
            label1 = new Label();
            label2 = new Label();
            txt_username = new TextBox();
            txt_password = new TextBox();
            btn_login = new Button();
            btn_cancel = new Button();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lbl_note = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(305, 94);
            label1.Name = "label1";
            label1.Size = new Size(61, 24);
            label1.TabIndex = 0;
            label1.Text = "账号：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(305, 142);
            label2.Name = "label2";
            label2.Size = new Size(61, 24);
            label2.TabIndex = 1;
            label2.Text = "密码：";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(372, 91);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(125, 31);
            txt_username.TabIndex = 2;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(372, 139);
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(125, 31);
            txt_password.TabIndex = 3;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(293, 254);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(94, 29);
            btn_login.TabIndex = 4;
            btn_login.Text = "登录";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(422, 254);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(94, 29);
            btn_cancel.TabIndex = 5;
            btn_cancel.Text = "取消";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font(".萍方-简", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.Location = new Point(131, 24);
            label3.Name = "label3";
            label3.Size = new Size(269, 39);
            label3.TabIndex = 6;
            label3.Text = "饮品店点餐收银系统";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 78);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 253);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // lbl_note
            // 
            lbl_note.AutoSize = true;
            lbl_note.ForeColor = Color.FromArgb(192, 0, 0);
            lbl_note.Location = new Point(350, 205);
            lbl_note.Name = "lbl_note";
            lbl_note.Size = new Size(0, 24);
            lbl_note.TabIndex = 8;
            // 
            // Frm_Login
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 343);
            Controls.Add(lbl_note);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(btn_cancel);
            Controls.Add(btn_login);
            Controls.Add(txt_password);
            Controls.Add(txt_username);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm_Login";
            Text = "饮品店点餐收银系统";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_username;
        private TextBox txt_password;
        private Button btn_login;
        private Button btn_cancel;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lbl_note;
    }
}
