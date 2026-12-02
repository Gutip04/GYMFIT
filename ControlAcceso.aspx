<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ControlAcceso.aspx.cs" Inherits="GYMFIT.ControlAcceso" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Control de Acceso - GYMFIT</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="ControlAcceso.aspx">GYMFIT</a>
                <div class="navbar-nav">
                    <a class="nav-link active" href="ControlAcceso.aspx">Control Acceso</a>
                    <a class="nav-link" href="Clientes.aspx">Clientes</a>
                    <a class="nav-link" href="Membresias.aspx">Membresías</a>
                    <a class="nav-link" href="Planes.aspx">Planes</a>
                    <a class="nav-link" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <div class="container">
            <div class="row justify-content-center mt-4">
                <div class="col-md-7">
                    <div class="card shadow-sm text-center p-4">
                        <h3 class="mb-3">Control de Acceso - Recepción</h3>
                        <p class="text-muted">Ingrese o escanee el documento del cliente para validar su ingreso</p>

                        <div class="input-group input-group-lg mb-4">
                            <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control text-center" placeholder="Número de Documento" autofocus="true" />
                            <asp:Button ID="btnValidar" runat="server" Text="Validar Ingreso" CssClass="btn btn-primary" OnClick="btnValidar_Click" />
                        </div>

                        <asp:Panel ID="pnlResultado" runat="server" Visible="false" CssClass="p-4 rounded">
                            <h2 id="lblEstadoAcceso" runat="server" class="fw-bold mb-2"></h2>
                            <h4 id="lblClienteInfo" runat="server" class="mb-2"></h4>
                            <p id="lblDetalleMembresia" runat="server" class="mb-0 fs-5"></p>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>