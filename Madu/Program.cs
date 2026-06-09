using Madu;
using System;
using System.Linq;
using System.Threading;

class Program
{
    static int KüsiArv(int min, int max)
    {
        while (true)
        {
            string sisend = Console.ReadLine();

            if (int.TryParse(sisend, out int arv))
            {
                if (arv >= min && arv <= max)
                {
                    return arv;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Viga! Sisesta number {min}-{max}:");
            Console.ResetColor();
        }
    }

    static void Main()
    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("          SNAKE GAME");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1 - Mängi");
            Console.WriteLine("2 - Kohandamine");
            Console.WriteLine("3 - Välju");

            int menu = KüsiArv(1, 3);

            if (menu == 3)
                return;

            if (menu == 2)
            {
                CustomizationMenu();
                continue;
            }

            while (true)
            {
                int skoor = KäivitaMäng();

                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("          MÄNG LÄBI!");
                Console.WriteLine("================================");
                Console.WriteLine();
                Console.WriteLine($"Sinu skoor: {skoor}");
                Console.WriteLine();
                Console.WriteLine("1 - Uus mäng");
                Console.WriteLine("2 - Peamenüü");
                Console.WriteLine("3 - Välju");

                int valik = int.Parse(Console.ReadLine());

                if (valik == 1)
                    continue;

                if (valik == 2)
                    break;

                if (valik == 3)
                    return;
            }
        }
    }

    static int KäivitaMäng()
    {
        Console.Clear();

        Console.WriteLine("Vali väljaku suurus:");
        Console.WriteLine("1 - Väike (30x15)");
        Console.WriteLine("2 - Keskmine (50x20)");
        Console.WriteLine("3 - Suur (70x30)");

        int suurus = KüsiArv(1, 3);

        int laius = 50;
        int kõrgus = 20;

        switch (suurus)
        {
            case 1: laius = 30; kõrgus = 15; break;
            case 2: laius = 50; kõrgus = 20; break;
            case 3: laius = 70; kõrgus = 30; break;
        }

        Console.WriteLine();
        Console.WriteLine("Vali kiirus:");
        Console.WriteLine("1 - Aeglane");
        Console.WriteLine("2 - Keskmine");
        Console.WriteLine("3 - Kiire");

        int kiirusValik = KüsiArv(1, 3);

        int kiirus = 150;

        switch (kiirusValik)
        {
            case 1: kiirus = 250; break;
            case 2: kiirus = 150; break;
            case 3: kiirus = 80; break;
        }

        Console.Clear();

        Console.CursorVisible = false;

        Console.WindowWidth = laius + 25;
        Console.WindowHeight = kõrgus + 2;

        Kaart kaart = new Kaart(laius, kõrgus);
        kaart.Joonista();

        Uss uss = new Uss(laius / 2, kõrgus / 2, 3);

        Toit toit = new Toit(laius, kõrgus);

        int skoor = 0;

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        if (uss.PraeguneSuund != Suund.Alla)
                            uss.PraeguneSuund = Suund.Üles;
                        break;

                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        if (uss.PraeguneSuund != Suund.Üles)
                            uss.PraeguneSuund = Suund.Alla;
                        break;

                    case ConsoleKey.LeftArrow:
                    case ConsoleKey.A:
                        if (uss.PraeguneSuund != Suund.Paremale)
                            uss.PraeguneSuund = Suund.Vasakule;
                        break;

                    case ConsoleKey.RightArrow:
                    case ConsoleKey.D:
                        if (uss.PraeguneSuund != Suund.Vasakule)
                            uss.PraeguneSuund = Suund.Paremale;
                        break;
                }
            }

            uss.Liigu();

            Punkt pea = uss.HangiPea();

            if (kaart.Takistused.Any(t => t.X == pea.X && t.Y == pea.Y))
                return skoor;

            if (uss.HammustasEnnast())
                return skoor;

            if (pea.X == toit.Asukoht.X && pea.Y == toit.Asukoht.Y)
            {
                uss.Kasva();
                toit.LooUusToit();
                skoor += 10;
            }

            Console.SetCursorPosition(laius + 2, 2);
            Console.Write($"Skoor: {skoor}   ");

            Thread.Sleep(kiirus);
        }
    }

    static void CustomizationMenu()
    {
        Console.Clear();

        Console.WriteLine("MAO VÄRV:");
        Värvid.MaoVärv = ValiVärv();

        Console.Clear();

        Console.WriteLine("TOIDU VÄRV:");
        Värvid.ToiduVärv = ValiVärv();

        Console.Clear();

        Console.WriteLine("SEINA VÄRV:");
        Värvid.SeinaVärv = ValiVärv();

        Console.Clear();
    }

    static ConsoleColor ValiVärv()
    {
        Console.WriteLine("1 - Valge");
        Console.WriteLine("2 - Sinine");
        Console.WriteLine("3 - Roosa");
        Console.WriteLine("4 - Punane");
        Console.WriteLine("5 - Kollane");

        int valik = KüsiArv(1, 5);

        switch (valik)
        {
            case 1: return ConsoleColor.White;
            case 2: return ConsoleColor.Blue;
            case 3: return ConsoleColor.Magenta;
            case 4: return ConsoleColor.Red;
            case 5: return ConsoleColor.Yellow;
            default: return ConsoleColor.White;
        }
    }
}

