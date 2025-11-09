using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class UsuarioPatenteDAO
    {
        public int Agregar(UsuarioPatente up)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            INSERT INTO UsuarioPatente (idUsuario, idPatente, eliminar, dvh)
            OUTPUT INSERTED.idUsuarioPatente
            VALUES (@idUsuario, @idPatente, @eliminar, @dvh)");
                datos.SetearParametro("@idUsuario", up.usuario.idUsuario);
                datos.SetearParametro("@idPatente", up.patente.idPatente);
                datos.SetearParametro("@eliminar", up.eliminar);
                datos.SetearParametro("@dvh", up.dvh ?? "");

                int nuevoId = Convert.ToInt32(datos.EjecutarEscalar());
                return nuevoId;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public bool ExistePatenteUsuario(int idUsuario, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                SELECT COUNT(*) 
                FROM UsuarioPatente 
                WHERE idUsuario = @idUsuario 
                  AND idPatente = @idPatente 
                  AND eliminar = 0");
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int count = Convert.ToInt32(datos.Lector[0]);
                    return count > 0;
                }

                return false;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public int ContarUsuariosConPatente(int idPatente, int idUsuarioExcluir)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                SELECT COUNT(*) 
                FROM UsuarioPatente 
                WHERE idPatente = @idPatente 
                  AND idUsuario <> @idUsuario 
                  AND eliminar = 0");
                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idUsuario", idUsuarioExcluir);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector[0]);

                return 0;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        //Funcion Nueva en caso de que no funcione eliminar
        public void EliminarLogico(int idUsuario, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            UPDATE UsuarioPatente 
            SET eliminar = 1 
            WHERE idUsuario = @idUsuario AND idPatente = @idPatente");
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool PatenteQuedaHuerfana(int idPatente, int idUsuarioExcluir)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
        SELECT 
            CASE 
                WHEN EXISTS (
                    SELECT 1
                    FROM UsuarioPatente UP
                    WHERE UP.idPatente = @idPatente
                      AND UP.idUsuario <> @idUsuario
                      AND UP.eliminar = 0
                )
                THEN 0
                WHEN EXISTS (
                    SELECT 1
                    FROM UsuarioFamilia UF
                    INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                    WHERE FP.idPatente = @idPatente
                      AND UF.idUsuario <> @idUsuario
                      AND UF.eliminar = 0
                      AND FP.eliminar = 0
                )
                THEN 0
                ELSE 1
            END AS QuedaHuerfana
        ");

                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idUsuario", idUsuarioExcluir);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    return Convert.ToInt32(datos.Lector["QuedaHuerfana"]) == 1;
                }

                return true; // por seguridad, asumimos que queda huérfana
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        //Funcion Nueva en caso de que no funcione eliminar
        public bool PatenteQuedaHuerfanaPraFamilia(int idPatente, int idFamilia, int idUsuarioExcluido)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
        /*
            Verifica si una patente quedaría huérfana al quitarla de una familia.
            Devuelve 1 si queda huérfana, 0 si al menos un usuario la seguiría teniendo.
        */
        SELECT CASE
            WHEN EXISTS (
                -- 1️⃣ Usuario con la patente asignada directamente
                SELECT 1
                FROM UsuarioPatente UP
                INNER JOIN Usuario U ON U.idUsuario = UP.idUsuario
                WHERE UP.idPatente = @idPatente
                  AND UP.eliminar = 0
                  AND U.eliminar = 0
            ) THEN 0
            WHEN EXISTS (
                -- 2️⃣ Usuario que la obtiene por otra familia distinta
                SELECT 1
                FROM UsuarioFamilia UF
                INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                INNER JOIN Usuario U ON U.idUsuario = UF.idUsuario
                WHERE FP.idPatente = @idPatente
                  AND FP.idFamilia <> @idFamilia
                  AND UF.eliminar = 0
                  AND FP.eliminar = 0
                  AND U.eliminar = 0
            ) THEN 0
            ELSE 1
        END AS QuedaHuerfana;
        ");

                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector["QuedaHuerfana"]) == 1;

                return true;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }



        public int ContarTitularesOtrosUsuarios(int idPatente, int idUsuarioExcluir)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT COUNT(DISTINCT u.idUsuario) AS Titulares
            FROM Usuario u
            WHERE u.eliminar = 0
              AND u.idUsuario <> @idUsuarioExcluir
              AND (
                    -- Usuario tiene la patente directamente
                    EXISTS (
                        SELECT 1 FROM UsuarioPatente up
                        WHERE up.idUsuario = u.idUsuario
                          AND up.idPatente = @idPatente
                          AND up.eliminar = 0
                    )
                    OR
                    -- Usuario la hereda por alguna familia
                    EXISTS (
                        SELECT 1
                        FROM UsuarioFamilia uf
                        INNER JOIN FamiliaPatente fp ON uf.idFamilia = fp.idFamilia
                        WHERE uf.idUsuario = u.idUsuario
                          AND fp.idPatente = @idPatente
                          AND uf.eliminar = 0
                          AND fp.eliminar = 0
                    )
              );");

                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idUsuarioExcluir", idUsuarioExcluir);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector["Titulares"]);

                return 0;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool UsuarioPoseePatenteIndirecta(int idUsuario, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT COUNT(*) AS Cantidad
            FROM UsuarioFamilia UF
            INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
            WHERE UF.idUsuario = @idUsuario
              AND FP.idPatente = @idPatente
              AND UF.eliminar = 0
              AND FP.eliminar = 0");

                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cantidad = Convert.ToInt32(datos.Lector["Cantidad"]);
                    return cantidad > 0; // true si el usuario la tiene por familia
                }

                return false;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool PatenteQuedaHuerfanaUsuario(int idPatente, int idUsuarioExcluir)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
        /*
            Determina si una patente quedaría huérfana al eliminar un usuario.
            Devuelve 1 (true) si NADIE más —ni directo ni por familia— la posee.
        */
        SELECT CASE
            WHEN EXISTS (
                -- 1️⃣ Otro usuario la tiene directamente
                SELECT 1
                FROM UsuarioPatente UP
                INNER JOIN Usuario U ON U.idUsuario = UP.idUsuario
                WHERE UP.idPatente = @idPatente
                  AND UP.idUsuario <> @idUsuario
                  AND UP.eliminar = 0
                  AND U.eliminar = 0
            ) THEN 0
            WHEN EXISTS (
                -- 2️⃣ Otro usuario la tiene a través de alguna familia
                SELECT 1
                FROM UsuarioFamilia UF
                INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                INNER JOIN Usuario U ON U.idUsuario = UF.idUsuario
                WHERE FP.idPatente = @idPatente
                  AND UF.idUsuario <> @idUsuario
                  AND UF.eliminar = 0
                  AND FP.eliminar = 0
                  AND U.eliminar = 0
            ) THEN 0
            ELSE 1
        END AS QuedaHuerfana;
        ");

                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idUsuario", idUsuarioExcluir);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector["QuedaHuerfana"]) == 1;

                return true; // Por seguridad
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
                UPDATE DvVertical SET dvvUsuarioPatente = @DVV
            ELSE
                INSERT INTO DvVertical (dvvUsuarioPatente) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idUsuario, int idPatente, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            UPDATE UsuarioPatente 
            SET dvh = @dvh 
            WHERE idUsuario = @idUsuario AND idPatente = @idPatente");

                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idPatente", idPatente);

                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
