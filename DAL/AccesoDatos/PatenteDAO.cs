using BE;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class PatenteDAO
    {
        public void Agregar(Patente patente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("INSERT INTO Patente (nombre, dvh, eliminar) VALUES (@Nombre, @DVH, @Eliminar)");
                datos.SetearParametro("@Nombre", patente.nombre);
                datos.SetearParametro("@DVH", patente.dvh);
                datos.SetearParametro("@Eliminar", patente.eliminar);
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
                    UPDATE DvVertical SET dvvPatente = @DVV 
                ELSE 
                    INSERT INTO DvVertical (dvvPatente) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Modificar(Patente patente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Patente SET nombre = @Nombre, dvh = @DVH WHERE idPatente = @IdPatente");
                datos.SetearParametro("@Nombre", patente.nombre);
                datos.SetearParametro("@DVH", patente.dvh);
                datos.SetearParametro("@IdPatente", patente.idPatente);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
