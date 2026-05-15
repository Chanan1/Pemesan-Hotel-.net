using System;
using System.Windows.Forms;
using AplikasiPemesananHotel.Controller;
using AplikasiPemesananHotel.Model.Entity;

namespace AplikasiPemesananHotel.View
{
    public partial class BookingHotel : Form
    {
        private BookingController _controller;

        public BookingHotel()
        {
            InitializeComponent();
            _controller = new BookingController();
        }

        private void buttonBooking_Click(object sender, EventArgs e)
        {
            try
            {
                // Mendapatkan data dari form
                int bookingID = int.Parse(txtBoxBookingID.Text);
                int userID = int.Parse(txtBoxUserID.Text);
                int kamarID = int.Parse(txtBoxKamarID.Text);
                string checkIn = dateTimePickerCheckIn.Value.ToString("yyyy-MM-dd");
                string checkOut = dateTimePickerCheckOut.Value.ToString("yyyy-MM-dd");
                int total = int.Parse(txtBoxTotal.Text);

                // Membuat objek Booking
                Booking booking = new Booking
                {
                    BookingID = bookingID,
                    UserID = userID,
                    KamarID = kamarID,
                    CheckIn = checkIn,
                    CheckOut = checkOut,
                    Total = total
                };

                // Menyimpan data ke dalam database menggunakan BookingController
                int result = _controller.Create(booking);

                if (result > 0)
                {
                    MessageBox.Show("Booking berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Dashboard frmdashboard = new Dashboard();

                    // Tampilkan Form Login
                    frmdashboard.Show();

                    // Tutup FormSignUp
                    this.Close();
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
    }
}
