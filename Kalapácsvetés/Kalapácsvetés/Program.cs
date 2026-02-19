using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;

namespace Kalapácsvetés
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = new CultureInfo("hu-HU");

            // 4. feladat – beolvasás
            List<Sportolo> sportolok = new List<Sportolo>();
            var sorok = File.ReadAllLines("kalapacsvetes.txt");

            for (int i = 1; i < sorok.Length; i++)
            {
                sportolok.Add(new Sportolo(sorok[i]));
            }

            Console.WriteLine($"4. feladat: {sportolok.Count} dobás eredménye található.");

            // 5. feladat – magyarok átlaga
            var magyarok = sportolok
                .Where(x => x.Orszagkod == "HUN")
                .Select(x => x.Eredmeny);

            double atlag = magyarok.Average();

            Console.WriteLine($"5. feladat: A magyar sportolók átlagosan {atlag:F2} métert dobtak.");

            // 6. feladat – év bekérés
            Console.Write("6. feladat: Adjon meg egy évszámot: ");
            int ev = int.Parse(Console.ReadLine());


            var adottEv = sportolok
                .Where(x => x.Datum.StartsWith(ev.ToString()))
                .ToList();

            if (adottEv.Count > 0)
            {
                Console.WriteLine($" {adottEv.Count} darab dobás került be ebben az évben.");

                foreach (var s in adottEv)
                {
                    Console.WriteLine($"\t{s.Nev}");
                }
            }
            else
            {
                Console.WriteLine("\tEgy dobás sem került be ebben az évben.");
            }

            // 7. feladat – ország statisztika
            var stat = sportolok
                .GroupBy(x => x.Orszagkod)
                .Select(g => new
                {
                    Orszag = g.Key,
                    Db = g.Count()
                });

            Console.WriteLine("7. feladat:");

            foreach (var item in stat)
            {
                Console.WriteLine($"\t{item.Orszag}: {item.Db} db");
            }

            // 8. feladat – magyarok.txt
            var magyarSportolok = sportolok
                .Where(x => x.Orszagkod == "HUN")
                .ToList();

            List<string> kimenet = new List<string>();
            kimenet.Add("Helyezes;Eredmeny;Nev;Orszagkod;Helyszin;Datum");

            foreach (var s in magyarSportolok)
            {
                kimenet.Add($"{s.Helyezes};{s.Eredmeny};{s.Nev};{s.Orszagkod};{s.Helyszin};{s.Datum}");
            }

            File.WriteAllLines("magyarok.txt", kimenet, System.Text.Encoding.UTF8);

            Console.ReadLine();
        }
    }
}
