using System;
using System.Collections.Generic;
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
            this.title = title;
            this.playCount = 0;

            Random rand = new Random();
            this.id = rand.Next(10000, 99999);
        }

        public void IncreasePlayCount(int count)
        {
            this.playCount += count;
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("ID         : " + id);
            Console.WriteLine("Title      : " + title);
            Console.WriteLine("Play Count : " + playCount);
        }
    }
}
