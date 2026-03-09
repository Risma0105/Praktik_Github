using System;

namespace UTS_KharismaWulandari_069a
{
    public class HargaTambahan
    {
        private double tambahanWeekend = 25000;
        private double tambahanWeekday = 0;

        public double HitungTambahan(string hari)
        {
            if (hari.ToLower() == "weekend")
            {
                return tambahanWeekend;
            }
            else if (hari.ToLower() == "weekday")
            {
                return tambahanWeekday;
            }
            else
            {
                Console.WriteLine("Hari tidak valid. Gunakan 'Weekday' atau 'Weekend'.");
                return 0;
            }
        }
    }
}
