using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I3Unity
{
    internal static class Exos
    {
        internal static void Calculatrice()
        {
            Console.WriteLine("Entrez le premier nombre: ");
            int.TryParse(Console.ReadLine(), out int nb1);
            Console.WriteLine("Entrez le deuxieme nombre: ");
            int.TryParse(Console.ReadLine(), out int nb2);
            Console.WriteLine("Entrez l'operateur: (+, -, *, /)");
            char.TryParse(Console.ReadLine(), out char operateur);

            switch (operateur)
            {
                case '+':
                    Console.WriteLine($"{nb1} + {nb2} = {nb1 + nb2}");
                    break;
                case '-':
                    Console.WriteLine($"{nb1} - {nb2} = {nb1 - nb2}");
                    break;
                case '/':
                    if (nb2 == 0) Console.WriteLine("Division par zero impossible.");
                    else Console.WriteLine($"{nb1} / {nb2} = {(float)nb1 / (float)nb2}");
                    break;
                case '*':
                    Console.WriteLine($"{nb1} x {nb2} = {nb1 * nb2}");
                    break;
                default:
                    Console.WriteLine("Operateur invalide.");
                    break;
            }
        }
        internal static void ExerciceP116()
        {
            Console.Write("Veuillez rentrer un nombre: ");
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                if (value % 2 == 0)
                {
                    Console.WriteLine("Le nombre est paire.");
                }
                else
                {
                    Console.WriteLine("Le nombre est impaire.");
                }
            }
            else
            {
                Console.WriteLine("UN NOMBRE.");
            }

            //Correction Possible

            //Console.WriteLine("Bonjouuuurennnh, j'aimerai un nombre svp: ");

            //string? strNumber = Console.ReadLine();

            //bool isCompleted = int.TryParse(strNumber, out int intNumber);

            //if (isCompleted)
            //{
            //    if (((intNumber / 2) * 2) == intNumber)
            //    {
            //        Console.WriteLine($"{strNumber} est pair.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{strNumber} est impair.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("BOOOOUH C'EST NUL!");
            //}
        }
        internal static void ExerciceP106()
        {
            //Num1

            //Console.Write("Entrez le premier nombre: ");
            //int nombre1 = int.Parse(Console.ReadLine());

            //Console.Write("Entrez le deuxieme nombre: ");
            //int nombre2 = int.Parse(Console.ReadLine());

            //Console.WriteLine($"La somme des deux nombre est: {nombre1 + nombre2}");


            ////Num2

            //int nombre1, nombre2;

            //Console.Write("Entrez le premier nombre: ");
            //int.TryParse(Console.ReadLine(), out nombre1);

            //Console.Write("Entrez le deuxieme nombre: ");
            //int.TryParse(Console.ReadLine(), out nombre2);

            //Console.WriteLine($"La somme des deux nombre est: {nombre1 + nombre2}");


            //// Correction Possible Num1

            //string? strA = Console.ReadLine();

            //int nbrA = int.Parse(strA!);

            //int nbrB = int.Parse(Console.ReadLine()!);

            //Console.WriteLine($"Somme de {nbrA} et {nbrB} = {nbrA + nbrB}");


            //// Correction Possible Num2

            //Console.WriteLine("Ecrivez MTN 🦩");

            //string? strA = Console.ReadLine();

            //int intA;

            //int.TryParse(strA, out intA);

            //int.TryParse(Console.ReadLine(), out int intB);
        }
        internal static void ExerciceP140N1()
        {
            Console.WriteLine("Entrez le premier nombre: ");
            int.TryParse(Console.ReadLine(), out int nb1);
            Console.WriteLine("Entrez le deuxieme nombre: ");
            int.TryParse(Console.ReadLine(), out int nb2);

            if (nb2 == 0)
            {
                Console.WriteLine("Division par zero impossible.");
            }
            else
            {
                Console.WriteLine($"Division Entière = {nb1 / nb2}");
                Console.WriteLine($"Modulo = {nb1 % nb2}");
                Console.WriteLine($"Division = {(double)nb1 / nb2}");
            }
        }
        internal static void ExerciceP140N2()
        {
            string BBAN = "594613278495";
            string dixPremier = BBAN.Substring(0, 10);
            long.TryParse(dixPremier, out long intDixPremier);
            string deuxDernier = BBAN.Substring(10);
            long.TryParse(deuxDernier, out long intDeuxDernier);

            if (intDixPremier % 97 == intDeuxDernier)
            {
                Console.WriteLine("OK");
            }
            else if (intDixPremier % 97 == 0 && intDeuxDernier == 97)
            {
                Console.WriteLine("OK");
            }
            else
            {
                Console.WriteLine("KO");
            }
        }
        internal static void ExerciceP140N3()
        {
            string BBAN = "5390-0754-7034";
            string realBBAN = BBAN.Replace("-", "");
            string deuxDernier = realBBAN.Substring(10);
            string newNum = deuxDernier + deuxDernier +  "111400";
            long.TryParse(newNum, out long intnewNum);
            int modu = 98-(int)(intnewNum % 97);
            string IBAN = "BE" + modu + "-" + BBAN;
            Console.WriteLine(IBAN);
        }
        internal static void ExerciseP150N1()
        {
            int n = 25;
            long a = 0;
            long b = 1;

            Console.WriteLine("Les 25 premiers nombre de la suite de Fibonacci: ");

            for (int i = 0;  i < n; i++)
            {
                Console.WriteLine(a);
                long temp = a;
                a = b;
                b += temp;
            }
        }
        internal static void ExerciseP150N2()
        {
            int facto;
            bool parsed;
            long fact = 1;

            do
            {
                Console.WriteLine("Entrez un nombre: ");
                parsed = int.TryParse(Console.ReadLine(), out facto);
            } while (!(parsed && facto >= 0));

            for (int i = 1; i <= facto; i++)
            {
                fact *= i;
            }
            Console.WriteLine($"Le factorielle du nombre {facto} est {fact}");
        }
        internal static void ExerciseP150N3()
        {
            Console.WriteLine("Ecrivez un nombre: ");
            long.TryParse(Console.ReadLine(), out long num);
            long numPremTrou = 0;
            int premNum = 2;

            while (numPremTrou < num)
            {
                bool prem = true;

                for (int i = 2; i < premNum; i++)
                {
                    if (premNum % i == 0)
                    {
                        prem = false;
                        break;
                    }
                }
                if (prem)
                {
                    Console.WriteLine(premNum);
                    numPremTrou++;
                }
                premNum++;
            }
        }
        internal static void ExerciseP150N4()
        {
            for (int i = 1;  i <= 5; i++)
            {
                Console.WriteLine($"Table de multiplication de {i}: ");
                for (int j = 1; j <= 20; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
                Console.WriteLine();
            }
        }
        internal static void ExerciseP150N5()
        {
            for (decimal i = 0; i <= 20 ; i += .1m)
            {
                Console.WriteLine(i);
            }
        }
        internal static void ExerciseP150N6()
        {
            Console.WriteLine("Ecrivez un nombre: ");
            double.TryParse(Console.ReadLine(), out double n);
            double e = 0.0000000001;
            double x = n / 2;
            double y = 0;

            do
            {
                y = n / x;
                x = (x + y) / 2;
            } while (Math.Abs(x - y) > e);

            Console.WriteLine(x);
        }
        internal static void TriABulle()
        {
            int[] nombres = { 4, 7, 6, 9, 1, 3, 2, 10, 5, 8 };

            for (int i = 0; i < nombres.Length - 1; i++)
            {
                for (int j = 0; j < nombres.Length - 1 - i; j++)
                {
                    if (nombres[j] > nombres[j + 1])
                    {
                        int temp = nombres[j];
                        nombres[j] = nombres[j + 1];
                        nombres[j + 1] = temp;
                    }
                }
            }
            foreach (int num in nombres)
            {
                Console.Write(num + " ");
            }
        }
        internal static void Tableau()
        {
            string[,] tableau = new string [4, 4];
            int x = 0, y = 0;

            while (true)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        tableau[i, j] = "|_|";
                        tableau[x, y] = "|X|";
                        Console.Write(tableau[i, j]);
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("Déplacez-vous avec z (haut), q (gauche), s (bat), d (droite): ");
                char.TryParse(Console.ReadLine(), out char input);

                tableau[x, y] = "|_|";

                switch (input)
                {
                    case 'z':
                        if (x > 0)
                        {
                            x--;
                        }
                        break;

                    case 'q':
                        if (y > 0)
                        {
                            y--;
                        }
                        break;

                    case 's':
                        if (x < 3)
                        {
                            x++;
                        }
                        break;

                    case 'd':
                        if (y < 3)
                        {
                            y++;
                        }
                        break;
                }

                tableau[x, y] = "|X|";
            }
        }
        internal static void JeuxPlateau()
        {
            const byte COLUMNS = 7;
            const byte ROWS = 7;
            const byte MONSTERS = 10;

            // Initialisation du tableau de jeu

            string[,] tab = new string[ROWS, COLUMNS];

            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLUMNS; j++)
                {
                    tab[i, j] = "[ ]";
                }
            }


            // Initialisation des monstres

            Random rnd = new Random();

            for (int i = 0; i < MONSTERS; i++)
            {
                tab[rnd.Next(0, ROWS), rnd.Next(0, COLUMNS)] = "[X]";
            }

            // Initialiser le personnage

            byte posY = 0;
            byte posX = 0;

            tab[posY, posX] = "[P]";

            // Initialiser Maison

            tab[ROWS - 1, COLUMNS - 1] = "[*]";

            // Commencer le jeu

            bool isGameOver = false;
            bool isGameWin = false;

            while (!isGameOver && !isGameWin)
            {
                Console.Clear();

                for (int i = 0; i < ROWS; i++)
                {
                    for (int j = 0; j < COLUMNS; j++)
                    {

                        Console.Write(tab[i, j]);

                    }
                    Console.WriteLine();
                }

                ConsoleKey keyPressed = Console.ReadKey().Key;

                tab[posY, posX] = "[ ]";

                switch (keyPressed)
                {
                    case ConsoleKey.Z:
                    case ConsoleKey.UpArrow:
                        if (posY > 0)
                        {
                            posY--;
                        }
                        break;
                    case ConsoleKey.S:
                    case ConsoleKey.DownArrow:
                        if (posY < ROWS - 1)
                        {
                            posY++;
                        }
                        break;
                    case ConsoleKey.Q:
                    case ConsoleKey.LeftArrow:
                        if (posX > 0)
                        {
                            posX--;
                        }
                        break;
                    case ConsoleKey.D:
                    case ConsoleKey.RightArrow:
                        if (posX < COLUMNS - 1)
                        {
                            posX++;
                        }
                        break;
                }

                if (tab[posY, posX] == "[X]")
                {
                    isGameOver = true;
                }
                else if (tab[posY, posX] == "[*]")
                {
                    isGameWin = true;
                }

                tab[posY, posX] = "[P]";
            }

            if (isGameWin)
            {
                Console.WriteLine("Eh bah franchemeing je m'y attendez pas ! 🍉");
            }
            else
            {
                Console.WriteLine("BOOOUH T NULL ! 👎🏼");
            }
        }
        internal static void ExerciseP173N1()
        {
            Point?[,] matricePoints = new Point?[5, 5];
            
            for (int i = 0; i < matricePoints.GetLength(0); i++)
            {
                Point p = new Point();
                p.x = i + 1;
                p.y = i + 1;

                matricePoints[i, i] = p;
            }

            for (int i = 0; i < matricePoints.GetLength(0); i++)
            {
                for (int j = 0; j < matricePoints.GetLength(1); j++)
                {
                    if (matricePoints[i, j] is not null)
                    {
                        Point p = (Point) matricePoints[i, j];

                        Console.Write($"({matricePoints[i, j]?.x}, {p.y})");
                    }
                    else
                    {
                        Console.Write("\t");
                    }
                }

                Console.WriteLine();
            }
        }
    }
}
