using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class UsuarioFamiliaDAO
    {
        public int Agregar(UsuarioFamilia usuarioFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            INSERT INTO UsuarioFamilia (idUsuario, idFamilia, dvh, eliminar)
            OUTPUT INSERTED.idUsuarioFamilia
            VALUES (@idUsuario, @idFamilia, @DVH, @Eliminar)");
                datos.SetearParametro("@idUsuario", usuarioFamilia.usuario.idUsuario);
                datos.SetearParametro("@idFamilia", usuarioFamilia.familia.idFamilia);
                datos.SetearParametro("@DVH", usuarioFamilia.dvh);
                datos.SetearParametro("@Eliminar", usuarioFamilia.eliminar);

                int nuevoId = Convert.ToInt32(datos.EjecutarEscalar());
                return nuevoId;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public bool ExisteUsuarioFamilia(int idUsuario, int idFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT COUNT(*) FROM UsuarioFamilia WHERE idUsuario=@idUsuario AND idFamilia=@idFamilia AND eliminar=0");
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idFamilia", idFamilia);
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

        public void Eliminar(int idUsuario, int idFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE UsuarioFamilia SET eliminar = 1 WHERE idUsuario = @idUsuario AND idFamilia = @idFamilia");
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool PatentesQuedarianHuerfanasAlQuitarFamilia(int idUsuario, int idFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
;WITH PatentesFamilia AS (
    SELECT FP.idPatente
    FROM FamiliaPatente FP
    WHERE FP.idFamilia = @idFamilia
      AND FP.eliminar = 0
)
SELECT CASE 
    WHEN EXISTS (
        SELECT 1
        FROM PatentesFamilia PF
        WHERE NOT EXISTS (
            -- 1) Titular directo (cualquiera)
            SELECT 1 
            FROM UsuarioPatente UP
            WHERE UP.idPatente = PF.idPatente
              AND UP.eliminar = 0
        )
        AND NOT EXISTS (
            -- 2) Titular indirecto por OTRA familia o por la MISMA familia pero de otro usuario.
            SELECT 1
            FROM UsuarioFamilia UF
            INNER JOIN FamiliaPatente FP2 
                ON FP2.idFamilia = UF.idFamilia
               AND FP2.idPatente = PF.idPatente
               AND FP2.eliminar = 0
            WHERE UF.eliminar = 0
              -- excluir EXACTAMENTE el vínculo que estoy por quitar:
              AND NOT (UF.idUsuario = @idUsuario AND UF.idFamilia = @idFamilia)
        )
    ) 
    THEN 1 ELSE 0 
END AS QuedarianHuerfanas;
");
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return Convert.ToInt32(datos.Lector["QuedarianHuerfanas"]) == 1;

                // Por seguridad, si no pudimos leer, asumimos que podrían quedar huérfanas
                return true;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool PatenteCubiertaPorOtroUsuario(int idPatente, int idUsuarioExcluir)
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
                ) THEN 1

                WHEN EXISTS (
                    SELECT 1
                    FROM UsuarioFamilia UF
                    INNER JOIN FamiliaPatente FP ON UF.idFamilia = FP.idFamilia
                    WHERE FP.idPatente = @idPatente
                      AND UF.idUsuario <> @idUsuario
                      AND UF.eliminar = 0
                      AND FP.eliminar = 0
                ) THEN 1

                ELSE 0
            END AS Cubierta;
        ");

                datos.SetearParametro("@idPatente", idPatente);
                datos.SetearParametro("@idUsuario", idUsuarioExcluir);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cubierta = Convert.ToInt32(datos.Lector["Cubierta"]);
                    return cubierta == 1; // ✅ solo true si existe otro usuario
                }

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
                UPDATE DvVertical SET dvvUsuarioFamilia = @DVV
            ELSE
                INSERT INTO DvVertical (dvvUsuarioFamilia) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idUsuario, int idFamilia, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            UPDATE UsuarioFamilia 
            SET dvh = @dvh 
            WHERE idUsuario = @idUsuario AND idFamilia = @idFamilia");

                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idFamilia", idFamilia); // ✅ parámetro correcto

                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}
