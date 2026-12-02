using System;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class Rutinas : System.Web.UI.Page
    {
        ClienteBLL objClienteBLL = new ClienteBLL();
        UsuarioBLL objUsuarioBLL = new UsuarioBLL();
        OperacionBLL objOperacionBLL = new OperacionBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEntrenadores();
            }
        }

        private void CargarEntrenadores()
        {
            ddlEntrenadores.DataSource = objUsuarioBLL.Listar();
            ddlEntrenadores.DataTextField = "NombreCompleto";
            ddlEntrenadores.DataValueField = "IdUsuario";
            ddlEntrenadores.DataBind();
            ddlEntrenadores.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione entrenador --", "0"));
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cli = objClienteBLL.BuscarPorDocumento(txtDocumentoBuscar.Text.Trim());
                if (cli != null)
                {
                    hfIdCliente.Value = cli.IdCliente.ToString();
                    txtNombreCliente.Text = cli.NombreCompleto;
                    lblAlerta.Visible = false;
                    CargarRutinasCliente(cli.IdCliente);
                }
                else
                {
                    hfIdCliente.Value = "0";
                    txtNombreCliente.Text = "";
                    gvRutinas.DataSource = null;
                    gvRutinas.DataBind();
                    MostrarMensaje("Cliente no encontrado.", "warning");
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        private void CargarRutinasCliente(int idCliente)
        {
            gvRutinas.DataSource = objOperacionBLL.ListarRutinasPorCliente(idCliente);
            gvRutinas.DataBind();
        }

        protected void btnGuardarRutina_Click(object sender, EventArgs e)
        {
            try
            {
                int idCliente = int.Parse(hfIdCliente.Value);
                Rutina nueva = new Rutina
                {
                    IdCliente = idCliente,
                    IdEntrenador = int.Parse(ddlEntrenadores.SelectedValue),
                    Objetivo = txtObjetivo.Text.Trim(),
                    DescripcionRutina = txtDescripcion.Text.Trim()
                };

                if (objOperacionBLL.GuardarRutina(nueva))
                {
                    MostrarMensaje("Rutina asignada correctamente.", "success");
                    txtObjetivo.Text = "";
                    txtDescripcion.Text = "";
                    CargarRutinasCliente(idCliente);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        private void MostrarMensaje(string texto, string tipo)
        {
            lblAlerta.Text = texto;
            lblAlerta.CssClass = $"alert alert-{tipo} d-block";
            lblAlerta.Visible = true;
        }
    }
}