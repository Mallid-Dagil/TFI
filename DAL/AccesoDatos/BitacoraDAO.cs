using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class BitacoraDAO
    {
        public void Agregar (Bitacora bitacora)
        {
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(@"
            INSERT INTO Bitacora (fechaHora, detalle, criticidad, idUsuario, dvh)
            VALUES (@FechaHora, @Detalle, @Criticidad, @IdUsuario, @DVH)");

                datos.SetearParametro("@FechaHora", bitacora.fechaHora);
                datos.SetearParametro("@Detalle", bitacora.detalle);
                datos.SetearParametro("@Criticidad", bitacora.criticidad);

                // Manejo de NULL en idUsuario
                if (bitacora.usuario != null && bitacora.usuario.idUsuario > 0)
                    datos.SetearParametro("@IdUsuario", bitacora.usuario.idUsuario);
                else
                    datos.SetearParametro("@IdUsuario", DBNull.Value);

                datos.SetearParametro("@DVH", bitacora.dvh);

                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
        public void ActualizarDVV(string dvv)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                IF EXISTS (SELECT 1 FROM DvVertical) 
                    UPDATE DvVertical SET dvvBitacora = @DVV 
                ELSE 
                    INSERT INTO DvVertical (dvvBitacora) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

    }
}
