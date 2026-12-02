
<%@ Page Title="GYMFIT" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GYMFIT._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <h2>GYMFIT - Gestión de gimnasio</h2>

    <asp:Button ID="btnClientes" runat="server" Text="Clientes" OnClick="btnClientes_Click" />
    <asp:Button ID="btnPlanes" runat="server" Text="Planes" OnClick="btnPlanes_Click" />
    <asp:Button ID="btnMembresias" runat="server" Text="Membresías" OnClick="btnMembresias_Click" />
    <asp:Button ID="btnUsuarios" runat="server" Text="Usuarios" OnClick="btnUsuarios_Click" />
    <asp:Button ID="btnRutinas" runat="server" Text="Rutinas" OnClick="btnRutinas_Click" />
    <asp:Button ID="btnNovedades" runat="server" Text="Novedades" OnClick="btnNovedades_Click" />

    <hr />

    <asp:MultiView ID="mvPrincipal" runat="server" ActiveViewIndex="0">

        
<asp:View ID="vwClientes" runat="server">

    <h3>Gestión de Clientes</h3>

    <table>
        <tr>
            <td>Documento:</td>
            <td>
                <asp:TextBox ID="txtDocumento" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Nombre completo:</td>
            <td>
                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Teléfono:</td>
            <td>
                <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Correo:</td>
            <td>
                <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Dirección:</td>
            <td>
                <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>
            </td>
        </tr>
    </table>

    <br />

    <asp:Button ID="btnRegistrarCliente" runat="server"
        Text="Registrar" OnClick="btnRegistrarCliente_Click" />

    <asp:Button ID="btnBuscarCliente" runat="server"
        Text="Buscar" OnClick="btnBuscarCliente_Click" />

    <asp:Button ID="btnLimpiarCliente" runat="server"
        Text="Limpiar" OnClick="btnLimpiarCliente_Click" />

    <br /><br />

    <h4>Lista de clientes</h4>

    <asp:GridView ID="gvClientes" runat="server"
        AutoGenerateColumns="true"
        EmptyDataText="No hay clientes registrados">
    </asp:GridView>

    <br />

    <asp:Label ID="lblMensajeCliente" runat="server"></asp:Label>

</asp:View>


        
<asp:View ID="vwPlanes" runat="server">

    <h3>Gestión de Planes</h3>

    <table>
        <tr>
            <td>ID del plan:</td>
            <td>
                <asp:TextBox ID="txtIdPlan" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Nombre:</td>
            <td>
                <asp:TextBox ID="txtNombrePlan" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Descripción:</td>
            <td>
                <asp:TextBox ID="txtDescripcionPlan" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Duración (días):</td>
            <td>
                <asp:TextBox ID="txtDuracionPlan" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>Precio:</td>
            <td>
                <asp:TextBox ID="txtPrecioPlan" runat="server"></asp:TextBox>
            </td>
        </tr>
    </table>

    <br />

    <asp:Button ID="btnRegistrarPlan" runat="server"
        Text="Registrar" OnClick="btnRegistrarPlan_Click" />

    <asp:Button ID="btnBuscarPlan" runat="server"
        Text="Buscar" OnClick="btnBuscarPlan_Click" />

    <asp:Button ID="btnModificarPlan" runat="server"
        Text="Modificar" OnClick="btnModificarPlan_Click" />

    <asp:Button ID="btnEstadoPlan" runat="server"
        Text="Activar / Desactivar" OnClick="btnEstadoPlan_Click" />

    <asp:Button ID="btnLimpiarPlan" runat="server"
        Text="Limpiar" OnClick="btnLimpiarPlan_Click" />

    <br /><br />

    <h4>Lista de planes</h4>

    <asp:GridView ID="gvPlanes" runat="server"
        AutoGenerateColumns="true"
        EmptyDataText="No hay planes registrados">
    </asp:GridView>

    <br />

    <asp:Label ID="lblMensajePlan" runat="server"></asp:Label>

</asp:View>


        <asp:View ID="vwMembresias" runat="server">
            <h3>Membresías</h3>
        </asp:View>

        <asp:View ID="vwUsuarios" runat="server">
            <h3>Usuarios</h3>
        </asp:View>

        <asp:View ID="vwRutinas" runat="server">
            <h3>Rutinas</h3>
        </asp:View>

        <asp:View ID="vwNovedades" runat="server">
            <h3>Novedades</h3>
        </asp:View>

    </asp:MultiView>

</asp:Content>
