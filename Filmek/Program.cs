using Filmek.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Filmek
{
    internal class Program
    {
        public static List<Film> filmek = new List<Film>();
        static List<Terem> termek = new List<Terem>();
        static List<Vasarlo> vasarlok = new List<Vasarlo>();
        static List<Jegy> jegyek = new List<Jegy>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool fut = true;

            while (fut)
            {
                Console.Clear();
                Console.WriteLine("MOZI KEZELŐRENDSZER");
                Console.WriteLine("1 - Új film felvétele");
                Console.WriteLine("2 - Filmek listázása");
                Console.WriteLine("3 - Film keresése");
                Console.WriteLine("4 - Új terem felvétele");
                Console.WriteLine("5 - Termek listázása");
                Console.WriteLine("6 - Jegy vásárlása");
                Console.WriteLine("7 - Jegyek és vásárlók listázása");
                Console.WriteLine("8 - Bevétel kimutatása");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Választás: ");

                string valasztas = Console.ReadLine();

                if (valasztas == "1") UjFilm();
                else if (valasztas == "2")
                {
                    Console.Clear();
                    FilmekListazasa();
                    Szünet();
                }
                else if (valasztas == "3") FilmKeresese();
                else if (valasztas == "4") UjTerem();
                else if (valasztas == "5") TermekListazasa();
                else if (valasztas == "6") JegyVasarlas();
                else if (valasztas == "7") JegyekListazasa();
                else if (valasztas == "8") BevetelKimutatasa();
                else if (valasztas == "0") fut = false;
                else
                {
                    Console.WriteLine("Érvénytelen menüpont.");
                    Szünet();
                }
            }
        }

        static void UjFilm()
        {
            Console.Clear();
            Console.WriteLine("--- Új film ---");

            string cim = SzovegBekeres("Cím: ");
            int hossz = SzamBekeres("Hossz percben: ", 1, 1000);
            int korhatar = SzamBekeres("Korhatár: ", 0, 18);
            string mufaj = SzovegBekeres("Műfaj: ");

            filmek.Add(new Film(cim, hossz, korhatar, mufaj));
            Console.WriteLine("A film sikeresen hozzáadva.");
            Szünet();
        }

        static void FilmekListazasa()
        {
            Console.WriteLine("--- Filmek ---");

            if (filmek.Count == 0)
            {
                Console.WriteLine("Még nincs film a rendszerben.");
                return;
            }

            for (int i = 0; i < filmek.Count; i++)
            {
                Console.Write((i + 1) + ". ");
                filmek[i].FilmInfo();
            }
        }

        static void FilmKeresese()
        {
            Console.Clear();
            string keresett = SzovegBekeres("Keresett cím vagy műfaj: ").ToLower();
            List<Film> talalatok = filmek.Where(f =>
                f.Cim.ToLower().Contains(keresett) || f.Mufaj.ToLower().Contains(keresett)).ToList();

            if (talalatok.Count == 0) {
                Console.WriteLine("Nincs találat.");
            }
            else {
                foreach (Film film in talalatok) film.FilmInfo();
            };

            Szünet();
        }

        static void UjTerem()
        {
            Console.Clear();
            Console.WriteLine("--- Új terem ---");

            int azonosito;
            if (termek.Count == 0)
            {
                azonosito = 1;
            }
            else
            {
                azonosito = termek.Max(t => t.Azonosito) + 1;
            }

            string nev = SzovegBekeres("Terem neve: ");
            int ferohely = SzamBekeres("Férőhelyek száma: ", 1, 1000);
            string tipus = SzovegBekeres("Terem típusa (2D/3D): ");
            while(tipus.ToLower() != "2d" && tipus.ToLower() != "3d")
            {
                Console.WriteLine("A terem típusa csak 2D vagy 3D lehet.");
                tipus = SzovegBekeres("Terem típusa (2D/3D): ");
            }
            Terem ujTerem = new Terem(azonosito, nev, ferohely, tipus, "", "", 0, 0, "");
            termek.Add(ujTerem);

            Console.WriteLine("A terem sikeresen hozzáadva. Azonosító: " + azonosito);
            Szünet();
        }

        static void TermekListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Termek ---");

            if (termek.Count == 0)
            {
                Console.WriteLine("Még nincs terem a rendszerben.");
            }
            else
            {
                foreach (Terem t in termek)
                {
                    Console.WriteLine(t.Azonosito + ". " + t.Nev1 + " | " + t.Ferohely + " férőhely | " + t.Terem_tipus);
                }
            }

            Szünet();
        }

        static void JegyVasarlas()
        {
            Console.Clear();
            Console.WriteLine("--- Jegyvásárlás ---");

            if (filmek.Count == 0)
            {
                Console.WriteLine("Előbb vegyél fel legalább egy filmet.");
                Szünet();
                return;
            }

            FilmekListazasa();
            int sorszam = SzamBekeres("A film sorszáma: ", 1, filmek.Count);
            Film film = filmek[sorszam - 1];

            string nev = SzovegBekeres("Vásárló neve: ");
            string email = SzovegBekeres("Vásárló e-mail címe: ");

            Vasarlo vasarlo = new Vasarlo(nev, email, film.Cim, film.Hossz, film.Korhatar, film.Mufaj);
            vasarlok.Add(vasarlo);

            double ar = SzamBekeres("Jegy ára (Ft): ", 1, 100000);

            string valasz = "";
            while (valasz != "i" && valasz != "n")
            {
                Console.Write("Kedvezményes jegy? (i/n): ");
                valasz = Console.ReadLine().ToLower();
                if (valasz != "i" && valasz != "n")
                {
                    Console.WriteLine("Kérlek, i vagy n betűt írj.");
                }
            }

            bool kedvezmeny;
            if (valasz == "i")
            {
                kedvezmeny = true;
                ar = ar * 0.8;
            }
            else
            {
                kedvezmeny = false;
            }

            int azonosito;
            if (jegyek.Count == 0)
            {
                azonosito = 1;
            }
            else
            {
                azonosito = jegyek.Max(j => j.Azonosito) + 1;
            }

            Jegy ujJegy = new Jegy(azonosito, ar, kedvezmeny, film.Cim, film.Hossz, film.Korhatar, film.Mufaj);
            jegyek.Add(ujJegy);

            Console.WriteLine("A jegy sikeresen megvásárolva. Fizetendő: " + ar + " Ft");
            Console.WriteLine("Nyomj ENTER-t a folytatáshoz...");
            Console.ReadLine();
        }


        static void JegyekListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Eladott jegyek ---");

            if (jegyek.Count == 0)
            {
                Console.WriteLine("Még nincs eladott jegy.");
            }
            else
            {
                for (int i = 0; i < jegyek.Count; i++)
                {
                    Jegy jegy = jegyek[i];
                    Vasarlo vasarlo = vasarlok[i];
                    Console.WriteLine("#" + jegy.Azonosito + " | " + jegy.Cim + " | " + vasarlo.Nev + " | " + jegy.Ar + " Ft | " + vasarlo.Email);
                }
            }

            Szünet();
        }

        static void BevetelKimutatasa()
        {
            Console.Clear();
            double osszeg = jegyek.Sum(j => j.Ar);
            Console.WriteLine("Eladott jegyek száma: " + jegyek.Count);
            Console.WriteLine("Összes bevétel: " + osszeg + " Ft");
            Szünet();
        }

        static string SzovegBekeres(string kerdes)
        {
            string szoveg = "";
            while (szoveg == "")
            {
                Console.Write(kerdes);
                szoveg = Console.ReadLine();
                if (szoveg == null || szoveg == "")
                {
                    szoveg = "";
                    Console.WriteLine("Az érték nem lehet üres.");
                }
            }
            return szoveg.Trim();
        }

        static int SzamBekeres(string kerdes, int min, int max)
        {
            int szam = 0;
            bool jo = false;

            while (jo == false)
            {
                Console.Write(kerdes);
                string beolvasott = Console.ReadLine();

                if (int.TryParse(beolvasott, out szam))
                {
                    if (szam >= min && szam <= max)
                    {
                        jo = true;
                    }
                    else
                    {
                        Console.WriteLine("A szám " + min + " és " + max + " között legyen.");
                    }
                }
                else
                {
                    Console.WriteLine("Ez nem szám, próbáld újra.");
                }
            }
            return szam;
        }

        static void Szünet()
        {
            Console.WriteLine("Nyomj ENTER-t a folytatáshoz...");
            Console.ReadLine();
        }


    }
}

