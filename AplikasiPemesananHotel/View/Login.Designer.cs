namespace AplikasiPemesananHotel
{
    partial class FormLogin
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
            buttonSignUp = new Button();
            pictureBoxShow = new PictureBox();
            label3 = new Label();
            textBoxPassword = new TextBox();
            label2 = new Label();
            buttonLogin = new Button();
            textBoxUsername = new TextBox();
            label1 = new Label();
            pictureBoxHide = new PictureBox();
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label6 = new Label();
            label7 = new Label();
            pictureBoxClose = new PictureBox();
            toolTip1 = new ToolTip(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxShow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHide).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(buttonSignUp);
            groupBox1.Controls.Add(pictureBoxShow);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxPassword);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(buttonLogin);
            groupBox1.Controls.Add(textBoxUsername);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(pictureBoxHide);
            groupBox1.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(74, 223);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(513, 385);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Login!";
            // 
            // buttonSignUp
            // 
            buttonSignUp.BackColor = Color.Red;
            buttonSignUp.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonSignUp.ForeColor = Color.White;
            buttonSignUp.Location = new Point(266, 276);
            buttonSignUp.Name = "buttonSignUp";
            buttonSignUp.Size = new Size(173, 54);
            buttonSignUp.TabIndex = 9;
            buttonSignUp.Text = "SignUp";
            buttonSignUp.UseVisualStyleBackColor = false;
            buttonSignUp.Click += buttonSignUp_Click;
            // 
            // pictureBoxShow
            // 
            pictureBoxShow.Cursor = Cursors.Hand;
            pictureBoxShow.Image = Properties.Resources.icons8_eye_30;
            pictureBoxShow.Location = new Point(439, 181);
            pictureBoxShow.Name = "pictureBoxShow";
            pictureBoxShow.Size = new Size(28, 27);
            pictureBoxShow.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxShow.TabIndex = 7;
            pictureBoxShow.TabStop = false;
            pictureBoxShow.Click += pictureBoxShow_Click;
            pictureBoxShow.MouseHover += pictureBoxShow_MouseHover;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(67, 222);
            label3.Name = "label3";
            label3.Size = new Size(118, 16);
            label3.TabIndex = 6;
            label3.Text = "Forgot Password?";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(63, 182);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(376, 26);
            textBoxPassword.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(63, 145);
            label2.Name = "label2";
            label2.Size = new Size(87, 19);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // buttonLogin
            // 
            buttonLogin.BackColor = Color.Indigo;
            buttonLogin.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLogin.ForeColor = Color.White;
            buttonLogin.Location = new Point(63, 276);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(184, 54);
            buttonLogin.TabIndex = 2;
            buttonLogin.Text = "LogIn";
            buttonLogin.UseVisualStyleBackColor = false;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(63, 105);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(376, 26);
            textBoxUsername.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(63, 68);
            label1.Name = "label1";
            label1.Size = new Size(91, 19);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // pictureBoxHide
            // 
            pictureBoxHide.Cursor = Cursors.Hand;
            pictureBoxHide.Image = Properties.Resources.icons8_hide_30;
            pictureBoxHide.Location = new Point(440, 182);
            pictureBoxHide.Name = "pictureBoxHide";
            pictureBoxHide.Size = new Size(28, 27);
            pictureBoxHide.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxHide.TabIndex = 8;
            pictureBoxHide.TabStop = false;
            pictureBoxHide.Click += pictureBoxHide_Click;
            pictureBoxHide.MouseHover += pictureBoxHide_MouseHover;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(-3, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(679, 676);
            panel1.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(291, 134);
            label5.Name = "label5";
            label5.Size = new Size(91, 37);
            label5.TabIndex = 11;
            label5.Text = "Hotel";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(192, 97);
            label4.Name = "label4";
            label4.Size = new Size(310, 37);
            label4.TabIndex = 10;
            label4.Text = "Aplikasi Pemesanan";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.icons8_hotel_50__2_;
            pictureBox3.Location = new Point(269, 32);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(124, 62);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.logo_amikom_full_color;
            pictureBox4.Location = new Point(870, 146);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(306, 284);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(859, 433);
            label6.Name = "label6";
            label6.Size = new Size(322, 37);
            label6.TabIndex = 12;
            label6.Text = "Amikom Haven Hotel";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(924, 470);
            label7.Name = "label7";
            label7.Size = new Size(187, 18);
            label7.TabIndex = 13;
            label7.Text = "Powered By Kelompok 6";
            // 
            // pictureBoxClose
            // 
            pictureBoxClose.Cursor = Cursors.Hand;
            pictureBoxClose.Image = Properties.Resources.icons8_close_50;
            pictureBoxClose.Location = new Point(1313, -2);
            pictureBoxClose.Name = "pictureBoxClose";
            pictureBoxClose.Size = new Size(34, 41);
            pictureBoxClose.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxClose.TabIndex = 14;
            pictureBoxClose.TabStop = false;
            pictureBoxClose.Click += pictureBoxClose_Click;
            pictureBoxClose.MouseHover += pictureBoxClose_MouseHover;
            // 
            // toolTip1
            // 
            toolTip1.Popup += toolTip1_Popup;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1348, 673);
            Controls.Add(pictureBoxClose);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(pictureBox4);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Login_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxShow).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHide).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClose).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button buttonLogin;
        private TextBox textBoxUsername;
        private Label label1;
        private PictureBox pictureBoxHide;
        private PictureBox pictureBoxShow;
        private Label label3;
        private TextBox textBoxPassword;
        private Label label2;
        private Button buttonSignUp;
        private Panel panel1;
        private PictureBox pictureBox3;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox4;
        private Label label6;
        private Label label7;
        private PictureBox pictureBoxClose;
        private ToolTip toolTip1;
    }
}