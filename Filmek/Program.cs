
using Filmek.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
namespace Filmek
{
    internal class Program
    {
        private static readonly List<Film> filmek = new List<Film>();
        private static readonly List<Terem> termek = new List<Terem>();
        private static readonly List<Vasarlo> vasarlok = new List<Vasarlo>();
        private static readonly List<Jegy> jegyek = new List<Jegy>();
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool fut = true;
            while (fut)
            {
                Console.Clear();
                Console.WriteLine("MOZI KEZELŐRENDSZER");
                Console.WriteLine("1 - Új film felvétele");
                Console.WriteLine("2 - Filmek listázása, és mentése");
                Console.WriteLine("3 - Film keresése");
                Console.WriteLine("4 - Új terem felvétele");
                Console.WriteLine("5 - Termek listázása");
                Console.WriteLine("6 - Jegy vásárlása");
                Console.WriteLine("7 - Jegyek és vásárlók listázása");
                Console.WriteLine("8 - Bevétel kimutatása");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Választás: ");
                switch (Console.ReadLine())
                {
                    case "1": UjFilm(); break;
                    case "2": FilmekListazasa(); break;
                    case "3": FilmKeresese(); break;
                    case "4": UjTerem(); break;
                    case "5": TermekListazasa(); break;
                    case "6": JegyVasarlas(); break;
                    case "7": JegyekListazasa(); break;
                    case "8": BevetelKimutatasa(); break;
                    case "0": fut = false; break;
                    default: Uzenet("Érvénytelen menüpont."); break;
                }
            }
        }
        private static void UjFilm()
        {
            Console.Clear();
            Console.WriteLine("--- Új film ---");
            string cim = SzovegBekérése("Cím: ");
            int hossz = SzamBekérése("Hossz percben: ", 1);
            int korhatar = SzamBekérése("Korhatár: ", 0);
            string mufaj = SzovegBekérése("Műfaj: ");
            Film item = new Film(cim, hossz, korhatar, mufaj);
            filmek.Add(item);
            Uzenet("A film sikeresen hozzáadva.");
        }
        private static void FilmekListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Filmek ---");
            if (!filmek.Any())
            {
                Uzenet("Még nincs film a rendszerben.");
                return;
            }
            for (int i = 0; i < filmek.Count; i++)
            {
                Console.Write("{0}. ", i + 1);
                filmek[i].FilmInfo();
            }
            Szünet();

