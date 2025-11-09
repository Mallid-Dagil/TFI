using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Bitacora
    {
        public int idBitacora { get; set; }
        public DateTime fechaHora { get; set; }
        public string detalle { get; set; }
        public int criticidad { get; set; }
        public string dvh { get; set; }
        public Usuario usuario { get; set; }

        // ✅ Para mostrar en el DataGridView
        public string UsuarioNombreCompleto
        {
            get { return usuario != null ? $"{usuario.nombre} {usuario.apellido}" : "N/A"; }
        }
    }
}
