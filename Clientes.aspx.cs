using System;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class Clientes : System.Web.UI.Page
    {
        ClienteBLL objClienteBLL = new ClienteBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        private void CargarClientes()
        {
            gvClientes.DataSource = objClienteBLL.Listar();
            gvClientes.DataBind();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                {
                    MostrarMensaje("El teléfono del cliente es obligatorio.", "danger");
                    return;
                }

                Cliente nuevo = new Cliente
                {
                    Documento = txtDocumento.Text.Trim(),
                    NombreCompleto = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    ContactoEmergencia = string.IsNullOrWhiteSpace(txtContactoEmergencia.Text) ? "" : txtContactoEmergencia.Text.Trim(),
                    TelefonoEmergencia = string.IsNullOrWhiteSpace(txtTelefonoEmergencia.Text) ? "" : txtTelefonoEmergencia.Text.Trim()
                };

                if (objClienteBLL.Registrar(nuevo))
                {
                    MostrarMensaje("Cliente registrado correctamente.", "success");
                    txtDocumento.Text = "";
                    txtNombre.Text = "";
                    txtTelefono.Text = "";
                    txtContactoEmergencia.Text = "";
                    txtTelefonoEmergencia.Text = "";
                    CargarClientes();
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