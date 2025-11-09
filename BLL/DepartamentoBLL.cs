using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DepartamentoBLL
    {
        private DepartamentoDAL departamentoDAL= new DepartamentoDAL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();


        public List<Departamento> ObtenerPorSubdireccion(int idSubdireccion)
        {
            return departamentoDAL.ObtenerPorSubdireccion(idSubdireccion);
        }

        public void Agregar(Departamento departamento, int idUsuarioLogueado)
        {
            departamento.eliminar = false;
            if(departamentoDAL.ExisteDepartamento(departamento.nombre, departamento.subdireccion.idSubdireccion))
            {
                throw new Exception("El departamento ya existe en esta subdirección.");
            }

            departamentoDAL.Agregar(departamento);

            //Registra en bitácora
            bitacoraBLL.Agregar($"Se dio de alta el departamento {departamento.nombre} en la subdirección {departamento.subdireccion.idSubdireccion}", 2, idUsuarioLogueado);
        }

        public void EliminarConDivisiones(int idDepartamento, int idUsuarioLogueado)
        {
            Departamento depto = departamentoDAL.BuscarPorId(idDepartamento);

            if (depto != null)
            {
                departamentoDAL.EliminarConDivisiones(idDepartamento);

                // Registrar en bitácora
                bitacoraBLL.Agregar($"Se eliminó el departamento {depto.nombre} y sus divisiones", 2, idUsuarioLogueado);
            }
            else
            {
                throw new Exception("No se encontró el departamento a eliminar.");
            }
        }


        public List<Departamento> ObtenerTodosConSubdireccion()
        {
            return departamentoDAL.ObtenerDepartamentoConSubdireccion();
        }

        public void Modificar(Departamento departamento, int idUsuarioLogueado)
        {
            // Validar duplicados en la misma subdirección (excepto el mismo ID)
            if (departamentoDAL.ExisteDepartamentoParaModificar(departamento.nombre, departamento.subdireccion.idSubdireccion, departamento.idDepartamento))
            {
                throw new Exception("Ya existe un departamento con ese nombre en la subdirección seleccionada.");
            }

            departamentoDAL.Modificar(departamento);

            // Registrar en bitácora
            bitacoraBLL.Agregar($"Se modificó el departamento {departamento.nombre} en la subdirección {departamento.subdireccion.idSubdireccion}", 2, idUsuarioLogueado);
        }

        public List<Departamento> BuscarPorNombre(string nombre)
        {
            return departamentoDAL.BuscarPorNombre(nombre);
        }
    }
}
