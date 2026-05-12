namespace Tanfel
{
    internal class Feladatok
    {
        List<Bejegyzes> lista;

        public Feladatok()
        {
            lista = new List<Bejegyzes>();
            Beolvas("beosztas.txt");

            Console.WriteLine("2. feladat");
            Console.WriteLine($"A fajlban {lista.Count} bejegyzes van.");
            Console.WriteLine();

            Feladat3();
            Feladat4();
            Feladat5();
            Feladat6();
            Feladat7();
        }

        private void Beolvas(string fajlNev)
        {
            StreamReader sr = new StreamReader(fajlNev);
            while (!sr.EndOfStream)
            {
                string tanarNev = sr.ReadLine();
                string tantargy = sr.ReadLine();
                string osztaly = sr.ReadLine();
                int oraszam = Convert.ToInt32(sr.ReadLine());
                lista.Add(new Bejegyzes(tanarNev, tantargy, osztaly, oraszam));
            }
            sr.Close();
        }

        private void Feladat3()
        {
            int ossz = 0;
            foreach (var item in lista)
            {
                ossz += item.Oraszam;
            }
            Console.WriteLine("3. feladat");
            Console.WriteLine($"Az iskolaban a heti osszoraszam: {ossz}");
            Console.WriteLine();
        }

        private void Feladat4()
        {
            Console.WriteLine("4. feladat");
            Console.Write("Egy tanar neve= ");
            string nev = Console.ReadLine();
            int oraszam = 0;
            foreach (var item in lista)
            {
                if (item.TanarNev == nev)
                {
                    oraszam += item.Oraszam;
                }
            }
            Console.WriteLine($"A tanar heti oraszama: {oraszam}");
            Console.WriteLine();
        }

        private void Feladat5()
        {
            Console.WriteLine("5. feladat");
            StreamWriter sw = new StreamWriter("of.txt");
            List<string> osztalyok = new List<string>();
            foreach (var item in lista)
            {
                if (item.Tantargy == "osztalyfonoki" && !osztalyok.Contains(item.Osztaly))
                {
                    osztalyok.Add(item.Osztaly);
                    sw.WriteLine($"{item.Osztaly} - {item.TanarNev}");
                }
            }
            sw.Close();
            Console.WriteLine("Az of.txt fajl elkeszult.");
            Console.WriteLine();
        }

        private void Feladat6()
        {
            Console.WriteLine("6. feladat");
            Console.Write("Osztaly= ");
            string osztaly = Console.ReadLine();
            Console.Write("Tantargy= ");
            string tantargy = Console.ReadLine();

            int darab = 0;
            foreach (var item in lista)
            {
                if (item.Osztaly == osztaly && item.Tantargy == tantargy)
                {
                    darab++;
                }
            }

            if (darab >= 2)
                Console.WriteLine("Csoportbontasban tanuljak.");
            else
                Console.WriteLine("Osztalyszinten tanuljak.");
            Console.WriteLine();
        }

        private void Feladat7()
        {
            Console.WriteLine("7. feladat");
            int tanarSzam = 0;
            List<string> tanarok = new List<string>();
            foreach (var item in lista)
            {
                if (!tanarok.Contains(item.TanarNev))
                {
                    tanarok.Add(item.TanarNev);
                    tanarSzam++;
                }
            }
            Console.WriteLine($"Az iskolaban {tanarSzam} tanar tanit.");
        }
    }
}
