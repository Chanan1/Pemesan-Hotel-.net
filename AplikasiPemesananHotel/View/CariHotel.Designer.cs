namespace AplikasiPemesananHotel.View
{
    partial class CariHotel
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
            panel1 = new Panel();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBoxUserID = new TextBox();
            dataGridView1 = new DataGridView();
            buttonTambah = new Button();
            buttonDelete = new Button();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            textBoxKota = new TextBox();
            label5 = new Label();
            txtNamaHotel = new TextBox();
            label6 = new Label();
            textBoxNamaHOtel = new TextBox();
            label7 = new Label();
            textBoxRating = new TextBox();
            label8 = new Label();
            buttonCari = new Button();
            textBoxHotelID = new TextBox();
            label9 = new Label();
            lvwCariHotel = new ListView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Indigo;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(-5, 62);
            panel1.Name = "panel1";
            panel1.Size = new Size(1337, 64);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(132, 24);
            label4.Name = "label4";
            label4.Size = new Size(20, 22);
            label4.TabIndex = 7;
            label4.Text = "?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(31, 24);
            label2.Name = "label2";
            label2.Size = new Size(105, 22);
            label2.TabIndex = 6;
            label2.Text = "Welcome :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 186);
            label1.Name = "label1";
            label1.Size = new Size(71, 22);
            label1.TabIndex = 1;
            label1.Text = "User ID";
            // 
            // textBoxUserID
            // 
            textBoxUserID.Location = new Point(165, 186);
            textBoxUserID.Name = "textBoxUserID";
            textBoxUserID.Size = new Size(310, 27);
            textBoxUserID.TabIndex = 2;
            textBoxUserID.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(518, 219);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(778, 349);
            dataGridView1.TabIndex = 3;
            // 
            // buttonTambah
            // 
            buttonTambah.BackColor = Color.Indigo;
            buttonTambah.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            buttonTambah.ForeColor = Color.White;
            buttonTambah.Location = new Point(27, 567);
            buttonTambah.Name = "buttonTambah";
            buttonTambah.Size = new Size(135, 51);
            buttonTambah.TabIndex = 4;
            buttonTambah.Text = "Tambah";
            buttonTambah.UseVisualStyleBackColor = false;
            buttonTambah.Click += buttonTambah_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.Red;
            buttonDelete.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Location = new Point(192, 567);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(135, 51);
            buttonDelete.TabIndex = 5;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Indigo;
            label3.Location = new Point(1223, 23);
            label3.Name = "label3";
            label3.Size = new Size(73, 22);
            label3.TabIndex = 7;
            label3.Text = "LogOut";
            label3.Click += label3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_account_100;
            pictureBox1.Location = new Point(1127, -8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(90, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // textBoxKota
            // 
            textBoxKota.Location = new Point(165, 231);
            textBoxKota.Name = "textBoxKota";
            textBoxKota.Size = new Size(310, 27);
            textBoxKota.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(12, 231);
            label5.Name = "label5";
            label5.Size = new Size(50, 22);
            label5.TabIndex = 9;
            label5.Text = "Kota";
            // 
            // txtNamaHotel
            // 
            txtNamaHotel.Location = new Point(701, 146);
            txtNamaHotel.Name = "txtNamaHotel";
            txtNamaHotel.Size = new Size(310, 27);
            txtNamaHotel.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(548, 146);
            label6.Name = "label6";
            label6.Size = new Size(154, 22);
            label6.TabIndex = 11;
            label6.Text = "Cari Nama hotel";
            // 
            // textBoxNamaHOtel
            // 
            textBoxNamaHOtel.Location = new Point(165, 279);
            textBoxNamaHOtel.Name = "textBoxNamaHOtel";
            textBoxNamaHOtel.Size = new Size(310, 27);
            textBoxNamaHOtel.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(12, 279);
            label7.Name = "label7";
            label7.Size = new Size(113, 22);
            label7.TabIndex = 13;
            label7.Text = "Nama hotel";
            // 
            // textBoxRating
            // 
            textBoxRating.Location = new Point(165, 327);
            textBoxRating.Name = "textBoxRating";
            textBoxRating.Size = new Size(310, 27);
            textBoxRating.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(12, 327);
            label8.Name = "label8";
            label8.Size = new Size(64, 22);
            label8.TabIndex = 15;
            label8.Text = "Rating";
            // 
            // buttonCari
            // 
            buttonCari.BackColor = Color.Red;
            buttonCari.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            buttonCari.ForeColor = Color.White;
            buttonCari.Location = new Point(1017, 133);
            buttonCari.Name = "buttonCari";
            buttonCari.Size = new Size(135, 51);
            buttonCari.TabIndex = 17;
            buttonCari.Text = "Cari";
            buttonCari.UseVisualStyleBackColor = false;
            buttonCari.Click += buttonCari_Click;
            // 
            // textBoxHotelID
            // 
            textBoxHotelID.Location = new Point(165, 146);
            textBoxHotelID.Name = "textBoxHotelID";
            textBoxHotelID.Size = new Size(310, 27);
            textBoxHotelID.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(12, 146);
            label9.Name = "label9";
            label9.Size = new Size(78, 22);
            label9.TabIndex = 18;
            label9.Text = "Hotel ID";
            // 
            // lvwCariHotel
            // 
            lvwCariHotel.Location = new Point(518, 219);
            lvwCariHotel.Name = "lvwCariHotel";
            lvwCariHotel.Size = new Size(778, 349);
            lvwCariHotel.TabIndex = 20;
            lvwCariHotel.UseCompatibleStateImageBehavior = false;
            // 
            // CariHotel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1330, 626);
            Controls.Add(lvwCariHotel);
            Controls.Add(textBoxHotelID);
            Controls.Add(label9);
            Controls.Add(buttonCari);
            Controls.Add(textBoxRating);
            Controls.Add(label8);
            Controls.Add(textBoxNamaHOtel);
            Controls.Add(label7);
            Controls.Add(txtNamaHotel);
            Controls.Add(label6);
            Controls.Add(textBoxKota);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(buttonDelete);
            Controls.Add(buttonTambah);
            Controls.Add(dataGridView1);
            Controls.Add(textBoxUserID);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CariHotel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CariHotel";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBoxUserID;
        private DataGridView dataGridView1;
        private Label label4;
        private Label label2;
        private Button buttonTambah;
        private Button buttonDelete;
        private Label label3;
        private PictureBox pictureBox1;
        private TextBox textBoxKota;
        private Label label5;
        private TextBox txtNamaHotel;
        private Label label6;
        private TextBox textBoxNamaHOtel;
        private Label label7;
        private TextBox textBoxRating;
        private Label label8;
        private Button buttonCari;
        private TextBox textBoxHotelID;
        private Label label9;
        private ListView lvwCariHotel;
    }
}