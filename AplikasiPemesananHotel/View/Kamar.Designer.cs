namespace AplikasiPemesananHotel.View
{
    partial class Kamar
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
            textBoxNama = new TextBox();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            pictureBox4 = new PictureBox();
            panel1 = new Panel();
            buttonBooking = new Button();
            label4 = new Label();
            label2 = new Label();
            txtHarga = new TextBox();
            groupBox1 = new GroupBox();
            txtRanjang = new TextBox();
            label1 = new Label();
            txtKapasitas = new TextBox();
            txtTipeKamar = new TextBox();
            label3 = new Label();
            txtHotelID = new TextBox();
            label5 = new Label();
            txtKamarID = new TextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(1255, -3);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(75, 27);
            textBoxNama.TabIndex = 33;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_user_30;
            pictureBox1.Location = new Point(1227, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 27);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 32;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(880, 435);
            label7.Name = "label7";
            label7.Size = new Size(187, 18);
            label7.TabIndex = 31;
            label7.Text = "Powered By Kelompok 6";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(815, 398);
            label6.Name = "label6";
            label6.Size = new Size(322, 37);
            label6.TabIndex = 30;
            label6.Text = "Amikom Haven Hotel";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.logo_amikom_full_color;
            pictureBox4.Location = new Point(826, 111);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(306, 284);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 29;
            pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(0, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(621, 631);
            panel1.TabIndex = 34;
            // 
            // buttonBooking
            // 
            buttonBooking.BackColor = Color.Indigo;
            buttonBooking.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonBooking.ForeColor = Color.White;
            buttonBooking.Location = new Point(63, 497);
            buttonBooking.Name = "buttonBooking";
            buttonBooking.Size = new Size(376, 54);
            buttonBooking.TabIndex = 2;
            buttonBooking.Text = "Tambah";
            buttonBooking.UseVisualStyleBackColor = false;
            buttonBooking.Click += buttonBooking_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(63, 357);
            label4.Name = "label4";
            label4.Size = new Size(88, 19);
            label4.TabIndex = 8;
            label4.Text = "Kapasitas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(63, 428);
            label2.Name = "label2";
            label2.Size = new Size(59, 19);
            label2.TabIndex = 11;
            label2.Text = "Harga";
            // 
            // txtHarga
            // 
            txtHarga.Location = new Point(63, 459);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(376, 26);
            txtHarga.TabIndex = 12;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtKamarID);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtHotelID);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTipeKamar);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtKapasitas);
            groupBox1.Controls.Add(txtRanjang);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtHarga);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(buttonBooking);
            groupBox1.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(54, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(513, 602);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cari Kamar!";
            // 
            // txtRanjang
            // 
            txtRanjang.Location = new Point(63, 308);
            txtRanjang.Name = "txtRanjang";
            txtRanjang.Size = new Size(376, 26);
            txtRanjang.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(63, 277);
            label1.Name = "label1";
            label1.Size = new Size(149, 19);
            label1.TabIndex = 13;
            label1.Text = "Tipe Tempat Tidur";
            // 
            // txtKapasitas
            // 
            txtKapasitas.Location = new Point(63, 390);
            txtKapasitas.Name = "txtKapasitas";
            txtKapasitas.Size = new Size(376, 26);
            txtKapasitas.TabIndex = 15;
            // 
            // txtTipeKamar
            // 
            txtTipeKamar.Location = new Point(63, 234);
            txtTipeKamar.Name = "txtTipeKamar";
            txtTipeKamar.Size = new Size(376, 26);
            txtTipeKamar.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(63, 203);
            label3.Name = "label3";
            label3.Size = new Size(101, 19);
            label3.TabIndex = 16;
            label3.Text = "Tipe Kamar";
            // 
            // txtHotelID
            // 
            txtHotelID.Location = new Point(63, 165);
            txtHotelID.Name = "txtHotelID";
            txtHotelID.Size = new Size(376, 26);
            txtHotelID.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(63, 134);
            label5.Name = "label5";
            label5.Size = new Size(73, 19);
            label5.TabIndex = 18;
            label5.Text = "Hotel ID";
            // 
            // txtKamarID
            // 
            txtKamarID.Location = new Point(63, 96);
            txtKamarID.Name = "txtKamarID";
            txtKamarID.Size = new Size(376, 26);
            txtKamarID.TabIndex = 21;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(63, 65);
            label8.Name = "label8";
            label8.Size = new Size(85, 19);
            label8.TabIndex = 20;
            label8.Text = "Kamar ID";
            // 
            // Kamar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1330, 626);
            Controls.Add(panel1);
            Controls.Add(textBoxNama);
            Controls.Add(pictureBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(pictureBox4);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Kamar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kamar";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNama;
        private PictureBox pictureBox1;
        private Label label7;
        private Label label6;
        private PictureBox pictureBox4;
        private Panel panel1;
        private GroupBox groupBox1;
        private TextBox txtKamarID;
        private Label label8;
        private TextBox txtHotelID;
        private Label label5;
        private TextBox txtTipeKamar;
        private Label label3;
        private TextBox txtKapasitas;
        private TextBox txtRanjang;
        private Label label1;
        private TextBox txtHarga;
        private Label label2;
        private Label label4;
        private Button buttonBooking;
    }
}