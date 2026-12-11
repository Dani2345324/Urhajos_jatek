using System.Diagnostics;

namespace Urhajos_jatek
{
    internal class Program
    {
        static string[,] palya = new string[20, 29];
        static char[] jatekos = new char[29];
        static Random r = new Random();

        static double score = 0;

        static void clear()
        {
            for (int i = 0; i < 45; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    Console.SetCursorPosition(i, j);
                    Console.Write(" ");
                }
            }
        }

        static void feltoltes()
        {
            for (int i = 0; i < palya.GetLength(0); i++)
            {
                for (int j = 0; j < palya.GetLength(1); j++)
                {
                    palya[i, j] = " ";
                }
            }

            for (int i = 0; i < jatekos.Length; i++)
            {
                if (i != 14)
                {
                    jatekos[i] = '_';
                }
                else
                {
                    jatekos[i] = 'M';
                }
            }
        }

        static void kiiratas()
        {
            for (int i = 0; i < palya.GetLength(0); i++)
            {
                for (int j = 0; j < palya.GetLength(1); j++)
                {
                    if (palya[i, j] == "V")
                    {
                        Console.SetCursorPosition(j, i);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(palya[i, j]);
                        Console.ResetColor();
                    }
                    else if (palya[i, j] == "^")
                    {
                        Console.SetCursorPosition(j, i);
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write(palya[i, j]);
                        Console.ResetColor();
                    }
                }
            }
            for (int i = 0; i < jatekos.Length; i++)
            {
                if (jatekos[i] != 'M')
                {
                    Console.SetCursorPosition(i, palya.GetLength(0));
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(jatekos[i]);
                    Console.ResetColor();
                }
                else
                {
                    Console.SetCursorPosition(i, palya.GetLength(0));
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(jatekos[i]);
                    Console.ResetColor();
                }
            }
        }

