using System;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class MembresiaBLL
    {
        MembresiaDAL objMembresiaDAL = new MembresiaDAL();

        // Registrar membresia junto con su pago
        public bool RegistrarMembresiaConPago(Membresia membresia, Pago pago)
        {
            if (membresia == null)
                throw new Exception("La membresia no puede estar vacia.");

            if (pago == null)
                throw new Exception("El pago no puede estar vacio.");

            if (membresia.IdCliente <= 0)
                throw new Exception("Debe seleccionar un cliente valido.");

            if (membresia.IdPlan <= 0)
                throw new Exception("Debe seleccionar un plan valido.");

            if (membresia.FechaInicio.Date > membresia.FechaFin.Date)
                throw new Exception("La fecha de inicio no puede ser posterior a la fecha final.");

            if (pago.IdUsuarioCobro <= 0)
                throw new Exception("Debe seleccionar un usuario responsable del cobro.");

            if (pago.Monto <= 0)
                throw new Exception("El monto debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(pago.MetodoPago))
                throw new Exception("Debe seleccionar un metodo de pago.");

            return objMembresiaDAL.RegistrarMembresiaConPago(membresia, pago);
        }

        // Obtener ultima membresia de un cliente
        public Membresia ObtenerUltimaMembresiaPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                throw new Exception("Debe ingresar el documento del cliente.");

            return objMembresiaDAL.ObtenerUltimaMembresiaPorDocumento(documento);
        }

        // Registrar intento de acceso
        public void RegistrarAcceso(RegistroAcceso acceso)
        {
            if (acceso == null)
                throw new Exception("El registro de acceso no puede estar vacio.");

            if (acceso.IdCliente <= 0)
                throw new Exception("El cliente no es valido.");

            if (string.IsNullOrWhiteSpace(acceso.Observacion))
                acceso.Observacion = "Sin observaciones";

            objMembresiaDAL.RegistrarAcceso(acceso);
        }
    }
}
