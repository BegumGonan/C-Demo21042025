using Demo_Heritage.Models;

namespace Demo_Heritage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Forme f = new Forme("Rouge", 2);

            Rectangle r = new Rectangle()
            {
                Color = "Jaune",
                Largeur = 3,
                Longueur = 5,
                BorderWidth = 3
            };
            Cercle c = new Cercle()
            {
                Color = "Vert",
                Rayon = 5,
                BorderWidth= 3
            };
            Carre c2 = new Carre()
            {
                Color = "Bleu",
                Longueur = 5,
                Largeur = 5,
                BorderWidth = 2
            };
        }
    }
}
