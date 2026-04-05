using System;
using TP_MODUL6_103022400043;

class Program
{
    static void Main(string[] args)
    {
        SayaMusicTrack track = new SayaMusicTrack("SayaMusicTrack");

        track.IncreasePlayCount(5000000);
        track.PrintTrackDetails();

        for (int i = 0; i < 300; i++)
        {
            track.IncreasePlayCount(10000000);
        }

        track.PrintTrackDetails();
    }
}