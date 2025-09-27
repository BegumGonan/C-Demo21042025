using Demo_Interface_Exceptions_Delegues.Enums;
using Demo_Interface_Exceptions_Delegues.Interfaces;
using Demo_Interface_Exceptions_Delegues.Structures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Interface_Exceptions_Delegues.Models
{
    internal class Poule : IPoule
    {
        private Position _emplacement;

        private readonly string _nom;

        public string Nom
        {
            get
            {
                return _nom;
            }
        }

        public Poule(string nomDeLaPoule)
        {
            _nom = nomDeLaPoule;
            _emplacement = new Position();
            _emplacement.x = 0;
            _emplacement.y = 0;
        }

        public Position Avancer(int distance, DIRECTION direction)
        {
            switch (direction)
            {
                case DIRECTION.Avant:
                    _emplacement.x += distance;
                    break;
                case DIRECTION.Arriere:
                    _emplacement.x -= distance;
                    break;
                case DIRECTION.Haut:
                    _emplacement.y += distance;
                    break;
                case DIRECTION.Bas:
                    _emplacement.y -= distance;
                    break;
                default:
                    throw new Exception("Cette direction n'est pas permise.");
            }
            return _emplacement;
        }
    }
}
