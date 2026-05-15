# Aplikasi Pemesanan Hotel 🏨

Aplikasi desktop berbasis **Windows Forms (C#)** untuk manajemen pemesanan hotel. Aplikasi ini memungkinkan pengguna untuk melakukan registrasi, mencari hotel yang tersedia, melihat detail kamar, dan melakukan pemesanan (booking) kamar secara langsung.

Proyek ini dibangun sebagai **Final Project Program Lanjut (Semester 3)** dengan menerapkan konsep arsitektur **MVC (Model-View-Controller)** dan **Repository Pattern**.

---

## 🚀 Fitur Utama

- **Sistem Autentikasi**: Pengguna dapat melakukan Sign Up (registrasi akun baru) dan Login.
- **Pencarian Hotel**: Menampilkan daftar hotel yang tersedia beserta detail lokasi dan alamatnya.
- **Katalog Kamar**: Memilih hotel akan menampilkan daftar kamar beserta tipe dan harga per malam.
- **Booking Kamar**: Pengguna dapat memilih tanggal check-in dan check-out untuk melakukan pemesanan kamar hotel secara real-time.
- **Dashboard Intuitif**: Antarmuka utama yang mudah dinavigasi oleh pengguna.

---

## 🛠️ Teknologi yang Digunakan

Aplikasi ini dikembangkan menggunakan *tech stack* ekosistem .NET:

- **Bahasa Pemrograman**: C#
- **Framework**: .NET 7.0 Windows
- **UI Framework**: Windows Forms (WinForms)
- **Database**: SQLite (`System.Data.SQLite.Core`) - *Local file-based database*
- **IDE**: Visual Studio
- **Architecture Pattern**: MVC + Repository Pattern

---

## 🏗️ Arsitektur Proyek

Proyek ini dipisahkan menjadi beberapa *layer* untuk memastikan kode lebih modular, mudah dipelihara, dan dapat di-*scale* dengan baik:

1. **View (Presentation Layer)**: Kumpulan form antarmuka (UI) interaktif.
2. **Controller (Business Logic Layer)**: Jembatan penghubung antara View dan Model/Repository, memproses logika aplikasi.
3. **Model / Entity (Domain Layer)**: Merepresentasikan objek data yang dipetakan dari tabel Database (User, Hotel, Kamar, Booking).
4. **Repository (Data Access Layer)**: Kelas khusus untuk menangani operasi CRUD (Create, Read, Update, Delete) langsung ke SQLite.

```mermaid
flowchart TD
    subgraph Presentation Layer [View]
        V_Login[Login / SignUp Form]
        V_Dash[Dashboard]
        V_Hotel[Cari Hotel]
        V_Kamar[Pilih Kamar]
        V_Book[Booking Hotel]
    end

    subgraph Business Logic Layer [Controller]
        C_User[User Controller]
        C_Hotel[Hotel Controller]
        C_Kamar[Kamar Controller]
        C_Book[Booking Controller]
    end

    subgraph Data Access Layer [Model / Repository]
        R_User[User Repository]
        R_Hotel[Hotel Repository]
        R_Kamar[Kamar Repository]
        R_Book[Booking Repository]
    end

    subgraph Database
        DB[(SQLite Database)]
    end

    %% Relasi
    V_Login <--> C_User
    V_Dash --> C_Hotel
    V_Hotel <--> C_Hotel
    V_Kamar <--> C_Kamar
    V_Book <--> C_Book

    C_User <--> R_User
    C_Hotel <--> R_Hotel
    C_Kamar <--> R_Kamar
    C_Book <--> R_Book

    R_User <--> DB
    R_Hotel <--> DB
    R_Kamar <--> DB
    R_Book <--> DB
```

---

## 💾 Desain Database (ERD)

Struktur tabel dalam SQLite (`Hotel.db`):

```mermaid
erDiagram
    USER ||--o{ BOOKING : melakukan
    USER {
        int Id PK
        string Nama
        string Username
        string Password
    }
    
    HOTEL ||--o{ KAMAR : memiliki
    HOTEL ||--o{ BOOKING : ditempati
    HOTEL {
        int Id PK
        string NamaHotel
        string Alamat
        string Kota
    }
    
    KAMAR ||--o{ BOOKING : dipesan
    KAMAR {
        int Id PK
        int HotelId FK
        string TipeKamar
        int Harga
        string Status
    }
    
    BOOKING {
        int Id PK
        int UserId FK
        int HotelId FK
        int KamarId FK
        date TanggalCheckIn
        date TanggalCheckOut
    }
```

---

## 💻 Cara Menjalankan Project (Setup)

1. **Clone Repository** ini ke komputer lokal Anda.
   ```bash
   git clone https://github.com/username-anda/AplikasiPemesananHotel.git
   ```
2. Buka *Solution File* (`AplikasiPemesananHotel.sln`) menggunakan **Visual Studio** (versi 2022 sangat direkomendasikan).
3. Pastikan komponen **.NET 7.0 Desktop Development** telah terinstall di Visual Studio Anda.
4. **PENTING: Konfigurasi Database**
   Database SQLite (`Hotel.db`) dipanggil melalui *absolute path*. 
   Buka file `Model/Context/DbContext.cs` dan sesuaikan variabel `dbName` dengan *path* lokasi database di komputer Anda.
   ```csharp
   // Ubah string path ini sesuai dengan letak folder Database di PC Anda
   string dbName = @"D:\Semester 3\Program Lanjut\FINAL PROJECT PL\Database\Hotel.db";
   ```
5. Tekan tombol **Start** (atau `F5`) di Visual Studio untuk melakukan *Build & Run*.

---
*Dibuat untuk memenuhi tugas Final Project mata kuliah Program Lanjut.*
