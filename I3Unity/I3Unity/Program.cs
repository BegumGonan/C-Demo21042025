using System;
using System.Collections;
using I3Unity;

Console.OutputEncoding = System.Text.Encoding.UTF8; //Pour faire des emojis dans la console

//EXERCICE P. 106
//Exos.ExerciceP106();

// ========================================================================================

// IF / ELSE IF / ELSE

//string? strA = Console.ReadLine();

//bool isConverted = int.TryParse(strA, out int result);

//if (isConverted)
//{
//    Console.WriteLine($"Valeur Convertie: {result}");
//}
//else
//{
//    Console.WriteLine("Valeur non-convertible");
//}



//int age = 12;

//if (age >= 14)
//{
//    Console.WriteLine("Allowed.");
//}
//else
//{
//    Console.WriteLine("Not Allowed.");
//}



//int anciennete = 3;

//if (anciennete < 5)
//{
//    Console.WriteLine("Junior");
//}
//else if (anciennete >= 5 && anciennete < 10)
//{
//    Console.WriteLine("Medior");
//}
//else
//{
//    Console.WriteLine("Senior");
//}



//int age = 13;

//bool parentControl = true;

//if (age >= 14 || parentControl)
//{
//    Console.WriteLine("Allowed");
//}
//else
//{
//    Console.WriteLine("Not Allowed");
//}



//bool aMangeCoca = true;
//bool aMangeMentos = true;

//if (aMangeCoca ^ aMangeMentos)
//{
//    Console.WriteLine("Lesgo tout roule.");
//}
//else
//{
//    Console.WriteLine("MORT ☠️");
//}


// SWITCH

//string statut = "CPAS";

//switch (statut)
//{
//    case "CPAS":
//        Console.WriteLine("Est au CPAS.");
//        break;
//    case "MUT":
//        Console.WriteLine("Est a la mutuel.");
//        break;
//    case "FOR":
//        Console.WriteLine("Est au Forem.");
//        break;
//    default:
//        break;
//}



//string statut = "CPAS";

//switch (statut)
//{
//    case "CPAS":
//    case "FOR":
//        Console.WriteLine("Est pas malade.");
//        break;
//    case "MUT":
//        Console.WriteLine("Est malade.");
//        break;
//    default:
//        break;
//}



//int statut = 18;

//switch (statut)
//{
//    case < 18:
//        Console.WriteLine("Mineur.");
//        break;
//    case < 77:
//        Console.WriteLine("Peut jouer au puzzle.");
//        break;
//    default:
//        Console.WriteLine("Ennui total copaign.");
//        break;
//}


//EXERCICE P. 116
//Exos.ExerciceP116();


// ========================================================================================

// TERNAIRE

//int age = 12;
//string statut;

//if (age > 18)
//{
//    statut = "Mineur";
//}
//else
//{
//    statut = "Majeur";
//}

//string statutTernaire = age < 18 ? "Mineur" : "Majeur";
//Console.WriteLine(statutTernaire); //Console.WriteLine("Est " + (age < 18 ? "Mineur" : "Majeur");



//char sex = 'M';

//string prenom = sex == 'M' ? "Patoche" : sex == 'F' ? "Sam" : "Claude";
//Console.WriteLine(prenom);


// ========================================================================================

// COALESCE

//string? pseudo = "Hakimator"; //ou null
//string? prenom = "Hakim"; // ou null
//string? nom = "Ator"; // ou null

//pseudo ??= prenom;

//string valeurAffichage = pseudo ?? prenom ?? nom;

//Console.WriteLine(valeurAffichage);

// ========================================================================================

// EXERCICE TEAMS 1
//Exos.Calculatrice();

// ========================================================================================

// OPERATOR

//Console.WriteLine("Entrez votre prénom: ");
//string? AskedFirstName = Console.ReadLine();
//string DefaultValue = "Monique";

//string FinalFirstName = AskedFirstName ?? DefaultValue;
//Console.WriteLine($"Votre prénom est {FinalFirstName}.");


//string? value = null;
//if (value is null)
//{
//    Console.WriteLine("Value est null.");
//}
//else if (value is not null)
//{
//    Console.WriteLine("Value est pas null.");
//}


//object value = 12;

//if (value is int)
//{
//    int intValue = (int)value;
//    Console.WriteLine("INT");
//}
//else if (value is long longValue)
//{
//    Console.WriteLine("LONG");
//}
//else if (value is float floatValue)
//{
//    Console.WriteLine("FLOAT");
//}


//object o = 12;
//int? intValue = o as int?;
//Console.WriteLine(intValue);


//int a = int.MaxValue;
//a = checked(a + 10);
//Console.WriteLine(a);

