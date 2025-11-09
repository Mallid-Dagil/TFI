using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class FamiliaPatenteMaper
    {
        public List<FamiliaPatente> ObtenerTodo()
        {
            List<FamiliaPatente> lista = new List<FamiliaPatente>();
            Conexion conexion = new Conexion();

            try
            {
                conexion.SetearConsulta("SELECT * FROM FamiliaPatente");
                conexion.EjecutarLectura();
                
                while (conexion.Lector.Read())
                {
                    FamiliaPatente familiaPatente = new FamiliaPatente();
                    familiaPatente.idFamiliaPatente = (int)conexion.Lector["idFamiliaPatente"];
                    familiaPatente.familia = new Familia();
                    familiaPatente.familia.idFamilia = (int)conexion.Lector["idFamilia"];
                    familiaPatente.patente = new Patente();
                    familiaPatente.patente.idPatente = (int)conexion.Lector["idPatente"];
                    familiaPatente.dvh = conexion.Lector["dvh"].ToString();
                    familiaPatente.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(familiaPatente);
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

        public List<int> ObtenerPatentesPorFamilia(int idFamilia)
        {
            List<int> patentes = new List<int>();
            Conexion conexion = new Conexion();

            try
            {
                conexion.SetearConsulta("SELECT idPatente FROM FamiliaPatente WHERE idFamilia = @idFamilia AND eliminar = 0");
                conexion.SetearParametro("@idFamilia", idFamilia);
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    patentes.Add((int)conexion.Lector["idPatente"]);
                }
                return patentes;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public FamiliaPatente ObtenerPorFamiliaYPatente(int idFamilia, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT idFamiliaPatente, idFamilia, idPatente, eliminar, dvh
            FROM FamiliaPatente
            WHERE idFamilia = @idFamilia AND idPatente = @idPatente");

                datos.SetearParametro("@idFamilia", idFamilia);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    return new FamiliaPatente
                    {
                        idFamiliaPatente = (int)datos.Lector["idFamiliaPatente"],
                        familia = new Familia { idFamilia = (int)datos.Lector["idFamilia"] },
                        patente = new Patente { idPatente = (int)datos.Lector["idPatente"] },
                        eliminar = (bool)datos.Lector["eliminar"],
                        dvh = datos.Lector["dvh"].ToString()
                    };
                }

                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public string ObtenerDVV(string tabla)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta($"SELECT TOP 1 dvv{tabla} AS dvv FROM DvVertical");
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return datos.Lector["dvv"].ToString();

                return "";
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
