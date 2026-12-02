
using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class PlanBLL
    {
        PlanDAL objPlanDAL = new PlanDAL();

        // Listar planes
        public List<Plan> Listar(bool soloActivos = true)
        {
            return objPlanDAL.Listar(soloActivos);
        }

        // Registrar plan
        public bool Registrar(Plan obj)
        {
            if (obj == null)
                throw new Exception("El plan no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(obj.NombrePlan))
                throw new Exception("El nombre del plan es obligatorio.");

            if (obj.DuracionDias <= 0)
                throw new Exception("La duración debe ser mayor a cero.");

            if (obj.Precio <= 0)
                throw new Exception("El precio debe ser mayor a cero.");

            return objPlanDAL.Registrar(obj);
        }

        // Editar plan
        public bool Editar(Plan obj)
        {
            if (obj == null)
                throw new Exception("El plan no puede estar vacío.");

            if (obj.IdPlan <= 0)
                throw new Exception("El identificador del plan no es válido.");

            if (string.IsNullOrWhiteSpace(obj.NombrePlan))
                throw new Exception("El nombre del plan es obligatorio.");

            if (obj.DuracionDias <= 0)
                throw new Exception("La duración debe ser mayor a cero.");

            if (obj.Precio <= 0)
                throw new Exception("El precio debe ser mayor a cero.");

            return objPlanDAL.Editar(obj);
        }

        // Cambiar estado del plan
        public bool CambiarEstado(int idPlan, bool estado)
        {
            if (idPlan <= 0)
                throw new Exception("El identificador del plan no es válido.");

            return objPlanDAL.CambiarEstado(idPlan, estado);
        }
    }
}
