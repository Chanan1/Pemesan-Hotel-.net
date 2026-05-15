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

namespace AplikasiPemesananHotel.View
{
    public partial class CariHotel : Form
    {
        private List<Hotel> listOfCariHotel = new List<Hotel>();
        private HotelController _controller;

        public CariHotel()
        {
            InitializeComponent();
            _controller = new HotelController();
            InisialisasiListview();
            LoadDataHotel();

        }

        private void InisialisasiListview()
        {
            lvwCariHotel.View = System.Windows.Forms.View.Details;
            lvwCariHotel.FullRowSelect = true;
            lvwCariHotel.GridLines = true;

            lvwCariHotel.Columns.Add("No.", 35, HorizontalAlignment.Center);
            lvwCariHotel.Columns.Add("Hotel ID", 120, HorizontalAlignment.Center);
            lvwCariHotel.Columns.Add("User ID", 120, HorizontalAlignment.Center);
            lvwCariHotel.Columns.Add("Kota", 200, HorizontalAlignment.Center);
            lvwCariHotel.Columns.Add("Nama Hotel", 210, HorizontalAlignment.Center);
            lvwCariHotel.Columns.Add("Rating", 90, HorizontalAlignment.Center);
        }

        private void LoadDataHotel()
        {
            // kosongkan listview
            lvwCariHotel.Items.Clear();

            // panggil method ReadAll dan tampung datanya ke dalam collection
            listOfCariHotel = _controller.ReadAll();

            // ekstrak onjek hotel dari collection
            // ekstrak objek hotel dari collection
            foreach (var hotel in listOfCariHotel)
            {
                var NoUrut = lvwCariHotel.Items.Count + 1;

                var item = new ListViewItem(NoUrut.ToString());
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.HotelID.ToString()));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.UserID.ToString()));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.Kota));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.NamaHotel));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.Rating.ToString()));

                // tampilkan data hotel ke ListView
                lvwCariHotel.Items.Add(item);
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public int HotelID { get; set; }
        public string Kota { get; set; }
        public string NamaHotel { get; set; }
        public int Rating { get; set; }
        public int UserID { get; set; }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            try
            {
                // Mendapatkan data dari form
                int hotelID = int.Parse(textBoxHotelID.Text);
                int userID = int.Parse(textBoxUserID.Text);
                string kota = (textBoxKota.Text);
                string Namahotel = (textBoxNamaHOtel.Text);
                int rating = int.Parse(textBoxRating.Text);




                // Membuat objek Booking
                Hotel carihotel = new Hotel
                {
                    HotelID = hotelID,
                    UserID = userID,
                    Kota = kota,
                    NamaHotel = Namahotel,
                    Rating = rating

                };

                // Menyimpan data ke dalam database menggunakan BookingController
                int result = _controller.Create(carihotel);

                if (result > 0)
                {
                    MessageBox.Show("Booking berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Memperbarui tampilan listview
                    LoadDataHotel();
                }
                else
                {
                    MessageBox.Show("Booking gagal disimpan.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCari_Click(object sender, EventArgs e)
        {
            lvwCariHotel.Items.Clear();
            string NamaHotel = txtNamaHotel.Text;
            listOfCariHotel = _controller.ReadByNamaHotel(NamaHotel);
            foreach (var hotel in listOfCariHotel)
            {
                var NoUrut = lvwCariHotel.Items.Count + 1;

                var item = new ListViewItem(NoUrut.ToString());
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.HotelID.ToString()));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.UserID.ToString()));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.Kota));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.NamaHotel));
                item.SubItems.Add(new ListViewItem.ListViewSubItem(item, hotel.Rating.ToString()));

                // tampilkan data hotel ke ListView
                lvwCariHotel.Items.Add(item);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (lvwCariHotel.SelectedItems.Count > 0)
            {
                var konfirmasi = MessageBox.Show("Apakah Data Hotel ingin dihapus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (konfirmasi == DialogResult.Yes)
                {
                    // ambil objek hotel yang mau dihapus dari collection
                    Hotel hotel = listOfCariHotel[lvwCariHotel.SelectedIndices[0]];

                    // panggil operasi CRUD
                    var result = _controller.Delete(hotel);
                    if (result > 0) LoadDataHotel();
                }
            }
            else // data belum dipilih
            {
                MessageBox.Show("Data Hotel belum dipilih !!!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
