using System;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class ControlAcceso : System.Web.UI.Page
    {
        ClienteBLL objClienteBLL = new ClienteBLL();
        MembresiaBLL objMembresiaBLL = new MembresiaBLL();

        protected void btnValidar_Click(object sender, EventArgs e)
        {
            try
            {
                string doc = txtDocumento.Text.Trim();
                Cliente cliente = objClienteBLL.BuscarPorDocumento(doc);

                if (cliente == null)
                {
                    MostrarResultado(false, "ACCESO DENEGADO", "Cliente no encontrado", "El documento no está registrado en el sistema.");
                    return;
                }

                Membresia ultima = objMembresiaBLL.ObtenerUltimaMembresiaPorDocumento(doc);
                bool permitido = false;
                string observacion = "";

                if (ultima != null && ultima.FechaFin.Date >= DateTime.Now.Date)
                {
                    permitido = true;
                    int diasRestantes = (ultima.FechaFin.Date - DateTime.Now.Date).Days;
                    observacion = $"Acceso permitido. Vence el {ultima.FechaFin:dd/MM/yyyy} ({diasRestantes} días restantes).";
                    MostrarResultado(true, "ACCESO PERMITIDO", cliente.NombreCompleto, observacion);
                }
                else
                {
                    permitido = false;
                    observacion = ultima == null
                        ? "El cliente nunca ha adquirido una membresía."
                        : $"Membresía vencida el {ultima.FechaFin:dd/MM/yyyy}.";
                    MostrarResultado(false, "ACCESO DENEGADO", cliente.NombreCompleto, observacion);
                }

                // Registrar el intento en la base de datos
                // NOTA: Ajusta la propiedad boolean de RegistroAcceso (ej. AccesoPermitido o Permitido) según tu CapaEntidad
                RegistroAcceso registro = new RegistroAcceso
                {
                    IdCliente = cliente.IdCliente,
                    AccesoPermitido = permitido,
                    Observacion = observacion
                };
                objMembresiaBLL.RegistrarAcceso(registro);

                txtDocumento.Text = "";
                txtDocumento.Focus();
            }
            catch (Exception ex)
            {
                MostrarResultado(false, "ERROR", "Validación", ex.Message);
            }
        }

        private void MostrarResultado(bool exitoso, string titulo, string cliente, string detalle)
        {
            pnlResultado.Visible = true;
            pnlResultado.CssClass = exitoso
                ? "p-4 rounded bg-success text-white"
                : "p-4 rounded bg-danger text-white";

            lblEstadoAcceso.InnerText = titulo;
            lblClienteInfo.InnerText = cliente;
            lblDetalleMembresia.InnerText = detalle;
        }
    }
}