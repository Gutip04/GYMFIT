<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Planes.aspx.cs" Inherits="GYMFIT.Planes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Planes - GYMFIT</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="ControlAcceso.aspx">GYMFIT</a>
                <div class="navbar-nav">
                    <a class="nav-link" href="ControlAcceso.aspx">Control Acceso</a>
                    <a class="nav-link" href="Clientes.aspx">Clientes</a>
                    <a class="nav-link" href="Membresias.aspx">Membresías</a>
                    <a class="nav-link active" href="Planes.aspx">Planes</a>
                    <a class="nav-link" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <div class="container">
            <h3 class="mb-4">Gestión de Planes</h3>
            <asp:Label ID="lblAlerta" runat="server" Visible="false" />

            <!-- Formulario Crear / Editar -->
            <div class="card shadow-sm mb-4">
                <div class="card-body">
                    <h5 class="card-title mb-3" id="lblTituloForm" runat="server">Nuevo Plan</h5>
                    <asp:HiddenField ID="hfIdPlan" runat="server" Value="0" />
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Nombre del Plan</label>
                            <asp:TextBox ID="txtNombrePlan" runat="server" CssClass="form-control" placeholder="Ej. Mensualidad General" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Duración (Días)</label>
                            <asp:TextBox ID="txtDuracion" runat="server" CssClass="form-control" TextMode="Number" placeholder="30" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Precio ($)</label>
                            <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" placeholder="70000" />
                        </div>
                        <div class="col-md-2 d-flex align-items-end gap-2">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary w-100" OnClick="btnGuardar_Click" />
                            <asp:Button ID="btnCancelar" runat="server" Text="X" CssClass="btn btn-outline-secondary" Visible="false" OnClick="btnCancelar_Click" ToolTip="Cancelar edición" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Tabla de Planes -->
            <div class="card shadow-sm">
                <div class="card-body">
                    <asp:GridView IDasp:GridView ID="gvPlanes" runat="server" CssClass="table table-hover align-middle" AutoGenerateColumns="False" 
    DataKeyNames="IdPlan,Estado" OnRowCommand="gvPlanes_RowCommand" EmptyDataText="No hay planes registrados.">
                        <Columns>
                            <asp:BoundField DataField="IdPlan" HeaderText="ID" />
                            <asp:BoundField DataField="NombrePlan" HeaderText="Plan" />
                            <asp:BoundField DataField="DuracionDias" HeaderText="Días" />
                            <asp:BoundField DataField="Precio" HeaderText="Precio" DataFormatString="{0:C0}" />
                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <span class='badge <%# Convert.ToBoolean(Eval("Estado")) ? "bg-success" : "bg-secondary" %>'>
                                        <%# Convert.ToBoolean(Eval("Estado")) ? "Activo" : "Inactivo" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:Button ID="btnEditar" runat="server" Text="Editar" CssClass="btn btn-sm btn-warning" 
                                        CommandName="EditarPlan" CommandArgument='<%# Container.DataItemIndex %>' />
                                    <asp:Button ID="btnEstado" runat="server" 
                                        Text='<%# Convert.ToBoolean(Eval("Estado")) ? "Desactivar" : "Activar" %>' 
                                        CssClass='<%# Convert.ToBoolean(Eval("Estado")) ? "btn btn-sm btn-outline-danger" : "btn btn-sm btn-outline-success" %>' 
                                        CommandName="CambiarEstado" CommandArgument='<%# Container.DataItemIndex %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>