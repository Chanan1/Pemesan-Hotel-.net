using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplikasiPemesananHotel.Model.Entity
{
    public class User
    {
        public int UserID { get; set; }
        public string Nama { get; set; }
        public string Password { get; set; }

        public string Tanggal_Lahir { get; set; }
        public string Jenis_Kelamin { get; set; } 
        public string Alamat { get; set; }
        public string No_Telepon { get; set; }
        public string Email { get; set; }
    }
}
