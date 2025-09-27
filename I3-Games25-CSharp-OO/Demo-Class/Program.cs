using Demo_Class.Models;

namespace Demo_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Voiture maFerrari = new Voiture()
            {
                couleur = "Rouge",
                immatriculation = "2-ABC-123",
                nbRoues = 4,
            };

            Voiture laFraise = maFerrari;

            Console.WriteLine($"Voici ma voiture {maFerrari.couleur}, immatrucilée {maFerrari.immatriculation}.");

            Console.WriteLine($"Voici la voiture de mon fils {laFraise.couleur}, immatrucilée {laFraise.immatriculation}.");

            Console.WriteLine($"Je roule à pleine viteszse avec les {maFerrari.nbRoues} roues de ma voiture!");

            Console.WriteLine($"BOOMM!");

            maFerrari.nbRoues--;

            Console.WriteLine($"Ma voiture a maintenant {maFerrari.nbRoues} roues...");

            Console.WriteLine($"La voiture de mon fils a maintenant {maFerrari.nbRoues} roues...");
        }
    }
}
