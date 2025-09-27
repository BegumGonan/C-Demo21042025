using Demo_Proprietes.Models;

namespace Demo_Proprietes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personne p1 = new Personne();
            p1.Nom = "   legrain      ";
            p1.Prenom = "Samuel";
            p1.DateNaissance = new DateOnly(1987, 9, 27);

            Console.WriteLine($"Bonjour, je suis {p1.Prenom} {p1.Nom}.");
            Console.WriteLine($"Je suis agé de {p1.Age} ans.");
        }
    }
}
