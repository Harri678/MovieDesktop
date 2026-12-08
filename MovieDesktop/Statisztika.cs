using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();

        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                Environment.Exit(1);
            }

            AtlagosErtekeles();
            LegmagasabbErtekeles();
            FilmekSzama2000utan();
            KeresesMufajAlapjan();
            KeresesMufajAlapjan();
        }

        private static void AtlagosErtekeles()
        {
            double atlag = movies.Average(m => m.Rating);

            Console.WriteLine("Atlagos ertekels: " + atlag);
        }

        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).FirstOrDefault();

            Console.WriteLine("A legmagasabb ertekelesu film: ");
            Console.WriteLine($"Cim: {film.Title} Megjelenes eve: {film.Year} Ertekeles: {film.Rating}");
        }

        private static void FilmekSzama2000utan()
        {
            int db = movies.Count(m => m.Year > 2000);

            Console.WriteLine("2000 utan: " + db);
        }

        private static void KeresesMufajAlapjan()
        {
            Console.WriteLine("Add meg a keresett mufajt: ");
            string mufaj = Console.ReadLine();

            var talalatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m => m.Year).ToList();

            if(talalatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen mufaju film");
            }
            else
            {
                foreach( var t in talalatok)
                {
                    Console.WriteLine($"Cim: {t.Title} - {t.Year}");
                }
            }
        }

    }
}
