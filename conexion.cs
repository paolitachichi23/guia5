using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guia5_Paola
{
    internal class conexion
    {
        public string servidor, db;
        public string cadena;


        public void conec()
        {
            servidor = "DESKTOP-CC30LNJ\\SQLEXPRESS";
            db = "Libreria_3557687";
            cadena = @"Data Source=localhost;Initial Catalog=Libreria_3557687;Integrated Security=True";
        }
    }
}
