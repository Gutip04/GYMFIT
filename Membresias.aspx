<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Membresias.aspx.cs" Inherits="GYMFIT.Membresias" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Membresías - GYMFIT</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <!-- Barra de Navegación -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="ControlAcceso.aspx">GYMFIT</a>
                <div class="navbar-nav">
                    <a class="nav-link" href="ControlAcceso.aspx">Control Acceso</a>
                    <a class="nav-link" href="Clientes.aspx">Clientes</a>
                    <a class="nav-link active" href="Membresias.aspx">Membresías</a>
                    <a class="nav-link" href="Planes.aspx">Planes</a>
                    <a class="nav-link" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <!-- Contenido Principal -->
        <div class="container">
            <h3 class="mb-4">Venta de Membresías y Pagos</h3>

            <asp:Label ID="lblAlerta" runat="server" Visible="false" />

            <div class="card shadow-sm">
                <div class="card-body">
                    <!-- Paso 1: Buscar Cliente -->
                    <div class="row g-3 mb-4 pb-3 border-bottom">
                        <div class="col-md-4">
                            <label class="form-label fw-bold">1. Documento del Cliente</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtDocumentoBuscar" runat="server" CssClass="form-control" placeholder="Ingrese documento" />
                                <asp:Button ID="btnBuscarCliente" runat="server" Text="Buscar" CssClass="btn btn-secondary" OnClick="btnBuscarCliente_Click" />
                            </div>
                        </div>
                        <div class="col-md-8 d-flex align-items-end">
                            <asp:HiddenField ID="hfIdCliente" runat="server" Value="0" />
                            <asp:TextBox ID="txtNombreCliente" runat="server" CssClass="form-control bg-light" ReadOnly="true" placeholder="Aquí aparecerá el nombre del cliente..." />
                        </div>
                    </div>

                    <!-- Paso 2: Datos de Membresía y Pago -->
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label fw-bold">2. Seleccionar Plan</label>
                            <asp:DropDownList ID="ddlPlanes" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlPlanes_SelectedIndexChanged" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Fecha de Inicio</label>
                            <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="ddlPlanes_SelectedIndexChanged" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Fecha de Vencimiento</label>
                            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-control bg-light" TextMode="Date" ReadOnly="true" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label fw-bold">3. Monto a Pagar ($)</label>
                            <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Método de Pago</label>
                            <asp:DropDownList ID="ddlMetodoPago" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Seleccione --" Value="" />
                                <asp:ListItem Text="Efectivo" Value="Efectivo" />
                                <asp:ListItem Text="Transferencia / Nequi" Value="Transferencia" />
                                <asp:ListItem Text="Tarjeta Débito/Crédito" Value="Tarjeta" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4 d-flex align-items-end">
                            <asp:Button ID="btnGuardarMembresia" runat="server" Text="Registrar Membresía y Cobrar" CssClass="btn btn-success w-100" OnClick="btnGuardarMembresia_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>