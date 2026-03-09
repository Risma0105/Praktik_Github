// Tugas Praktikum Git - Kharisma
using System;
using System.Collections.Generic;

namespace UTS
{
    class Program
    {
        static void Main(string[] args)
        {
            // Daftar paket tiket
            TiketJatimPark3[] daftarPaket = new TiketJatimPark3[]
            {
                new TiketJatimPark3("Dino Park + Funtech Plaza + Circus Magic + Museum Musik Dunia + Infinite World + Secret Journey", "Weekend", 190000),
                new TiketJatimPark3("Dino Park + Funtech Plaza + Circus Magic + Museum Musik Dunia + Infinite World + Secret Journey", "Weekday", 160000),
                new TiketJatimPark3("Dino Park + The Legend Star Park", "Weekend", 170000),
                new TiketJatimPark3("Dino Park + The Legend Star Park", "Weekday", 140000),
                new TiketJatimPark3("Museum Musik Dunia All Day", "All Day", 50000),
                new TiketJatimPark3("Funtech Plaza All Day", "All Day", 40000),
                new TiketJatimPark3("The Legend Stars Park", "Weekend", 90000),
                new TiketJatimPark3("The Legend Stars Park", "Weekday", 70000),
            };

            List<Pengunjung> daftarPengunjung = new List<Pengunjung>();

            Console.Clear();
            Console.WriteLine("=== SISTEM PEMBELIAN TIKET JATIM PARK 3 ===\n");

            // Tampilkan daftar tiket
            for (int i = 0; i < daftarPaket.Length; i++)
            {
                daftarPaket[i].TampilkanInfo(i + 1);
            }

            Console.Write("\nPilih paket tiket (1-8): ");
            int pilihan = Convert.ToInt32(Console.ReadLine());
            TiketJatimPark3 tiketDipilih = daftarPaket[pilihan - 1];

            Console.Clear();
            Console.WriteLine($"Anda memilih: {tiketDipilih.NamaPaket} ({tiketDipilih.Hari}) - Rp{tiketDipilih.Harga:N0}\n");

            Console.Write("Masukkan jumlah pengunjung: ");
            int jumlah = Convert.ToInt32(Console.ReadLine());

            double totalBayar = 0;

            Console.Clear();
            Console.WriteLine("=== INPUT DATA PENGUNJUNG ===");

            for (int i = 1; i <= jumlah; i++)
            {
                Console.WriteLine($"\nPengunjung #{i}");

                Console.Write("Nama: ");
                string nama = Console.ReadLine()!;

                Console.Write("Usia: ");
                int usia = Convert.ToInt32(Console.ReadLine());

                Console.Write("Tinggi badan (cm): ");
                double tinggi = Convert.ToDouble(Console.ReadLine());

                Pengunjung p = new Pengunjung(nama, usia, tinggi);
                daftarPengunjung.Add(p);

                if (!p.ApakahGratis())
                {
                    totalBayar += tiketDipilih.Harga;
                }

                Console.Clear();
                Console.WriteLine($"Data pengunjung #{i} berhasil ditambahkan!\n");
            }

            Console.Clear();
            Console.WriteLine("=== STRUK PEMBELIAN ===");
            Console.WriteLine($"Paket: {tiketDipilih.NamaPaket} ({tiketDipilih.Hari})");
            Console.WriteLine($"Harga per tiket: Rp{tiketDipilih.Harga:N0}\n");

            foreach (var p in daftarPengunjung)
            {
                p.TampilkanInfo();
                Console.WriteLine(p.ApakahGratis() ? "Status: GRATIS" : "Status: Bayar");
                Console.WriteLine("---------------------------");
            }

            Console.WriteLine($"Total yang harus dibayar: Rp{totalBayar:N0}");
            Console.WriteLine("\nTerima kasih telah menggunakan sistem tiket Jatim Park 3!");
            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");

            // Tunggu pengguna sebelum menutup
            Console.ReadKey();
            Console.Clear();
        }
    }
}
