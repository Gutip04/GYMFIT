using System;
using System.Collections.Generic;
using CapaEntidad;
using CapaNegocio;

namespace GYMFIT
{
    public partial class Usuarios : System.Web.UI.Page
    {
        UsuarioBLL objUsuarioBLL = new UsuarioBLL();
        OperacionBLL objOperacionBLL = new OperacionBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarRoles();
                CargarUsuarios();
                CargarNovedades();
            }
        }

        private void CargarRoles()
        {
            ddlRoles.DataSource = objUsuarioBLL.ListarRoles();
            // Ajusta "NombreRol" si tu propiedad en CapaEntidad se llama "Nombre" o "Descripcion"
            ddlRoles.DataTextField = "NombreRol";
            ddlRoles.DataValueField = "IdRol";
            ddlRoles.DataBind();
            ddlRoles.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione rol --", "0"));
        }

        private void CargarUsuarios()
        {
            List<Usuario> lista = objUsuarioBLL.Listar();
            gvUsuarios.DataSource = lista;
            gvUsuarios.DataBind();

            ddlUsuariosNovedad.DataSource = lista;
            ddlUsuariosNovedad.DataTextField = "NombreCompleto";
            ddlUsuariosNovedad.DataValueField = "IdUsuario";
            ddlUsuariosNovedad.DataBind();
            ddlUsuariosNovedad.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione empleado --", "0"));
        }

        private void CargarNovedades()
        {
            gvNovedades.DataSource = objOperacionBLL.ListarNovedades();
            gvNovedades.DataBind();
        }

        protected void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario nuevo = new Usuario
                {
                    Documento = txtDocumento.Text.Trim(),
                    NombreCompleto = txtNombreCompleto.Text.Trim(),
                    NombreUsuario = txtNombreUsuario.Text.Trim(),
                    ContrasenaHash = txtContrasena.Text.Trim(),
                    IdRol = int.Parse(ddlRoles.SelectedValue)
                };

                if (objUsuarioBLL.Registrar(nuevo))
                {
                    MostrarMensaje("Usuario registrado correctamente.", "success");
                    txtDocumento.Text = "";
                    txtNombreCompleto.Text = "";
                    txtNombreUsuario.Text = "";
                    txtContrasena.Text = "";
                    ddlRoles.SelectedIndex = 0;
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "danger");
            }
        }

        protected void btnGuardarNovedad_Click(object sender, EventArgs e)
        {
            try
            {
                NovedadPersonal nov = new NovedadPersonal
                {
                    IdUsuario = int.Parse(ddlUsuariosNovedad.SelectedValue),
                    TipoRegistro = ddlTipoNovedad.SelectedValue,
                    Detalle = txtDetalleNovedad.Text.Trim()
                };

                if (objOperacionBLL.RegistrarNovedad(nov))
                {
                    MostrarMensaje("Novedad registrada correctamente.", "success");
                    ddlUsuariosNovedad.SelectedIndex = 0;
                    ddlTipoNovedad.SelectedIndex = 0;
                    txtDetalleNovedad.Text = "";
                    CargarNovedades();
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