using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

class CatchThePresents
{
    // === NOVÉ NASTAVENÍ: Větší Hitbox a Velmi nízká obtížnost ===
    private const int SIRKA_KONZOLE = 30;
    private const int VYSKA_KONZOLE = 15;
    private const int RYCHLOST_HRY_MS = 200;

    // KLÍČOVÁ ZMĚNA: Větší Hitbox Santy (z 1 na 5)
    private const int SANTA_SIRKA = 5;

    // Nízká pravděpodobnost generování
    private const int GENERACE_DÁRKU_ŠANCE = 2;

    // CÍL HRY
    private const int CILOVE_SKORE = 120;

    // Sníh
    private const int SNIH_KAPKY = 10;
    private static List<(int X, int Y)> snih = new List<(int X, int Y)>();
    private static readonly ConsoleColor[] barvyOkoli = new[] { ConsoleColor.DarkBlue, ConsoleColor.Black, ConsoleColor.DarkCyan };

    // === ASCII Art (beze změny) ===
    private const string SANTA_ART = "🎅";
    private const string DAREK_ART = "🎁";
    private const string UHLI_ART = "⚫";
    private const string SNIH_ART = "*";

    // === Proměnné Hry ===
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

        // Zkontrolujeme, zda hra skončila vítězstvím nebo prohrou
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
                // Santa se posune jen o 1 pozici, ale maže se v plné šířce HITBOXU
                santaX = Math.Max(1, santaX - 1);
            }
            else if (key.Key == ConsoleKey.RightArrow)
            {
                // Omezení pohybu na nové širší rozměry Santy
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
        // === 1. Kontrola Vítězství ===
        if (score >= CILOVE_SKORE)
        {
            konecHry = true;
            return;
        }

        // === 2. Generování a Pohyb objektů ===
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

            // --- Detekce Kolize (Pád na spodní řádek) ---
            if (obj.Y >= VYSKA_KONZOLE - 1)
            {
                // KLÍČOVÁ ZMĚNA: Hitbox je SantaX až SantaX + SANTA_SIRKA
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

        // === 3. Pohyb sněhu ===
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

        // Kontrola prohry
        if (score < 0)
        {
            konecHry = true;
        }
    }

    static void VykresliHru()
    {
        // ... (Blikající okraje, sníh, a padající objekty - beze změny) ...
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

        // === Kreslení Santy (Santa se kreslí na začátek svého Hitboxu) ===
        try
        {
            Console.SetCursorPosition(santaX, VYSKA_KONZOLE - 1);
            Console.ForegroundColor = ConsoleColor.Red;
            // Santa je centrován do svého Hitboxu, ale kreslí se jen 1 emoji.
            int padding = (SANTA_SIRKA - 1) / 2;
            Console.SetCursorPosition(santaX + padding, VYSKA_KONZOLE - 1);
            Console.Write(SANTA_ART);
            Console.ResetColor();
        }
        catch (ArgumentOutOfRangeException) { }

        // === Zobrazení Skóre ===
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
            // KLÍČOVÁ ZMĚNA: Mažeme celou šířku Hitboxu (SANTA_SIRKA), aby nezůstaly stopy.
            Console.SetCursorPosition(x, y);
            Console.Write(new string(' ', SANTA_SIRKA));
        }
        catch (ArgumentOutOfRangeException) { }
    }

    // === Nová Metoda pro Vítězství ===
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