//EXERCICE P 140
//Exos.ExerciceP140N1();
//Exos.ExerciceP140N2();
//Exos.ExerciceP140N3();

// ========================================================================================

//// BOUCLE WHILE

//int i = 0;

//while (i < 10)
//{
//    i++;
//}

//// BOUCLE FOR

//for (int i = 0; i < 10; i++)
//{
//}

//// BOUCLE DO WHILE

//int choice = 0;

//do
//{
//    Console.WriteLine("1. Continuer");
//    Console.WriteLine("0. Sortir");
//    choice = int.Parse(Console.ReadLine());
//} while (choice == 1);

//    Console.WriteLine("Fin process.");

//// BOUCLE FOREACH

//List<int> list = new List<int>();
//int[] tab = { 1, 2, 3, 4, 5 };

//foreach (int nbr in tab)
//{
//    Console.WriteLine(nbr);
//}

//for (int i = 0; i < tab.Length; i++)
//{

//}

//for (int i = tab.Length - 1; i >= 0; i--)
//{

//}

//string test = "Bonjour";

//foreach (char ch in test)
//{
//    Console.WriteLine(ch);
//}

// ========================================================================================

//// LES TABLEAUX

//string[] semaine = { "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi", "dimanche" };

//string[] saison = new string[4];

//int[] ints = { 0, 1, 2, 3 };

//Console.WriteLine(semaine[2]);

//saison[0] = "printemps";
//saison[1] = "été";
//saison[2] = "automne";
//saison[3] = "hiver";

//Console.WriteLine(saison[3]);
//Console.WriteLine(saison[2]);

//saison[3] = semaine[1];
//saison[2] = ints[1].ToString();

//Console.WriteLine(saison[1]);
//Console.WriteLine(saison[3]);
//Console.WriteLine(saison[2]);

//foreach (string jour in semaine)
//{
//    Console.WriteLine(jour);
//}
//for (int i = 0; i < semaine.Length; i++)
//{
//    if (i < semaine.Length - 2)
//    {
//        Console.WriteLine($"{semaine[i]}: est un jour ouvrable");
//    }
//    else
//    {
//        Console.WriteLine($"{semaine[i]}: est un jour du weekend");
//    }
//}

//// LES TABLEAUX A X DIMENSIONS

//string[,] plateau = new string[3, 3];

//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 3 ; j++)
//    {
//        plateau[i, j] = "|_|";
//    }
//}

//plateau[1, 1] = "|X|";
//plateau[2, 2] = "|O|";

//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 3; j++)
//    {
//        Console.Write(plateau[i, j]);
//    }
//    Console.WriteLine();
//}

// ===============================

//int[][] ints = new int[3][];
//ints[0] = new int[4];
//ints[1] = new int[2];
//ints[2] = new int[7];
//int compteur = 0;

//for (int i = 0; i < ints.Length; i++)
//{
//    for (int j = 0; j < ints[i].Length; j++)
//    {
//        ints[i][j] = compteur;
//        compteur++;
//    }
//}

//for (int i = 0; i < ints.Length; i++)
//{
//    for (int j = 0; j < ints[i].Length; j++)
//    {
//        Console.Write($"|{ints[i][j]}|");
//    }
//    Console.WriteLine();
//}

// ========================================================================================

//// COLLECTION

//ArrayList list = new ArrayList();

//list.Add(2);
//list.Add("2");
//list.Add(new object());

//foreach (dynamic i in list)
//{
//    Console.WriteLine(i);
//}

//// HASHTABLE

//Hashtable hashtable = new Hashtable();

//hashtable.Add(1, "Lundi");
//hashtable.Add("objet", new object());
//hashtable.Add("1", new object());

//Console.WriteLine(hashtable[1]);
//Console.WriteLine(hashtable["objet"]);
//Console.WriteLine(hashtable["1"]);

//foreach (DictionaryEntry item in hashtable)
//{
//    Console.WriteLine($"{item.Key} - {item.Value}");
//}

// ========================================================================================

//// LES STRUCTURES

//Position posGentil = new Position();

//posGentil.X = 2;
//posGentil.Y = 3;

//Position posMechant = new Position();

//posMechant.X = 6;
//posMechant.Y = 5;

//public struct Position
//{
//    public int X;
//    public int Y;
//}







//EXERCICE
//Exos.ExerciseP150N1();
//Exos.ExerciseP150N2();
//Exos.ExerciseP150N3();
//Exos.ExerciseP150N4();
//Exos.ExerciseP150N5();
//Exos.ExerciseP150N6();
//Exos.TriABulle();
//Exos.Tableau();
//Exos.JeuxPlateau();

//Exos.ExerciseP173N1();
//public struct Point
//{
//    public int x, y;
//}

