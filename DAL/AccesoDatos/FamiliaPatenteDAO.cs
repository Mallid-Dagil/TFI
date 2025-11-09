using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class FamiliaPatenteDAO
    {
        public int Agregar(FamiliaPatente familiaPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            INSERT INTO FamiliaPatente (idFamilia, idPatente, eliminar, dvh)
            OUTPUT INSERTED.idFamiliaPatente
            VALUES (@IdFamilia, @IdPatente, @Eliminar, NULL)");

                datos.SetearParametro("@IdFamilia", familiaPatente.familia.idFamilia);
                datos.SetearParametro("@IdPatente", familiaPatente.patente.idPatente);
                datos.SetearParametro("@Eliminar", familiaPatente.eliminar);

                return Convert.ToInt32(datos.EjecutarEscalar());
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Eliminar(int idFamilia, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            UPDATE FamiliaPatente 
            SET eliminar = 1 
            WHERE idFamilia = @idFamilia AND idPatente = @idPatente");
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool ExistePatenteEnOtraFamilia(int idPatente, int idFamiliaActual)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT COUNT(*) 
            FROM FamiliaPatente 
            WHERE idPatente = @idPatente 
              AND idFamilia <> @idFamiliaActual
              AND eliminar = 0
        ");
                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idFamiliaActual", idFamiliaActual);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector[0]) > 0;

                return false;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }



        public void ActualizarDVV(string tabla, string dvv)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                IF EXISTS (SELECT 1 FROM DvVertical) 
                    UPDATE DvVertical SET dvvFamiliaPatente = @DVV 
                ELSE 
                    INSERT INTO DvVertical (dvvFamiliaPatente) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idFamilia, int idPatente, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE FamiliaPatente SET dvh = @dvh WHERE idFamilia = @idFamilia AND idPatente = @idPatente");
                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idFamiliaPatente, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            UPDATE FamiliaPatente 
            SET dvh = @dvh 
            WHERE idFamiliaPatente = @idFamiliaPatente");

                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idFamiliaPatente", idFamiliaPatente);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
