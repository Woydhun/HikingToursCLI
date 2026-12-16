using System;
using System.Collections.Generic;
using System.Text;

namespace HikingToursCLI
{
    internal class Tour
    {
        public string Nev { get; set; }
        public string Hegyseg { get; set; }
        public DateTime Datum { get; set; }
        public float Tav_km { get; set; }
        public int Szint_m { get; set; }
        public int Letszam { get; set; }
        public string Vezeto { get; set; }
        public override string ToString()
        {
            return $"{Nev} ({Tav_km:f2} km)";
        }

        public Tour(string line)
        {
            string[] parts = line.Split(',');
            Nev = parts[0];
            Hegyseg = parts[1];
            Datum = DateTime.Parse(parts[2]);
            Tav_km = float.Parse(parts[3].Replace('.', ','));
            Szint_m = int.Parse(parts[4]);
            Letszam = int.Parse(parts[5]);
            Vezeto = parts[6];
        }

    }
}
