using AplikasiPemesananHotel.Controller;
using AplikasiPemesananHotel.Model.Entity; // Pastikan namespace yang benar

namespace AplikasiPemesananHotel.View
{
    public partial class Kamar : Form
    {
        private KamarController _controller;

        public Kamar()
        {
            InitializeComponent();
            _controller = new KamarController();
        }

        private int KamarID { get; set; }
        private string TipeTempatTidur { get; set; }
        private string TipeKamar { get; set; }
        private int Kapasitas { get; set; }
        private int HargaHari { get; set; }
        private int HotelID { get; set; }
        private void buttonBooking_Click(object sender, EventArgs e)
        {
            try
            {
                int kamarID = int.Parse(txtKamarID.Text);
                int hotelID = int.Parse(txtHotelID.Text);
                string tipekamar = txtTipeKamar.Text;
                string tipetempattidur = txtRanjang.Text;
                int kapasitas = int.Parse(txtHarga.Text);
                int hargahari = int.Parse(txtHarga.Text);

                AplikasiPemesananHotel.Model.Entity.Kamar kamar = new AplikasiPemesananHotel.Model.Entity.Kamar
                {
                    KamarID = kamarID,
                    HotelID = hotelID,
                    TipeKamar = tipekamar,
                    TipeTempatTidur = tipetempattidur,
                    Kapasitas = kapasitas,
                    HargaHari = hargahari
                };

                int result = _controller.Create(kamar);

                if (result > 0)
                {
                    MessageBox.Show("Data Kamar berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Dashboard frmdashboard = new Dashboard();

                    // Tampilkan Form Login
                    frmdashboard.Show();

                    // Tutup FormSignUp
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Data Kamar gagal disimpan.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
