using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

class CatchThePresents
{
    private const int SIRKA_KONZOLE = 30;
    private const int VYSKA_KONZOLE = 15;
    private const int RYCHLOST_HRY_MS = 200;
    private const int SANTA_SIRKA = 5;
    private const int GENERACE_DÁRKU_ŠANCE = 2;
    private const int CILOVE_SKORE = 120;

    private const int SNIH_KAPKY = 10;
    private static List<(int X, int Y)> snih = new List<(int X, int Y)>();
    private static readonly ConsoleColor[] barvyOkoli = new[] { ConsoleColor.DarkBlue, ConsoleColor.Black, ConsoleColor.DarkCyan };

    private const string SANTA_ART = "🎅";
    private const string DAREK_ART = "🎁";
    private const string UHLI_ART = "⚫";
    private const string SNIH_ART = "*";

    private static int santaX;
    private static int score;
    private static bool konecHry;
    private static Random random = new Random();
    private static int animacniCykly = 0;

    private static List<(int X, int Y, string Art, bool IsGood)> padajiciObjekty =
        new List<(int X, int Y, string Art, bool IsGood)>();

    static void Main(string[] args)
    {
        NastavKonzoli();
        InicializujHru();
        InicializujSnih();

        while (!konecHry)
        {
            CtiVstup();
            AktualizujHru();
            VykresliHru();
            Thread.Sleep(RYCHLOST_HRY_MS);
            animacniCykly++;
        }

        if (score >= CILOVE_SKORE)
        {
            ZobrazVitezstvi();
        }
        else
        {
            ZobrazKonecHry();
        }
    }

    static void NastavKonzoli()
    {
        Console.Title = "Catch the Presents! (EASY)";
        Console.SetWindowSize(SIRKA_KONZOLE, VYSKA_KONZOLE + 2);
        Console.CursorVisible = false;
        Console.Clear();
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    static void InicializujHru()
    {
        santaX = SIRKA_KONZOLE / 2;
        score = 0;
        konecHry = false;
        padajiciObjekty.Clear();
    }

    static void InicializujSnih()
    {
        for (int i = 0; i < SNIH_KAPKY; i++)
        {
            snih.Add((random.Next(1, SIRKA_KONZOLE - 1), random.Next(0, VYSKA_KONZOLE)));
        }
    }

    static void CtiVstup()
    {
        while (Console.KeyAvailable)
        {
            int oldSantaX = santaX;
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.LeftArrow)
            {
                santaX = Math.Max(1, santaX - 1);
            }
            else if (key.Key == ConsoleKey.RightArrow)
            {
                santaX = Math.Min(SIRKA_KONZOLE - SANTA_SIRKA - 1, santaX + 1);
            }

            if (santaX != oldSantaX)
            {
                SmazSantu(oldSantaX, VYSKA_KONZOLE - 1);
            }
        }
    }

    static void AktualizujHru()
    {
        if (score >= CILOVE_SKORE)
        {
            konecHry = true;
            return;
        }

        if (random.Next(1, 10) <= GENERACE_DÁRKU_ŠANCE)
        {
            int novaX = random.Next(1, SIRKA_KONZOLE - 1);

            if (random.Next(1, 10) <= 8)
            {
                padajiciObjekty.Add((novaX, 0, DAREK_ART, true));
            }
            else
            {
                padajiciObjekty.Add((novaX, 0, UHLI_ART, false));
            }
        }

        for (int i = padajiciObjekty.Count - 1; i >= 0; i--)
        {
            var obj = padajiciObjekty[i];
            SmazObjekt(obj.X, obj.Y);
            obj.Y++;

            if (obj.Y >= VYSKA_KONZOLE - 1)
            {
                bool chyceno = obj.X >= santaX && obj.X < santaX + SANTA_SIRKA;

                if (chyceno)
                {
                    if (obj.IsGood) { score += 10; }
                    else { score -= 5; }
                }
                else
                {
                    if (obj.IsGood) { score -= 2; }
                }

                padajiciObjekty.RemoveAt(i);
            }
            else
            {
                padajiciObjekty[i] = obj;
            }
        }

        for (int i = 0; i < snih.Count; i++)
        {
            SmazObjekt(snih[i].X, snih[i].Y);

            var (x, y) = snih[i];
            y++;

            if (y >= VYSKA_KONZOLE)
            {
                y = 0;
                x = random.Next(1, SIRKA_KONZOLE - 1);
            }
            snih[i] = (x, y);
        }

        if (score < 0)
        {
            konecHry = true;
        }
    }

