using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class OperacionBLL
    {
        OperacionDAL objOperacionDAL = new OperacionDAL();

        // Guardar rutina de entrenamiento
        public bool GuardarRutina(Rutina obj)
        {
            if (obj == null)
                throw new Exception("La rutina no puede estar vacia.");

            if (obj.IdCliente <= 0)
                throw new Exception("Debe seleccionar un cliente valido.");

            if (obj.IdEntrenador <= 0)
                throw new Exception("Debe seleccionar un entrenador valido.");

            if (string.IsNullOrWhiteSpace(obj.Objetivo))
                throw new Exception("El objetivo de la rutina es obligatorio.");

            if (string.IsNullOrWhiteSpace(obj.DescripcionRutina))
                throw new Exception("Debe ingresar la descripcion de la rutina.");

            return objOperacionDAL.GuardarRutina(obj);
        }

        // Listar rutinas por cliente
        public List<Rutina> ListarRutinasPorCliente(int idCliente)
        {
            if (idCliente <= 0)
                throw new Exception("El identificador del cliente no es valido.");

            return objOperacionDAL.ListarRutinasPorCliente(idCliente);
        }

        // Registrar novedad del personal
        public bool RegistrarNovedad(NovedadPersonal obj)
        {
            if (obj == null)
                throw new Exception("La novedad no puede estar vacia.");

            if (obj.IdUsuario <= 0)
                throw new Exception("Debe seleccionar un usuario valido.");

            if (string.IsNullOrWhiteSpace(obj.TipoRegistro))
                throw new Exception("Debe seleccionar el tipo de registro.");

            if (string.IsNullOrWhiteSpace(obj.Detalle))
                throw new Exception("Debe ingresar el detalle de la novedad.");

            return objOperacionDAL.RegistrarNovedad(obj);
        }

        // Listar novedades del personal
        public List<NovedadPersonal> ListarNovedades()
        {
            return objOperacionDAL.ListarNovedades();
        }
    }
}
