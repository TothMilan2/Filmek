using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filmek.Model
{
    public class Filmek2 : Film
    {
        public Filmek2(string cim, int hossz, int korhatar, string mufaj):base(cim,hossz,korhatar,mufaj)
        {
            Cim = cim;
            Hossz = hossz;
            Korhatar = korhatar;
            Mufaj = mufaj;
        }

        public override void FilmInfo()
        {

        }
    }
}