    static void VykresliHru()
    {
        Console.BackgroundColor = barvyOkoli[animacniCykly % barvyOkoli.Length];

        for (int i = 0; i < VYSKA_KONZOLE; i++)
        {
            Console.SetCursorPosition(0, i);
            Console.Write(" ");
            Console.SetCursorPosition(SIRKA_KONZOLE - 1, i);
            Console.Write(" ");
        }
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.White;
        foreach (var (x, y) in snih)
        {
            try
            {
                Console.SetCursorPosition(x, y);
                Console.Write(SNIH_ART);
            }
            catch (ArgumentOutOfRangeException) { }
        }
        Console.ResetColor();

        foreach (var obj in padajiciObjekty)
        {
            if (obj.Y < VYSKA_KONZOLE - 1)
            {
                try
                {
                    Console.SetCursorPosition(obj.X, obj.Y);
                    Console.Write(obj.Art);
                }
                catch (ArgumentOutOfRangeException) { }
            }
        }

        try
        {
            Console.SetCursorPosition(santaX, VYSKA_KONZOLE - 1);
            Console.ForegroundColor = ConsoleColor.Red;
            int padding = (SANTA_SIRKA - 1) / 2;
            Console.SetCursorPosition(santaX + padding, VYSKA_KONZOLE - 1);
            Console.Write(SANTA_ART);
            Console.ResetColor();
        }
        catch (ArgumentOutOfRangeException) { }

        Console.SetCursorPosition(0, VYSKA_KONZOLE);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(new string('=', SIRKA_KONZOLE));
        Console.SetCursorPosition(0, VYSKA_KONZOLE + 1);
        Console.Write($"Skóre: {score} / Cíl: {CILOVE_SKORE} / Stiskni šipky pro pohyb.{new string(' ', 10)}");
        Console.ResetColor();
    }

    static void SmazObjekt(int x, int y)
    {
        try
        {
            if (x > 0 && x < SIRKA_KONZOLE - 1)
            {
                Console.SetCursorPosition(x, y);
                Console.Write(" ");
            }
        }
        catch (ArgumentOutOfRangeException) { }
    }

    static void SmazSantu(int x, int y)
    {
        try
        {
            Console.SetCursorPosition(x, y);
            Console.Write(new string(' ', SANTA_SIRKA));
        }
        catch (ArgumentOutOfRangeException) { }
    }

    static void ZobrazVitezstvi()
    {
        Console.Clear();
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 15, VYSKA_KONZOLE / 2 - 2);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("🌟 GRATULACE! VÁNOCE ZACHRÁNĚNY! 🌟");
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 10, VYSKA_KONZOLE / 2);
        Console.Write($"Konečné skóre: {score}");
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 15, VYSKA_KONZOLE / 2 + 2);
        Console.Write("Můžeš si vzít zaslouženou dovolenou!");
        Console.ResetColor();
        Console.CursorVisible = true;
        Console.ReadKey();
    }

    static void ZobrazKonecHry()
    {
        Console.Clear();
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 10, VYSKA_KONZOLE / 2 - 2);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("GAME OVER! Bylo potřeba více dárků.");
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 10, VYSKA_KONZOLE / 2);
        Console.Write($"Konečné skóre: {score}");
        Console.SetCursorPosition(SIRKA_KONZOLE / 2 - 15, VYSKA_KONZOLE / 2 + 2);
        Console.Write("Stiskni libovolnou klávesu pro ukončení...");
        Console.ResetColor();
        Console.CursorVisible = true;
        Console.ReadKey();
    }
}