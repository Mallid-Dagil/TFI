using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class PatenteMaper
    {
        public List<Patente> ObtenerTodo()
        {
            List<Patente> lista = new List<Patente>();
            Conexion conexion = new Conexion();

            try
            {
                conexion.SetearConsulta("SELECT * FROM Patente WHERE eliminar = 0");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Patente patente = new Patente();
                    patente.idPatente = (int)conexion.Lector["idPatente"];
                    patente.nombre = (string)conexion.Lector["nombre"];
                    patente.dvh = (string)conexion.Lector["dvh"];
                    patente.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(patente);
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

        public Patente ObtenerPorId(int idPatente)
        {
            Patente patente = null;
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta("SELECT idPatente, nombre, dvh, eliminar FROM Patente WHERE idPatente = @id");
                datos.SetearParametro("@id", idPatente);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    patente = new Patente();
                    patente.idPatente = (int)datos.Lector["idPatente"];
                    patente.nombre = datos.Lector["nombre"].ToString();
                    patente.dvh = datos.Lector["dvh"].ToString();
                    patente.eliminar = (bool)datos.Lector["eliminar"];
                }

                return patente;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Patente> ObtenerPatentesPorFamilia(int idUsuario)
        {
            List<Patente> lista = new List<Patente>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(@"
                SELECT DISTINCT P.idPatente, P.nombre, P.dvh, P.eliminar
                FROM UsuarioFamilia UF
                INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                INNER JOIN Patente P ON FP.idPatente = P.idPatente
                WHERE UF.idUsuario = @idUsuario 
                  AND UF.eliminar = 0
                  AND FP.eliminar = 0
                  AND P.eliminar = 0");

                datos.SetearParametro("@idUsuario", idUsuario);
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

        public List<Patente> ObtenerPatentesDirectas(int idUsuario)
        {
            List<Patente> lista = new List<Patente>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(@"
                SELECT P.idPatente, P.nombre, P.dvh, P.eliminar 
                FROM UsuarioPatente UP
                INNER JOIN Patente P ON UP.idPatente = P.idPatente
                WHERE UP.idUsuario = @idUsuario 
                  AND UP.eliminar = 0
                  AND P.eliminar = 0");

                datos.SetearParametro("@idUsuario", idUsuario);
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

        public Patente ObtenerPorNombre(string nombreEncriptado)
        {
            Patente patente = null;
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta("SELECT idPatente, nombre, dvh, eliminar FROM Patente WHERE nombre = @nombre AND eliminar = 0");
                datos.SetearParametro("@nombre", nombreEncriptado);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    patente = new Patente();
                    patente.idPatente = (int)datos.Lector["idPatente"];
                    patente.nombre = datos.Lector["nombre"].ToString(); // sigue encriptado → se desencripta en BLL si hace falta
                    patente.dvh = datos.Lector["dvh"].ToString();
                    patente.eliminar = (bool)datos.Lector["eliminar"];
                }

                return patente;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool ExistePatenteAsignadaPorFamilia(int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                SELECT COUNT(*)
                FROM UsuarioFamilia UF
                INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                WHERE FP.idPatente = @idPatente 
                  AND UF.eliminar = 0
                  AND FP.eliminar = 0");

                datos.SetearParametro("@idPatente", idPatente);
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

        public List<Patente> ObtenerPatentesDeFamilia(int idFamilia)
        {
            List<Patente> lista = new List<Patente>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(@"
                SELECT P.idPatente, P.nombre, P.dvh, P.eliminar
                FROM FamiliaPatente FP
                INNER JOIN Patente P ON FP.idPatente = P.idPatente
                WHERE FP.idFamilia = @idFamilia
                  AND FP.eliminar = 0
                  AND P.eliminar = 0");

                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    var p = new Patente
                    {
                        idPatente = (int)datos.Lector["idPatente"],
                        nombre = datos.Lector["nombre"].ToString(),
                        dvh = datos.Lector["dvh"].ToString(),
                        eliminar = (bool)datos.Lector["eliminar"]
                    };
                    lista.Add(p);
                }

                return lista;
            }
            finally { datos.CerrarConexion(); }
        }
    }
}
