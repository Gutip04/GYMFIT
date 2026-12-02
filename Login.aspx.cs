using System;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                UsuarioBLL objBLL = new UsuarioBLL();
                Usuario user = objBLL.ValidarLogin(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                if (user != null)
                {
                    Session["UsuarioLogueado"] = user;
                    Response.Redirect("ControlAcceso.aspx");
                }
                else
                {
                    MostrarError("Usuario o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message); // Muestra tus validaciones del BLL
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = "alert alert-danger d-block";
        }
    }
}