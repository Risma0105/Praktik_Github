using System;

namespace UTS
{
    public class TiketJatimPark3
    {
        public string NamaPaket { get; set; }
        public string Hari { get; set; }
        public int Harga { get; set; }

        public TiketJatimPark3(string namaPaket, string hari, int harga)
        {
            NamaPaket = namaPaket;
            Hari = hari;
            Harga = harga;
        }

        public void TampilkanInfo(int nomor)
        {
            Console.WriteLine($"{nomor}. {NamaPaket} ({Hari}) - Rp{Harga:N0}");
        }
    }
}
