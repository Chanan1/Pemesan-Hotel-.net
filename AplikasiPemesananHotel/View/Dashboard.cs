using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplikasiPemesananHotel.View
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonBookingHotel_Click(object sender, EventArgs e)
        {
            BookingHotel hotel = new BookingHotel();
            hotel.Show();
        }

        private void buttonCariHotel_Click(object sender, EventArgs e)
        {
            CariHotel carihotel = new CariHotel();
            carihotel.Show();
        }

        private void buttonCariKamar_Click(object sender, EventArgs e)
        {
            Kamar cariKamar = new Kamar();
            cariKamar.Show();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            timer1.Start();

        }
    }
}
