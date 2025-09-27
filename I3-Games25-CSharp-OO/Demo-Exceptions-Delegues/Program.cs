using Demo_Interface_Exceptions_Delegues.Models;
using Demo_Interface_Exceptions_Delegues.Enums;
using Demo_Interface_Exceptions_Delegues.Structures;

namespace Demo_Interface_Exceptions_Delegues
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Poule Lava = new Poule("Lava");

            Position emplacementDeMaPoule = Lava.Avancer(4, DIRECTION.Avant);

            Console.WriteLine($"Ma poule se trouve désormais à l'emplacement x: {emplacementDeMaPoule.x} - y: {emplacementDeMaPoule.y}");
        }
    }
}
