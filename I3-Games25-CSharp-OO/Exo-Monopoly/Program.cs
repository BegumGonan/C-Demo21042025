using Exo_Monopoly.Models;
using Exo_Monopoly.Enums;

namespace Exo_Monopoly
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Case[] cases =
            {
                //new Case("Case Départ"),
                new CasePropriete("Patio", Couleurs.Marrons, 20),
                new CasePropriete("Accueil", Couleurs.Marrons, 23),
                new CasePropriete("Ascenceur Gauche", Couleurs.BleuCiel, 26),
                new CasePropriete("Ascenceur Droit", Couleurs.BleuCiel, 26),
                new CasePropriete("Toilette RDC", Couleurs.BleuCiel, 30),
                //new Case("Prison"),
                new CasePropriete("Couloir 4éme Etage", Couleurs.Violet, 32),
                new CasePropriete("Couloir 5éme Etage", Couleurs.Violet, 32),
                new CasePropriete("Toilette 5éme Etage", Couleurs.Violet, 38),
                new CasePropriete("Classe des WAD", Couleurs.Orange, 42),
                new CasePropriete("Classe des WEB", Couleurs.Orange, 42),
                new CasePropriete("Classe des Games", Couleurs.Orange, 48),
                //new Case("Parc Gratuit"),
                new CasePropriete("Bureau Sonia", Couleurs.Bleu, 56),
                new CasePropriete("Bureau Nicole", Couleurs.Bleu, 56),
                new CasePropriete("Bureau Laure", Couleurs.Bleu, 60),
            };

            Jeu monopoly = new Jeu(cases);

            Console.WriteLine($"Votre plateau compte {monopoly.Plateau.Length} cases.");

            int nbJoueurs;

            do Console.WriteLine("Combien de joueurs jouent? (entre 2 et 6)");
            while (!int.TryParse(Console.ReadLine(), out nbJoueurs) || nbJoueurs < 2 || nbJoueurs > 6);

            do
            {
                Console.WriteLine($"Joueur, veuillez indiquer votre nom: ");
                string userName = Console.ReadLine();

                Console.WriteLine("Veuillez choisir un pion:");
                string[] pionNames = Enum.GetNames<Pions>();
                //Pions[] pions = Enum.GetValues<Pions>();

                foreach (string pionName in pionNames)
                {
                    Console.WriteLine($"\t- {pionName}");
                }
                Console.WriteLine("Quel pion choisissez-vous?");
                string userInput = Console.ReadLine();
                Pions choice = Enum.Parse<Pions>(userInput);

                monopoly.AjouterJoueur(userName, choice); 

            } while (monopoly.Joueurs.Length < nbJoueurs);

            int tourJoueur = 0;
            while (tourJoueur < 40)
            {
                Joueur joueurCourrant = monopoly.Joueurs[tourJoueur % monopoly.Joueurs.Length];
                Case caseCourrante = monopoly[joueurCourrant.Position];

                //Traitement du tour

                Console.WriteLine($"Le joueur {joueurCourrant.Nom} avec le pion {joueurCourrant.Pion} se trouve à la case {caseCourrante.Nom}");
                caseCourrante.RetirerVisiteur(joueurCourrant);

                CasePropriete caseProp;
                if (caseCourrante is CasePropriete)
                {
                    caseProp = (CasePropriete)caseCourrante;
                    Console.WriteLine($"C'est une propriété, appartenant à {((caseProp.Proprietaire is null)? "personne" : $"{caseProp.Proprietaire.Nom} ({caseProp.Proprietaire.Pion})")}");
                }

                bool isDouble = joueurCourrant.Avancer();
                caseCourrante = monopoly[joueurCourrant.Position];
                caseCourrante.AjouterVisiteur(joueurCourrant);

                while (isDouble)
                {
                    Console.WriteLine("Super! Un double!");
                    Console.WriteLine($"Le joueur {joueurCourrant.Nom} avec le pion {joueurCourrant.Pion} se trouve à la case {caseCourrante.Nom}");

                    if (caseCourrante is CasePropriete)
                    {
                        caseProp = (CasePropriete)caseCourrante;
                        Console.WriteLine($"C'est une propriété, appartenant à {((caseProp.Proprietaire is null) ? "personne" : $"{caseProp.Proprietaire.Nom} ({caseProp.Proprietaire.Pion})")}");
                    }

                    caseCourrante.RetirerVisiteur(joueurCourrant);
                    isDouble = joueurCourrant.Avancer();
                    caseCourrante = monopoly[joueurCourrant.Position];
                    caseCourrante.AjouterVisiteur(joueurCourrant);
                }

                Console.WriteLine($"Le joueur {joueurCourrant.Nom} avec le pion {joueurCourrant.Pion} se trouve à la case {caseCourrante.Nom}");

                //Fin traitement

                tourJoueur++;
            }

        }
    }
}
