using System;

namespace UTS
{
    public class Pengunjung
    {
        public string Nama { get; set; }
        public int Usia { get; set; }
        public double TinggiBadan { get; set; }

        // Constructor 3 parameter
        public Pengunjung(string nama, int usia, double tinggi)
        {
            Nama = nama;
            Usia = usia;
            TinggiBadan = tinggi;
        }

        // Method untuk mengecek apakah gratis
        public bool ApakahGratis()
        {
            return TinggiBadan < 85;
        }

        // Menampilkan info pengunjung
        public void TampilkanInfo()
        {
            Console.WriteLine($"Nama: {Nama}, Usia: {Usia} tahun, Tinggi: {TinggiBadan} cm");
        }
    }
}
