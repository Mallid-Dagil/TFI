using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class FamiliaDAO
    {
        public void Agregar(Familia familia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("INSERT INTO Familia (nombre, dvh, eliminar) VALUES (@Nombre, @DVH, @Eliminar)");
                datos.SetearParametro("@Nombre", familia.nombre);
                datos.SetearParametro("@DVH", familia.dvh);
                datos.SetearParametro("@Eliminar", familia.eliminar);
                datos.EjecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                IF EXISTS (SELECT 1 FROM DvVertical) 
                    UPDATE DvVertical SET dvvFamilia = @DVV 
                ELSE 
                    INSERT INTO DvVertical (dvvFamilia) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Eliminar(int idFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Familia SET eliminar = 1 WHERE idFamilia = @idFamilia");
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        //Obtener Patentes 
        public List<Patente> ObtenerPatentes(int idFamilia)
        {
            List<Patente> lista = new List<Patente>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(
                    "SELECT P.idPatente, P.nombre, P.dvh, P.eliminar " +
                    "FROM FamiliaPatente FP " +
                    "INNER JOIN Patente P ON FP.idPatente = P.idPatente " +
                    "WHERE FP.idFamilia = @idFamilia AND P.eliminar = 0"
                );
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Patente pat = new Patente();
                    pat.idPatente = (int)datos.Lector["idPatente"];
                    pat.nombre = (string)datos.Lector["nombre"];
                    pat.dvh = (string)datos.Lector["dvh"];
                    pat.eliminar = (bool)datos.Lector["eliminar"];
                    lista.Add(pat);
                }
                return lista;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idFamilia, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Familia SET dvh = @dvh WHERE idFamilia = @idFamilia");
                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
