using Demo_Interface_Exceptions_Delegues.Enums;
using Demo_Interface_Exceptions_Delegues.Structures;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Demo_Interface_Exceptions_Delegues.Interfaces
{
    internal interface IPoule
    {
        string Nom {get;}

        Position Avancer(int distance, DIRECTION direction);
    }
}
