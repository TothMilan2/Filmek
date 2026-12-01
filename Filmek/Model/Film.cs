using System;

namespace Filmek.Model
{
    public class Film
    {
        private string cim;
        private int hossz;
        private int korhatar;
        private string mufaj;

        public string Cim { get => cim; set => cim = value; }
        public int Hossz { get => hossz; set => hossz = value; }
        public int Korhatar { get => korhatar; set => korhatar = value; }
        public string Mufaj { get => mufaj; set => mufaj = value; }

        public Film(string cim, int hossz, int korhatar, string mufaj)
        {
            Cim = cim;
            Hossz = hossz;
            Korhatar = korhatar;
            Mufaj = mufaj;
        }
 

       

        public virtual void FilmInfo()
        {
            Console.WriteLine(Cim + " | " + Hossz + " perc | " + Korhatar + "+ | " + Mufaj);
        }
    }
}
