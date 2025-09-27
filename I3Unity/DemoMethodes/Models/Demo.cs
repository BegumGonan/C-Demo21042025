using System;

namespace DemoMethodes.Models
{
    public struct Demo
    {
        //1
        public void DireBonjour()
        {
            Console.WriteLine($"Bonjour!");
        }

        //2
        public string RecupererDireBonjour()
        {
            return $"Bonjour!";
        }

        //3
        public double Addition(double a, double b)
        {
            return a + b;
        }

        //6
        public void DireBonjourA(string expediteur, string? destinataire = null)
        {
            if (destinataire == null)
            {
                Console.WriteLine($"{expediteur} dit bonjour.");
            }
            else
            {
                Console.WriteLine($"{expediteur} dit bonjour à {destinataire}.");
            }
        }

        //7.1
        public void PassageParValeur(int valeur)
        {
            Console.WriteLine($"[Méthode PPV] Valeur: {valeur}");
            valeur = 42;
            Console.WriteLine($"[Méthode PPV] Valeur: {valeur}");
        }

        //7.2
        public void PassageParReference(object[] obj)
        {
            Console.WriteLine($"[Méthode PPV] Valeur: {obj[0]}");
            obj[0] = 42;
            Console.WriteLine($"[Méthode PPV] Valeur: {obj[0]}");
        }

    }
}
