using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace TP_MODUL6_103022400043
{
    internal class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Debug.Assert(title != null, "Judul track tidak boleh null.");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter.");

            this.title = title;
            this.playCount = 0;

            Random random = new Random();
            this.id = random.Next(10000, 100000); 
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000, "Penambahan play count maksimal 10.000.000 per pemanggilan.");
            Debug.Assert(count >= 0, "Penambahan play count tidak boleh negatif.");

            try
            {
                checked
                {
                    playCount += count;
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Terjadi overflow saat menambahkan play count: " + ex.Message);
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("Track Details");
            Console.WriteLine("ID         : " + id);
            Console.WriteLine("Title      : " + title);
            Console.WriteLine("Play Count : " + playCount);
            Console.WriteLine();
        }
    }
}
