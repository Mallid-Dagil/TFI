using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SeguridadBLL
    {
        private static readonly byte[] key = Encoding.UTF8.GetBytes("1234567890123456");
        private static readonly byte[] iv = Encoding.UTF8.GetBytes("6543210987654321");

        //Encriptacion
        public string Encriptar (string textoPalno)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                byte[] buffer = Encoding.UTF8.GetBytes(textoPalno);
                byte[] resultado = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);

                return Convert.ToBase64String(resultado);
            }
        }

        public string Desencriptar(string textoCifrado)
        {
            if (string.IsNullOrWhiteSpace(textoCifrado))
                return textoCifrado; // No desencripta si está vacío o nulo

            if (!EsBase64Valido(textoCifrado))
                return textoCifrado; // ⚠️ Devuelve el texto tal cual si no es Base64

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] buffer = Convert.FromBase64String(textoCifrado);
                byte[] resultado = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);

                return Encoding.UTF8.GetString(resultado);
            }
        }

        //Encriptacion para contrasena
        public string EncriptacionIrreversible(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

        //Calculo de Digitos verificadores horizontales
        public string CalcularDVH(string datos)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(datos));
                return Convert.ToBase64String(hash);
            }
        }

        public string CalcularDVV(List<string> dvhs)
        {
            string concatenado = string.Join("|", dvhs);
            return CalcularDVH(concatenado);
        }

        private bool EsBase64Valido(string texto)
        {
            if (texto.Length % 4 != 0) return false;
            try
            {
                Convert.FromBase64String(texto);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static class DvhCanon
        {
            // ⚠️ Este es el ÚNICO formato válido para DVH de Usuario
            public static string SerializarUsuario(Usuario u)
            {
                return $"{u.idUsuario}|{u.nombre}|{u.apellido}|{u.dni}|{u.ce}|{u.usuario}|{u.contrasena}|{u.mail}|{u.estadoBloqueado}|{u.division.idDivision}|{u.idIdioma}|{u.eliminar}|{u.intentoFallido}";
            }
        }

    }
}
