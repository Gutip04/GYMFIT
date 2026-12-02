using System;
using System.Web.UI;
using CapaNegocio;
using CapaEntidad;
using System.ComponentModel.Design;

namespace GYMFIT
{
    public partial class _Default : Page
    {
        ClienteBLL objClienteBLL = new ClienteBLL();
        PlanBLL objPlanBLL = new PlanBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        // NAVEGACIÓN ENTRE MÓDULOS

        protected void btnClientes_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 0;
            CargarClientes();
        }

        protected void btnPlanes_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 1;
            CargarPlanes();
        }

        protected void btnMembresias_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 2;
        }

        protected void btnUsuarios_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 3;
        }

        protected void btnRutinas_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 4;
        }

        protected void btnNovedades_Click(object sender, EventArgs e)
        {
            mvPrincipal.ActiveViewIndex = 5;
        }

        // LISTAR CLIENTES

        private void CargarClientes()
        {
            gvClientes.DataSource = objClienteBLL.Listar();
            gvClientes.DataBind();
        }

        // REGISTRAR CLIENTE

        protected void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            Cliente objCliente = new Cliente();

            objCliente.Documento = txtDocumento.Text;
            objCliente.NombreCompleto = txtNombre.Text;
            objCliente.Telefono = txtTelefono.Text;

            bool resultado = objClienteBLL.Registrar(objCliente);

            if (resultado)
            {
                lblMensajeCliente.Text = "Cliente registrado correctamente.";

                LimpiarCamposCliente();
                CargarClientes();
            }
            else
            {
                lblMensajeCliente.Text = "No se pudo registrar. Verifica los datos.";
            }
        }

        // BUSCAR CLIENTE

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            Cliente objCliente = objClienteBLL.BuscarPorDocumento(txtDocumento.Text);

            if (objCliente != null)
            {
                txtDocumento.Text = objCliente.Documento;
                txtNombre.Text = objCliente.NombreCompleto;
                txtTelefono.Text = objCliente.Telefono;

                lblMensajeCliente.Text = "Cliente encontrado.";
            }
            else
            {
                lblMensajeCliente.Text = "No se encontró el cliente.";
            }
        }

        // LIMPIAR CAMPOS

        private void LimpiarCamposCliente()
        {
            txtDocumento.Text = "";
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtDireccion.Text = "";
        }

        protected void btnLimpiarCliente_Click(object sender, EventArgs e)
        {
            LimpiarCamposCliente();
            lblMensajeCliente.Text = "";
        }


        //LISTAR PLANES
        private void CargarPlanes()
        {
            gvPlanes.DataSource = objPlanBLL.Listar(false);
            gvPlanes.DataBind();
        }


        //LIMPIAR CAMPOS DE PLANES
        private void LimpiarCamposPlan()
        {
            txtIdPlan.Text = "";
            txtNombrePlan.Text = "";
            txtDescripcionPlan.Text = "";
            txtDuracionPlan.Text = "";
            txtPrecioPlan.Text = "";
        }

        protected void btnLimpiarPlan_Click(object sender, EventArgs e)
        {
            LimpiarCamposPlan();
            lblMensajePlan.Text = "";
        }


        //REGISTRAR PLAN
        protected void btnRegistrarPlan_Click(object sender, EventArgs e)
        {
            try
            {
                Plan obj = new Plan();

                obj.NombrePlan = txtNombrePlan.Text;
                obj.Descripcion = txtDescripcionPlan.Text;
                obj.DuracionDias = int.Parse(txtDuracionPlan.Text);
                obj.Precio = decimal.Parse(txtPrecioPlan.Text);
                obj.Estado = true;

                if (objPlanBLL.Registrar(obj))
                {
                    lblMensajePlan.Text = "Plan registrado correctamente.";
                    LimpiarCamposPlan();
                    CargarPlanes();
                }
                else
                {
                    lblMensajePlan.Text = "No se pudo registrar el plan.";
                }
            }
            catch (Exception ex)
            {
                lblMensajePlan.Text = ex.Message;
            }
        }

        //BUSCAR PLAN
        protected void btnBuscarPlan_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtIdPlan.Text);

                Plan obj = objPlanBLL.Listar(false)
                    .Find(p => p.IdPlan == id);

                if (obj != null)
                {
                    txtNombrePlan.Text = obj.NombrePlan;
                    txtDescripcionPlan.Text = obj.Descripcion;
                    txtDuracionPlan.Text = obj.DuracionDias.ToString();
                    txtPrecioPlan.Text = obj.Precio.ToString();

                    lblMensajePlan.Text = "Plan encontrado.";
                }
                else
                {
                    lblMensajePlan.Text = "No se encontró el plan.";
                }
            }
            catch (Exception ex)
            {
                lblMensajePlan.Text = ex.Message;
            }
        }


        //MODIFICAR PLAN
        protected void btnModificarPlan_Click(object sender, EventArgs e)
        {
            try
            {
                Plan obj = new Plan();

                obj.IdPlan = int.Parse(txtIdPlan.Text);
                obj.NombrePlan = txtNombrePlan.Text;
                obj.Descripcion = txtDescripcionPlan.Text;
                obj.DuracionDias = int.Parse(txtDuracionPlan.Text);
                obj.Precio = decimal.Parse(txtPrecioPlan.Text);

                if (objPlanBLL.Editar(obj))
                {
                    lblMensajePlan.Text = "Plan modificado correctamente.";
                    CargarPlanes();
                }
                else
                {
                    lblMensajePlan.Text = "No se pudo modificar el plan.";
                }
            }
            catch (Exception ex)
            {
                lblMensajePlan.Text = ex.Message;
            }
        }


        //ACTIVAR O DESACTIVAR PLAN
        protected void btnEstadoPlan_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtIdPlan.Text);

                Plan obj = objPlanBLL.Listar(false)
                    .Find(p => p.IdPlan == id);

                if (obj != null)
                {
                    bool nuevoEstado = !obj.Estado;

                    if (objPlanBLL.CambiarEstado(id, nuevoEstado))
                    {
                        lblMensajePlan.Text = nuevoEstado
                            ? "Plan activado correctamente."
                            : "Plan desactivado correctamente.";

                        CargarPlanes();
                    }
                    else
                    {
                        lblMensajePlan.Text = "No se pudo cambiar el estado.";
                    }
                }
                else
                {
                    lblMensajePlan.Text = "No se encontró el plan.";
                }
            }
            catch (Exception ex)
            {
                lblMensajePlan.Text = ex.Message;
            }
        }
    }
}
