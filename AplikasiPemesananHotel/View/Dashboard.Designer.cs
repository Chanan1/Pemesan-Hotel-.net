namespace AplikasiPemesananHotel.View
{
    partial class Dashboard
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
            label7 = new Label();
            label6 = new Label();
            pictureBox4 = new PictureBox();
            panel1 = new Panel();
            buttonKeluar = new Button();
            buttonCariKamar = new Button();
            buttonCariHotel = new Button();
            buttonBookingHotel = new Button();
            label5 = new Label();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            textBoxNama = new TextBox();
            labelDateTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(862, 438);
            label7.Name = "label7";
            label7.Size = new Size(187, 18);
            label7.TabIndex = 20;
            label7.Text = "Powered By Kelompok 6";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(797, 401);
            label6.Name = "label6";
            label6.Size = new Size(322, 37);
            label6.TabIndex = 19;
            label6.Text = "Amikom Haven Hotel";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.logo_amikom_full_color;
            pictureBox4.Location = new Point(808, 114);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(306, 284);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 18;
            pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(buttonKeluar);
            panel1.Controls.Add(buttonCariKamar);
            panel1.Controls.Add(buttonCariHotel);
            panel1.Controls.Add(buttonBookingHotel);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox3);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(608, 580);
            panel1.TabIndex = 21;
            // 
            // buttonKeluar
            // 
            buttonKeluar.BackColor = Color.Red;
            buttonKeluar.FlatStyle = FlatStyle.Flat;
            buttonKeluar.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonKeluar.ForeColor = Color.White;
            buttonKeluar.Location = new Point(145, 438);
            buttonKeluar.Name = "buttonKeluar";
            buttonKeluar.Size = new Size(302, 59);
            buttonKeluar.TabIndex = 18;
            buttonKeluar.Text = "Keluar";
            buttonKeluar.UseVisualStyleBackColor = false;
            buttonKeluar.Click += buttonKeluar_Click;
            // 
            // buttonCariKamar
            // 
            buttonCariKamar.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            buttonCariKamar.Location = new Point(145, 361);
            buttonCariKamar.Name = "buttonCariKamar";
            buttonCariKamar.Size = new Size(302, 59);
            buttonCariKamar.TabIndex = 17;
            buttonCariKamar.Text = "Cari Kamar";
            buttonCariKamar.UseVisualStyleBackColor = true;
            buttonCariKamar.Click += buttonCariKamar_Click;
            // 
            // buttonCariHotel
            // 
            buttonCariHotel.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            buttonCariHotel.Location = new Point(145, 284);
            buttonCariHotel.Name = "buttonCariHotel";
            buttonCariHotel.Size = new Size(302, 59);
            buttonCariHotel.TabIndex = 16;
            buttonCariHotel.Text = "Cari Hotel";
            buttonCariHotel.UseVisualStyleBackColor = true;
            buttonCariHotel.Click += buttonCariHotel_Click;
            // 
            // buttonBookingHotel
            // 
            buttonBookingHotel.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            buttonBookingHotel.Location = new Point(145, 209);
            buttonBookingHotel.Name = "buttonBookingHotel";
            buttonBookingHotel.Size = new Size(302, 59);
            buttonBookingHotel.TabIndex = 15;
            buttonBookingHotel.Text = "Booking Hotel";
            buttonBookingHotel.UseVisualStyleBackColor = true;
            buttonBookingHotel.Click += buttonBookingHotel_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(244, 114);
            label5.Name = "label5";
            label5.Size = new Size(91, 37);
            label5.TabIndex = 14;
            label5.Text = "Hotel";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(145, 77);
            label4.Name = "label4";
            label4.Size = new Size(310, 37);
            label4.TabIndex = 13;
            label4.Text = "Aplikasi Pemesanan";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.icons8_hotel_50__2_;
            pictureBox3.Location = new Point(222, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(124, 62);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 12;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_user_30;
            pictureBox1.Location = new Point(1209, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 27);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(1237, 0);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(75, 27);
            textBoxNama.TabIndex = 23;
            // 
            // labelDateTime
            // 
            labelDateTime.AutoSize = true;
            labelDateTime.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            labelDateTime.ForeColor = Color.Indigo;
            labelDateTime.Location = new Point(613, 5);
            labelDateTime.Name = "labelDateTime";
            labelDateTime.Size = new Size(20, 22);
            labelDateTime.TabIndex = 24;
            labelDateTime.Text = "?";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1312, 579);
            Controls.Add(labelDateTime);
            Controls.Add(textBoxNama);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(pictureBox4);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private Label label6;
        private PictureBox pictureBox4;
        private Panel panel1;
        private Button buttonKeluar;
        private Button buttonCariKamar;
        private Button buttonCariHotel;
        private Button buttonBookingHotel;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private TextBox textBoxNama;
        private Label labelDateTime;
        private System.Windows.Forms.Timer timer1;
    }
}