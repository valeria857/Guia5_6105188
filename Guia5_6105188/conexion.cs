using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Guia5_6105188
{
    internal class conexion
    {
        //parametro para la cadena de conexion
        public string servidor, usuario, clave, db;
        public string cadena;
        //funcion que detendra la cadena de conexion
        public void conec()
        {
            servidor = ".\\SQLEXPRESS";
            db = "BD_Avanzada";
            usuario = "sa";
            clave = "12345";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
