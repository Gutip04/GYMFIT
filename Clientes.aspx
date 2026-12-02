<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="GYMFIT.Clientes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Clientes - GYMFIT</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="ControlAcceso.aspx">GYMFIT</a>
                <div class="navbar-nav">
                    <a class="nav-link" href="ControlAcceso.aspx">Control Acceso</a>
                    <a class="nav-link active" href="Clientes.aspx">Clientes</a>
                    <a class="nav-link" href="Membresias.aspx">Membresías</a>
                    <a class="nav-link" href="Planes.aspx">Planes</a>
                    <a class="nav-link" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <h3 class="mb-4">Gestión de Clientes</h3>
            <asp:Label ID="lblAlerta" runat="server" Visible="false" />

            <!-- Formulario de Registro -->
            <div class="card shadow-sm mb-4">
                <div class="card-body">
                    <h5 class="card-title mb-3">Nuevo Cliente</h5>
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Documento *</label>
                            <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control" placeholder="Ej. 102030409" />
                        </div>
                        <div class="col-md-5">
                            <label class="form-label">Nombre Completo *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ej. Julio César" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Teléfono *</label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Ej. 3001234567" />
                        </div>
                        <div class="col-md-5">
                            <label class="form-label">Contacto de Emergencia</label>
                            <asp:TextBox ID="txtContactoEmergencia" runat="server" CssClass="form-control" placeholder="Nombre del familiar" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Teléfono de Emergencia</label>
                            <asp:TextBox ID="txtTelefonoEmergencia" runat="server" CssClass="form-control" placeholder="Teléfono del familiar" />
                        </div>
                        <div class="col-md-3 d-flex align-items-end">
                            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar Cliente" CssClass="btn btn-primary w-100" OnClick="btnRegistrar_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Tabla de Clientes -->
            <div class="card shadow-sm">
                <div class="card-body">
                    <asp:GridView ID="gvClientes" runat="server" CssClass="table table-hover" AutoGenerateColumns="False" EmptyDataText="No hay clientes registrados.">
                        <Columns>
                            <asp:BoundField DataField="IdCliente" HeaderText="ID" />
                            <asp:BoundField DataField="Documento" HeaderText="Documento" />
                            <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre Completo" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:BoundField DataField="ContactoEmergencia" HeaderText="Contacto Emergencia" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>