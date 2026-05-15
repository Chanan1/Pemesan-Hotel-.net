using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AplikasiPemesananHotel.Controller;
using AplikasiPemesananHotel.Model.Entity;
using AplikasiPemesananHotel.View;
using System.Data.SQLite;




namespace AplikasiPemesananHotel.View
{
    public partial class FormSignUp : Form
    {
        public delegate void CreateUpdateEventHandler(User user);
        public event CreateUpdateEventHandler OnCreate;
        private UserController controller;
        private bool isNewData = true;
        private User user;
        private string JenisKelamin = "";
        public FormSignUp(string title, UserController controller)
: this()
        {
            // ganti text/judul form
            this.Text = title;
            this.controller = controller;
        }
        public FormSignUp(string title, User obj, UserController
       controller)
        : this()
        {
            // ganti text/judul form
            this.Text = title;
            this.controller = controller;
            isNewData = false; // set status edit data
            user = obj; // set objek mhs yang akan diedit
            // untuk edit data, tampilkan data lama
            textBoxUserID.Text = user.UserID.ToString();
            textBoxUsername.Text = user.Nama;
            textBoxEmail.Text = user.Email;
            textBoxNoTelepon.Text = user.No_Telepon;
            textBoxAlamat.Text = user.Alamat;
            dateTimePickerTanggalLahir.Text = user.Tanggal_Lahir;
            if (radioButtonLaki.Checked)
                JenisKelamin = "L";
            if (radioButtonPerempuan.Checked)
                JenisKelamin = "P";
            bool free = JenisKelamin == "";
            JenisKelamin = user.Jenis_Kelamin;



        }

        private int UserID { get; set; }
        public FormSignUp()
        {
            InitializeComponent();
            controller = new UserController();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasi untuk memastikan textBoxUserID.Text adalah angka
                if (int.TryParse(textBoxUserID.Text, out int userID))
                {
                    // Validasi untuk memastikan salah satu radioButtonLaki atau radioButtonPerempuan terpilih
                    if (radioButtonLaki.Checked || radioButtonPerempuan.Checked)
                    {
                        // Ambil nilai jenis kelamin
                        string jenisKelamin = radioButtonLaki.Checked ? "L" : "P";

                        // Buat instance baru dari kelas User dan isi propertinya
                        User user = new User
                        {
                            UserID = userID,
                            Nama = textBoxUsername.Text,
                            Email = textBoxEmail.Text,
                            Password = textBoxPassword.Text,
                            Tanggal_Lahir = dateTimePickerTanggalLahir.Value.ToString("yyyy-MM-dd"), // Sesuaikan format tanggal
                            Jenis_Kelamin = jenisKelamin, // Gunakan nilai jenis kelamin yang sudah diambil
                            No_Telepon = textBoxNoTelepon.Text,
                            Alamat = textBoxAlamat.Text
                        };

                        // Periksa apakah controller tidak null
                        if (controller != null)
                        {
                            // Panggil operasi CRUD (asumsi Create adalah metode di controller Anda)
                            int result = controller.Create(user);

                            if (result > 0)
                            {
                                MessageBox.Show("Pendaftaran berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Setelah pendaftaran berhasil, buat instance FormLogin
                                FormLogin formLogin = new FormLogin();

                                // Tampilkan Form Login
                                formLogin.Show();

                                // Tutup FormSignUp
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Pendaftaran gagal.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                            // Bersihkan isian formulir
                            Clear();

                            // Fokuskan pada kotak teks username
                            textBoxUsername.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Pilih jenis kelamin.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("UserID harus berupa angka.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Clear()
        {
            textBoxUserID.Clear();
            textBoxEmail.Clear();
            textBoxUsername.Clear();
            textBoxNoTelepon.Clear();
            textBoxAlamat.Clear();
            dateTimePickerTanggalLahir.Value = DateTime.Now;
            radioButtonLaki.Checked = false;
            radioButtonPerempuan.Checked = false;
        }
    }
}