            string fajlNev = "filmek.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(fajlNev))
                {
                    foreach (var film in filmek)
                    {
                        sw.WriteLine(film.ToString());
                    }
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba" + ex.Message);
            }
        }
        private static void FilmKeresese()
        {
            Console.Clear();
            string keresett = SzovegBekérése("Keresett cím vagy műfaj: ");
            List<Film> talalatok = filmek.Where(f =>
                f.Cim.IndexOf(keresett, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                f.Mufaj.IndexOf(keresett, StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
            if (!talalatok.Any())
            {
                Uzenet("Nincs találat.");
                return;
            }
            foreach (Film film in talalatok)
            {
                film.FilmInfo();
            }
            Szünet();
        }
        private static void UjTerem()
        {
            Console.Clear();
            Console.WriteLine("--- Új terem ---");
            int azonosito = termek.Count == 0 ? 1 : termek.Max(t => t.Azonosito) + 1;
            string nev = SzovegBekérése("Terem neve: ");
            int ferohely = SzamBekérése("Férőhelyek száma: ", 1);
            string tipus = SzovegBekérése("Terem típusa (2D3D): ");
            termek.Add(new Terem(azonosito, nev, ferohely, tipus, "", "", 0, 0, ""));
            Uzenet("A terem sikeresen hozzáadva. Azonosító: " + azonosito);
        }
        private static void TermekListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Termek ---");
            if (!termek.Any())
            {
                Uzenet("Még nincs terem a rendszerben.");
                return;
            }
            foreach (Terem terem in termek)
            {
                Console.WriteLine("{0}. {1} | {2} férőhely | {3}", terem.Azonosito, terem.Nev1, terem.Ferohely, terem.Terem_tipus);
            }
            Szünet();
        }
        private static void JegyVasarlas()
        {
            Console.Clear();
            Console.WriteLine("--- Jegyvásárlás ---");
            if (!filmek.Any())
            {
                Uzenet("Előbb vegyen fel legalább egy filmet.");
                return;
            }
            FilmekListazasa();
            int filmIndex = SzamBekérése("A film sorszáma: ", 1, filmek.Count) - 1;
            Film film = filmek[filmIndex];
            string nev = SzovegBekérése("Vásárló neve: ");
            string email = SzovegBekérése("Vásárló e-mail címe: ");
            Vasarlo vasarlo = new Vasarlo(nev, email, film.Cim, film.Hossz, film.Korhatar, film.Mufaj);
            vasarlok.Add(vasarlo);
            double ar = TizedesBekérése("Jegy ára: ", 0.01);
            bool kedvezmeny = IgenNemBekérése("Kedvezményes jegy? (i/n): ");
            if (kedvezmeny)
            {
                ar *= 0.8;
            }
            int azonosito = jegyek.Count == 0 ? 1 : jegyek.Max(j => j.Azonosito) + 1;
            jegyek.Add(new Jegy(azonosito, ar, kedvezmeny, film.Cim, film.Hossz, film.Korhatar, film.Mufaj));
            Uzenet("A jegy sikeresen megvásárolva. Fizetendő: " + ar.ToString("0.00", CultureInfo.CurrentCulture) + " Ft");
        }
        private static void JegyekListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Eladott jegyek ---");
            if (!jegyek.Any())
            {
                Uzenet("Még nincs eladott jegy.");
                return;
            }
            for (int i = 0; i < jegyek.Count; i++)
            {
                Jegy jegy = jegyek[i];
                Vasarlo vasarlo = vasarlok[i];
                Console.WriteLine("#{0} | {1} | {2} | {3} Ft | {4}", jegy.Azonosito, jegy.Cim, vasarlo.Nev, jegy.Ar.ToString("0.00"), vasarlo.Email);
            }
            Szünet();
        }
        private static void BevetelKimutatasa()
        {
            Console.Clear();
            double bevetel = jegyek.Sum(j => j.Ar);
            Console.WriteLine("Eladott jegyek száma: {0}", jegyek.Count);
            Console.WriteLine("Összes bevétel: {0} Ft", bevetel.ToString("0.00", CultureInfo.CurrentCulture));
            Szünet();
        }
        private static string SzovegBekérése(string kerdes)
        {
            string eredmeny;
            do
            {
                Console.Write(kerdes);
                eredmeny = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(eredmeny))
                {
                    Console.WriteLine("Az érték nem lehet üres.");
                }
            } while (string.IsNullOrWhiteSpace(eredmeny));
            return eredmeny.Trim();
        }
        private static int SzamBekérése(string kerdes, int minimum, int maximum = int.MaxValue)
        {
            int eredmeny;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out eredmeny) && eredmeny >= minimum && eredmeny <= maximum)
                {
                    return eredmeny;
                }
                Console.WriteLine("Érvénytelen szám. Engedélyezett tartomány: {0}-{1}.", minimum, maximum);
            }
        }
        private static double TizedesBekérése(string kerdes, double minimum)
        {
            double eredmeny;
            while (true)
            {
                Console.Write(kerdes);
                if (double.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out eredmeny) && eredmeny >= minimum)
                {
                    return eredmeny;
                }
                Console.WriteLine("Érvénytelen összeg.");
            }
        }
        private static bool IgenNemBekérése(string kerdes)
        {
            while (true)
            {
                Console.Write(kerdes);
                string valasz = Console.ReadLine();
                if (valasz != null && (valasz.ToLower() == "i" || valasz.ToLower() == "igen")) return true;
                if (valasz != null && (valasz.ToLower() == "n" || valasz.ToLower() == "nem")) return false;
                Console.WriteLine("Kérem, i vagy n választ adjon meg.");
            }
        }
        private static void Uzenet(string uzenet)
        {
            Console.WriteLine();
            Console.WriteLine(uzenet);
            Szünet();
        }
        private static void Szünet()
        {
            Console.WriteLine("Nyomjon ENTER-t a folytatáshoz...");
            Console.ReadLine();
        }
    }
}

