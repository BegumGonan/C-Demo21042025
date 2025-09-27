using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Heritage.Models
{
    internal class Cercle : Forme
    {
        private int _rayon;

        public int Rayon
        {
            get
            {
                return _rayon;
            }
            set
            {
                _rayon = (value < 0) ? -value : value;
            }
        }
    }
}