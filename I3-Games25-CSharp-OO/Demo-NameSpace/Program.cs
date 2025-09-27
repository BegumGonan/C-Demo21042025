using Demo_NameSpace.Inventaire;

namespace Demo_NameSpace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Inventaire.Item objetInventaire = new Inventaire.Item();
            Item objetInventaire = new Item();
            objetInventaire.nom = "Pépite";
            objetInventaire.value = 5000;
            Console.WriteLine($"Dans mon sac, j'ai une {objetInventaire.nom} de {objetInventaire.value} Pokédollars!");
        }
    }
}