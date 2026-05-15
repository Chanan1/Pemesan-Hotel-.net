namespace AplikasiPemesananHotel.View
{
    partial class BookingHotel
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
            groupBox1 = new GroupBox();
            txtBoxTotal = new TextBox();
            label2 = new Label();
            label5 = new Label();
            dateTimePickerCheckOut = new DateTimePicker();
            label4 = new Label();
            dateTimePickerCheckIn = new DateTimePicker();
            txtBoxKamarID = new TextBox();
            label3 = new Label();
            buttonBooking = new Button();
            txtBoxUserID = new TextBox();
            label1 = new Label();
            txtBoxBookingID = new TextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(1256, 0);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(75, 27);
            textBoxNama.TabIndex = 28;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_user_30;
            pictureBox1.Location = new Point(1228, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 27);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.Indigo;
            label7.Location = new Point(881, 438);
            label7.Name = "label7";
            label7.Size = new Size(187, 18);
            label7.TabIndex = 26;
            label7.Text = "Powered By Kelompok 6";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.Indigo;
            label6.Location = new Point(816, 401);
            label6.Name = "label6";
            label6.Size = new Size(322, 37);
            label6.TabIndex = 25;
            label6.Text = "Amikom Haven Hotel";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.logo_amikom_full_color;
            pictureBox4.Location = new Point(827, 114);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(306, 284);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 24;
            pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(-3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(651, 626);
            panel1.TabIndex = 29;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(txtBoxBookingID);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtBoxTotal);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dateTimePickerCheckOut);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dateTimePickerCheckIn);
            groupBox1.Controls.Add(txtBoxKamarID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonBooking);
            groupBox1.Controls.Add(txtBoxUserID);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(69, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(513, 562);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Booking Hotel!";
            // 
            // txtBoxTotal
            // 
            txtBoxTotal.Location = new Point(63, 452);
            txtBoxTotal.Name = "txtBoxTotal";
            txtBoxTotal.Size = new Size(376, 26);
            txtBoxTotal.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(63, 415);
            label2.Name = "label2";
            label2.Size = new Size(157, 19);
            label2.TabIndex = 11;
            label2.Text = "Total Pembayaran";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(63, 322);
            label5.Name = "label5";
            label5.Size = new Size(97, 19);
            label5.TabIndex = 10;
            label5.Text = "Check Out";
            // 
            // dateTimePickerCheckOut
            // 
            dateTimePickerCheckOut.Location = new Point(63, 354);
            dateTimePickerCheckOut.Name = "dateTimePickerCheckOut";
            dateTimePickerCheckOut.Size = new Size(376, 26);
            dateTimePickerCheckOut.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(63, 245);
            label4.Name = "label4";
            label4.Size = new Size(84, 19);
            label4.TabIndex = 8;
            label4.Text = "Check In";
            // 
            // dateTimePickerCheckIn
            // 
            dateTimePickerCheckIn.Location = new Point(63, 277);
            dateTimePickerCheckIn.Name = "dateTimePickerCheckIn";
            dateTimePickerCheckIn.Size = new Size(376, 26);
            dateTimePickerCheckIn.TabIndex = 7;
            // 
            // txtBoxKamarID
            // 
            txtBoxKamarID.Location = new Point(63, 205);
            txtBoxKamarID.Name = "txtBoxKamarID";
            txtBoxKamarID.Size = new Size(376, 26);
            txtBoxKamarID.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(63, 178);
            label3.Name = "label3";
            label3.Size = new Size(85, 19);
            label3.TabIndex = 5;
            label3.Text = "Kamar ID";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonBooking
            // 
            buttonBooking.BackColor = Color.Indigo;
            buttonBooking.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            buttonBooking.ForeColor = Color.White;
            buttonBooking.Location = new Point(63, 499);
            buttonBooking.Name = "buttonBooking";
            buttonBooking.Size = new Size(376, 54);
            buttonBooking.TabIndex = 2;
            buttonBooking.Text = "Booking";
            buttonBooking.UseVisualStyleBackColor = false;
            buttonBooking.Click += buttonBooking_Click;
            // 
            // txtBoxUserID
            // 
            txtBoxUserID.Location = new Point(63, 144);
            txtBoxUserID.Name = "txtBoxUserID";
            txtBoxUserID.Size = new Size(376, 26);
            txtBoxUserID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(63, 117);
            label1.Name = "label1";
            label1.Size = new Size(65, 19);
            label1.TabIndex = 0;
            label1.Text = "User ID";
            // 
            // txtBoxBookingID
            // 
            txtBoxBookingID.Location = new Point(63, 75);
            txtBoxBookingID.Name = "txtBoxBookingID";
            txtBoxBookingID.Size = new Size(376, 26);
            txtBoxBookingID.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(63, 48);
            label8.Name = "label8";
            label8.Size = new Size(98, 19);
            label8.TabIndex = 13;
            label8.Text = "Booking ID";
            // 
            // BookingHotel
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
            Name = "BookingHotel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BookingHotel";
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
        private TextBox txtBoxTotal;
        private Label label2;
        private Label label5;
        private DateTimePicker dateTimePickerCheckOut;
        private Label label4;
        private DateTimePicker dateTimePickerCheckIn;
        private TextBox txtBoxKamarID;
        private Label label3;
        private Button buttonBooking;
        private TextBox txtBoxUserID;
        private Label label1;
        private TextBox txtBoxBookingID;
        private Label label8;
    }
}