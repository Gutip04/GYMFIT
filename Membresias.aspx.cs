using System;
using System.Collections.Generic;
using System.Linq;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class Membresias : System.Web.UI.Page
    {
        ClienteBLL objClienteBLL = new ClienteBLL();
        PlanBLL objPlanBLL = new PlanBLL();
        MembresiaBLL objMembresiaBLL = new MembresiaBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFechaInicio.Text = DateTime.Now.ToString("yyyy-MM-dd");
                CargarPlanes();
            }
        }

        private void CargarPlanes()
        {
            List<Plan> lista = objPlanBLL.Listar(true); // Solo planes activos
            ddlPlanes.DataSource = lista;
            ddlPlanes.DataTextField = "NombrePlan";
            ddlPlanes.DataValueField = "IdPlan";
            ddlPlanes.DataBind();
            ddlPlanes.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione un plan --", "0"));
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cli = objClienteBLL.BuscarPorDocumento(txtDocumentoBuscar.Text.Trim());
                if (cli != null)
                {
                    hfIdCliente.Value = cli.IdCliente.ToString();
                    txtNombreCliente.Text = cli.NombreCompleto;
                    lblAlerta.Visible = false;
                }
                else
                {
                    hfIdCliente.Value = "0";
                    txtNombreCliente.Text = "";
                    MostrarMensaje("Cliente no encontrado. Regístrelo primero en el módulo Clientes.", "warning");
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        protected void ddlPlanes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idPlan = int.Parse(ddlPlanes.SelectedValue);
            if (idPlan > 0 && DateTime.TryParse(txtFechaInicio.Text, out DateTime fechaInicio))
            {
                Plan planSeleccionado = objPlanBLL.Listar(true).FirstOrDefault(p => p.IdPlan == idPlan);
                if (planSeleccionado != null)
                {
                    txtFechaFin.Text = fechaInicio.AddDays(planSeleccionado.DuracionDias).ToString("yyyy-MM-dd");
                    txtMonto.Text = planSeleccionado.Precio.ToString("0.##");
                }
            }
            else
            {
                txtFechaFin.Text = "";
                txtMonto.Text = "";
            }
        }

        protected void btnGuardarMembresia_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuarioActual = (Usuario)Session["UsuarioLogueado"];

                Membresia mem = new Membresia
                {
                    IdCliente = int.Parse(hfIdCliente.Value),
                    IdPlan = int.Parse(ddlPlanes.SelectedValue),
                    FechaInicio = DateTime.Parse(txtFechaInicio.Text),
                    FechaFin = DateTime.Parse(txtFechaFin.Text)
                };

                Pago pago = new Pago
                {
                    IdUsuarioCobro = usuarioActual.IdUsuario,
                    Monto = decimal.TryParse(txtMonto.Text, out decimal m) ? m : 0,
                    MetodoPago = ddlMetodoPago.SelectedValue
                };

                if (objMembresiaBLL.RegistrarMembresiaConPago(mem, pago))
                {
                    MostrarMensaje("Membresía y pago registrados con éxito.", "success");
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        private void LimpiarFormulario()
        {
            hfIdCliente.Value = "0";
            txtDocumentoBuscar.Text = "";
            txtNombreCliente.Text = "";
            ddlPlanes.SelectedIndex = 0;
            txtFechaFin.Text = "";
            txtMonto.Text = "";
            ddlMetodoPago.SelectedIndex = 0;
        }

        private void MostrarMensaje(string texto, string tipo)
        {
            lblAlerta.Text = texto;
            lblAlerta.CssClass = $"alert alert-{tipo} d-block";
            lblAlerta.Visible = true;
        }
    }
}