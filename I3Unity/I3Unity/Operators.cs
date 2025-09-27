using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace I3Unity
{
    internal class Operators
    {
        internal static void Ternaire()
        {
            string prenom;
            char sex = 'F';

            #region ifStatement

            if (sex == 'F')
            {
                prenom = "Louise";
            }
            else if (sex == 'M')
            {
                prenom = "Gavin";
            }
            else
            {
                prenom = "Andre";
            }

                #endregion

                #region Ternaire

                prenom = sex == 'F' ? "Louise" : sex == 'M' ? "Gavin" : "Andre";

            #endregion
        }
    }
}
