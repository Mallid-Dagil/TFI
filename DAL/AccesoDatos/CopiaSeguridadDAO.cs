using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class CopiaSeguridadDAO
    {
        public void GenerarCopiaSeguridad(string ruta1, string ruta2)
        {
            Conexion datos = new Conexion();

            try
            {
                string query = "BACKUP DATABASE RECINTO " +
                    $"TO DISK = '{ruta1}', " +
                    $"   DISK = '{ruta2}' " +
                    "WITH INIT, FORMAT, NAME = 'Backup en dos partes';";
                datos.SetearConsulta(query);
                datos.EjecutarAccion();


            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void RestaurarCopiaSeguridad(string ruta1, string ruta2)
        {
            Conexion datos = new Conexion();
            try
            {
                string query =
                    "USE master; " + 
                    "ALTER DATABASE Recinto SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                    $"RESTORE DATABASE Recinto FROM DISK = '{ruta1}', DISK = '{ruta2}' WITH REPLACE; " +
                    "ALTER DATABASE Recinto SET MULTI_USER;";

                datos.SetearConsulta(query);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
