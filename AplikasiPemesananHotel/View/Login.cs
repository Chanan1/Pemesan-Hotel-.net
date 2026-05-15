
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using AplikasiPemesananHotel.Controller;
using AplikasiPemesananHotel.Model.Entity;
using AplikasiPemesananHotel.View;
using System.Data.SQLite;

namespace AplikasiPemesananHotel
{
    public partial class FormLogin : Form
    {
        public delegate void CreateUpdateEventHandler(Model.Entity.User user);
        // deklarasi event ketika terjadi proses input data baru
        public event CreateUpdateEventHandler OnCreate;
        private UserController controller;
        // deklarasi field untuk menyimpan status entry data (input baru atau update)
        private bool isNewData = true;
        // deklarasi field untuk meyimpan objek mahasiswa
        private Model.Entity.User usr;

        public FormLogin(string title, UserController controller)
: this()
        {
            // ganti text/judul form
            this.Text = title;
            this.controller = controller;
        }

        public FormLogin(string title, Model.Entity.User obj, UserController
        controller)
         : this()
        {
            // ganti text/judul form
            this.Text = title;
            this.controller = controller;
            isNewData = false; // set status edit data
            usr = obj; // set objek mhs yang akan diedit
            // untuk edit data, tampilkan data lama
            textBoxUsername.Text = usr.Nama;
            textBoxPassword.Text = usr.Password;

        }
        public FormLogin()
        {
            InitializeComponent();
            controller = new UserController();

        }
        public string Nama { get; set; }
        public string Password { get; set; }
        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void pictureBoxClose_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxClose, "Close");

        }

        private void pictureBoxShow_Click(object sender, EventArgs e)
        {
            pictureBoxShow.Hide();
            textBoxPassword.UseSystemPasswordChar = false;
            pictureBoxHide.Show();
        }

        private void pictureBoxHide_Click(object sender, EventArgs e)
        {
            pictureBoxHide.Hide();
            textBoxPassword.UseSystemPasswordChar = true;
            pictureBoxShow.Show();
        }

        private void pictureBoxHide_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxHide, "Hide Password");

        }

        private void pictureBoxShow_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pictureBoxShow, "Show Password");

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }


        private void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string nama = textBoxUsername.Text;
                string password = textBoxPassword.Text;

                AplikasiPemesananHotel.Model.Entity.User user = new AplikasiPemesananHotel.Model.Entity.User
                {
                    Nama = nama,
                    Password = password
                };

                // Assuming you have a UserController instance assigned to "controller"
                if (controller != null)
                {
                    int result = controller.CheckLogin(user);

                    if (result == 0)
                    {
                        // If login is successful, open the Dashboard form
                        Dashboard frmdashboard = new Dashboard();
                        frmdashboard.Show();

                        // Close the current login form
                        this.Close();
                        textBoxUsername.Clear();
                        textBoxPassword.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Nama dan password salah !!!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            FormSignUp signup = new FormSignUp();
            signup.Show();
        }
    }
}
