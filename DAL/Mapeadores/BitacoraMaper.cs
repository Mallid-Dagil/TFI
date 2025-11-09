using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class BitacoraMaper
    {
        public List<Bitacora> ObtenerTodo()
        {
            List<Bitacora> lista = new List<Bitacora>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta(@"
                SELECT b.idBitacora, b.fechaHora, b.detalle, b.criticidad, b.dvh, 
                       u.idUsuario, u.nombre, u.apellido
                FROM Bitacora b
                LEFT JOIN Usuario u ON b.idUsuario = u.idUsuario");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Bitacora bitacora = new Bitacora();
                    bitacora.idBitacora = (int)conexion.Lector["idBitacora"];
                    bitacora.fechaHora = (DateTime)conexion.Lector["fechaHora"];
                    bitacora.detalle = (string)conexion.Lector["detalle"];
                    bitacora.criticidad = (int)conexion.Lector["criticidad"];
                    bitacora.dvh = (string)conexion.Lector["dvh"];

                    if (conexion.Lector["idUsuario"] != DBNull.Value)
                    {
                        Usuario usuario = new Usuario();
                        usuario.idUsuario = (int)conexion.Lector["idUsuario"];
                        usuario.nombre = (string)conexion.Lector["nombre"];
                        usuario.apellido = (string)conexion.Lector["apellido"];
                        bitacora.usuario = usuario;
                    }
                    else
                    {
                        bitacora.usuario = null; // No hay usuario
                    }

                    lista.Add(bitacora);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public List<Bitacora> Buscar(DateTime? desde, DateTime? hasta, string usuario, int? criticidad)
        {
            List<Bitacora> lista = new List<Bitacora>();
            Conexion conexion = new Conexion();

            try
            {
                string query = @"
            SELECT b.idBitacora, b.fechaHora, b.detalle, b.criticidad, b.dvh, 
                   u.idUsuario, u.nombre, u.apellido
            FROM Bitacora b
            LEFT JOIN Usuario u ON b.idUsuario = u.idUsuario
            WHERE 1=1";  // truco: arranca siempre verdadero

                if (desde.HasValue)
                    query += " AND b.fechaHora >= @Desde";
                if (hasta.HasValue)
                    query += " AND b.fechaHora <= @Hasta";
                if (!string.IsNullOrEmpty(usuario))
                    query += " AND (u.nombre LIKE @Usuario OR u.apellido LIKE @Usuario)";
                if (criticidad.HasValue)
                    query += " AND b.criticidad = @Criticidad";

                conexion.SetearConsulta(query);

                if (desde.HasValue)
                    conexion.SetearParametro("@Desde", desde.Value);
                if (hasta.HasValue)
                    conexion.SetearParametro("@Hasta", hasta.Value);
                if (!string.IsNullOrEmpty(usuario))
                    conexion.SetearParametro("@Usuario", "%" + usuario + "%");
                if (criticidad.HasValue)
                    conexion.SetearParametro("@Criticidad", criticidad.Value);

                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Bitacora bitacora = new Bitacora();
                    bitacora.idBitacora = (int)conexion.Lector["idBitacora"];
                    bitacora.fechaHora = (DateTime)conexion.Lector["fechaHora"];
                    bitacora.detalle = (string)conexion.Lector["detalle"];
                    bitacora.criticidad = (int)conexion.Lector["criticidad"];
                    bitacora.dvh = (string)conexion.Lector["dvh"];

                    if (conexion.Lector["idUsuario"] != DBNull.Value)
                    {
                        Usuario user = new Usuario
                        {
                            idUsuario = (int)conexion.Lector["idUsuario"],
                            nombre = (string)conexion.Lector["nombre"],
                            apellido = (string)conexion.Lector["apellido"]
                        };
                        bitacora.usuario = user;
                    }

                    lista.Add(bitacora);
                }
                return lista;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

    }
}
