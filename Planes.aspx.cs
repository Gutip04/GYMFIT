using System;
using System.Web.UI.WebControls;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class Planes : System.Web.UI.Page
    {
        PlanBLL objPlanBLL = new PlanBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPlanes();
            }
        }

        private void CargarPlanes()
        {
            // false para traer activos e inactivos
            gvPlanes.DataSource = objPlanBLL.Listar(false);
            gvPlanes.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int idPlan = int.Parse(hfIdPlan.Value);
                Plan plan = new Plan
                {
                    IdPlan = idPlan,
                    NombrePlan = txtNombrePlan.Text.Trim(),
                    DuracionDias = int.TryParse(txtDuracion.Text, out int d) ? d : 0,
                    Precio = decimal.TryParse(txtPrecio.Text, out decimal p) ? p : 0,
                    Estado = true
                };

                bool resultado = (idPlan == 0) ? objPlanBLL.Registrar(plan) : objPlanBLL.Editar(plan);

                if (resultado)
                {
                    MostrarMensaje(idPlan == 0 ? "Plan registrado correctamente." : "Plan actualizado correctamente.", "success");
                    LimpiarFormulario();
                    CargarPlanes();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        protected void gvPlanes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int idPlan = Convert.ToInt32(gvPlanes.DataKeys[index].Values["IdPlan"]);
            bool estadoActual = Convert.ToBoolean(gvPlanes.DataKeys[index].Values["Estado"]);

            if (e.CommandName == "EditarPlan")
            {
                GridViewRow row = gvPlanes.Rows[index];
                hfIdPlan.Value = idPlan.ToString();
                txtNombrePlan.Text = Server.HtmlDecode(row.Cells[1].Text);
                txtDuracion.Text = row.Cells[2].Text;
                // Limpia formato de moneda para editar el número puro
                txtPrecio.Text = System.Text.RegularExpressions.Regex.Replace(row.Cells[3].Text, @"[^\d]", "");

                lblTituloForm.InnerText = "Editando Plan #" + idPlan;
                btnGuardar.Text = "Actualizar";
                btnCancelar.Visible = true;
            }
            else if (e.CommandName == "CambiarEstado")
            {
                try
                {
                    if (objPlanBLL.CambiarEstado(idPlan, !estadoActual))
                    {
                        MostrarMensaje("Estado del plan actualizado.", "info");
                        CargarPlanes();
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensaje(ex.Message, "danger");
                }
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hfIdPlan.Value = "0";
            txtNombrePlan.Text = "";
            txtDuracion.Text = "";
            txtPrecio.Text = "";
            lblTituloForm.InnerText = "Nuevo Plan";
            btnGuardar.Text = "Guardar";
            btnCancelar.Visible = false;
        }

        private void MostrarMensaje(string texto, string tipo)
        {
            lblAlerta.Text = texto;
            lblAlerta.CssClass = $"alert alert-{tipo} d-block";
            lblAlerta.Visible = true;
        }
    }
}