        static void jatek()
        {
            bool nemutalodeztajatekot = true;
            while (nemutalodeztajatekot)
            {
                int difficulty = 10;
                bool notanswer = true;
                score = 0;
                Console.CursorVisible = false;

                Console.SetCursorPosition(20, 12);
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("Main menu");
                Console.ResetColor();

                Console.SetCursorPosition(10, 14);
                Console.Write("Press 1 or 2 or 3 to start game!");
                Console.SetCursorPosition(10, 16);
                Console.Write("1- easy");
                Console.SetCursorPosition(10, 17);
                Console.Write("2- medium");
                Console.SetCursorPosition(10, 18);
                Console.Write("3- hard");
                Console.SetCursorPosition(10, 19);
                Console.Write("Escape- quit game");

                while (notanswer)
                {
                    string keybind = "";
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);

                        keybind = key.Key.ToString();

                        if (keybind == "D1" || keybind == "End")
                        {
                            difficulty = 900;
                            notanswer = false;
                        }
                        else if (keybind == "D2" || keybind == "DownArrow")
                        {
                            difficulty = 750;
                            notanswer = false;
                        }
                        else if (keybind == "D3" || keybind == "PageDown")
                        {
                            difficulty = 500;
                            notanswer = false;
                        }
                        else if (keybind == "Escape")
                        {
                            nemutalodeztajatekot = false;
                            notanswer = false;
                        }
                    }
                }
                if (nemutalodeztajatekot)
                {
                    clear();

                    feltoltes();
                    bool nemjatekvege = true;
                    Console.SetCursorPosition(30, 0);
                    Console.Write("SCORE:");
                    Console.SetCursorPosition(37, 0);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write(score);

                    Console.ResetColor();

                    int lane = 14;

                    Stopwatch ora = Stopwatch.StartNew();

                    long utolsoGyorsEsemeny = 0;
                    long utolsoLassuEsemeny = 0;
                    long vegso = 0;
                    double scaling = 0;

                    int gyorsKozMs = difficulty;
                    const int lassuKozMs = 9;
                    const int veg = 160;
                    int count = 0;
                    while (nemjatekvege)
                    {
                        long most = ora.ElapsedMilliseconds;

                        if (most - utolsoGyorsEsemeny >= gyorsKozMs)
                        {
                            utolsoGyorsEsemeny = most;

                            int random_spawn = r.Next(0, 2);
                            int spawn_hely = r.Next(0, palya.GetLength(1));

                            if (random_spawn == 1)
                            {
                                palya[0, spawn_hely] = "V";
                            }

                            for (int j = 0; j < palya.GetLength(1); j++)
                            {
                                for (int i = palya.GetLength(0) - 1; i >= 0; i--)
                                {
                                    if (palya[i, j] == "V")
                                    {
                                        if (i == palya.GetLength(0) - 1)
                                        {
                                            nemjatekvege = false;
                                        }
                                        else
                                        {
                                            if (palya[i + 1, j] == "^")
                                            {
                                                score += 45 + scaling;
                                                palya[i, j] = " ";
                                                palya[i + 1, j] = " ";
                                                Console.SetCursorPosition(30, 0);
                                                Console.Write("SCORE:");
                                                Console.SetCursorPosition(37, 0);
                                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                                Console.Write(score);

                                                Console.ResetColor();
                                                Console.SetCursorPosition(j, i);
                                                Console.Write(" ");
                                                Console.SetCursorPosition(j, i + 1);
                                                Console.Write(" ");
                                            }
                                            else
                                            {
                                                palya[i, j] = "";
                                                palya[i + 1, j] = "V";
                                                Console.SetCursorPosition(j, i);
                                                Console.Write(" ");
                                            }
                                        }
                                    }
                                }
                            }
                            kiiratas();
                        }

                        if (most - utolsoLassuEsemeny >= lassuKozMs - scaling)
                        {
                            string keybind = "Enter";

                            if (Console.KeyAvailable)
                            {
                                ConsoleKeyInfo key = Console.ReadKey(true);

                                keybind = key.Key.ToString();

                                if (keybind == "RightArrow")
                                {
                                    lane++;
                                    if (lane > palya.GetLength(1) - 1)
                                    {
                                        lane = 0;
                                    }
                                }
                                else if (keybind == "LeftArrow")
                                {
                                    lane--;
                                    if (lane < 0)
                                    {
                                        lane = palya.GetLength(1) - 1;
                                    }
                                }

                                for (int i = 0; i < jatekos.Length; i++)
                                {
                                    if (i != lane)
                                    {
                                        jatekos[i] = '_';
                                    }
                                    else
                                    {
                                        jatekos[i] = 'M';
                                    }
                                }

                                kiiratas();
                            }
                            utolsoLassuEsemeny = most;
                        }
                        if (most - vegso >= veg)
                        {
                            if (count == 3)
                            {
                                palya[palya.GetLength(0) - 1, lane] = "^";
                                count = 0;
                                Console.SetCursorPosition(lane, palya.GetLength(0) - 1);
                                Console.Write(" ");
                            }

                            for (int j = 0; j < palya.GetLength(1); j++)
                            {
                                for (int i = 1; i < palya.GetLength(0); i++)
                                {
                                    if (palya[i, j] == "^")
                                    {
                                        if (palya[i - 1, j] == "V")
                                        {
                                            score += 45 + scaling;
                                            scaling += 2;
                                            palya[i, j] = " ";
                                            palya[i - 1, j] = " ";
                                            Console.SetCursorPosition(30, 0);
                                            Console.Write("SCORE:");
                                            Console.SetCursorPosition(37, 0);
                                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                                            Console.Write(score);

                                            Console.ResetColor();
                                            Console.SetCursorPosition(j, i);
                                            Console.Write(" ");
                                            Console.SetCursorPosition(j, i - 1);
                                            Console.Write(" ");
                                        }
                                        else
                                        {
                                            palya[i, j] = " ";
                                            palya[i - 1, j] = "^";
                                            Console.SetCursorPosition(j, i);
                                            Console.Write(" ");
                                            if (i < 2)
                                            {
                                                palya[i - 1, j] = " ";
                                                Console.SetCursorPosition(j, i - 1);
                                                Console.Write(" ");
                                            }
                                        }
                                    }
                                }
                            }
                            count++;
                            kiiratas();

                            vegso = most;
                        }
                    }
                }
                if (nemutalodeztajatekot)
                {
                    clear();
                    notanswer = true;
                    Console.SetCursorPosition(20, 12);
                    Console.ForegroundColor = ConsoleColor.DarkRed;

                    Console.Write("GAME OVER!");
                    Console.ResetColor();
                    Console.SetCursorPosition(18, 14);
                    Console.Write($"Your score:");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.SetCursorPosition(30, 14);
                    Console.Write($"{score}");
                    Console.ResetColor();
                    Console.SetCursorPosition(10, 16);
                    Console.Write("Press any key to go back to menu!");

                    Stopwatch ora2 = Stopwatch.StartNew();
                    while (ora2.ElapsedMilliseconds < 1000) { }
                    while (notanswer)
                    {
                        string keybind = "";
                        if (Console.KeyAvailable)
                        {
                            ConsoleKeyInfo key = Console.ReadKey(true);

                            keybind = key.Key.ToString();
                            notanswer = false;
                        }
                    }
                    clear();
                }
            }
        }

        static void Main(string[] args)
        {
            jatek();
        }
    }
}
