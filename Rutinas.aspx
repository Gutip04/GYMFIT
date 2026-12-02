<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Rutinas.aspx.cs" Inherits="GYMFIT.Rutinas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Rutinas - GYMFIT</title>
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
                    <a class="nav-link" href="Planes.aspx">Planes</a>
                    <a class="nav-link active" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <div class="container">
            <h3 class="mb-4">Rutinas de Entrenamiento</h3>
            <asp:Label ID="lblAlerta" runat="server" Visible="false" />

            <!-- Buscar Cliente -->
            <div class="card shadow-sm mb-4">
                <div class="card-body">
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label fw-bold">Buscar Cliente por Documento</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtDocumentoBuscar" runat="server" CssClass="form-control" placeholder="Documento" />
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-secondary" OnClick="btnBuscar_Click" />
                            </div>
                        </div>
                        <div class="col-md-8 d-flex align-items-end">
                            <asp:HiddenField ID="hfIdCliente" runat="server" Value="0" />
                            <asp:TextBox ID="txtNombreCliente" runat="server" CssClass="form-control bg-light" ReadOnly="true" placeholder="Cliente seleccionado..." />
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <!-- Columna Izquierda: Asignar Rutina -->
                <div class="col-md-5 mb-4">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <h5 class="card-title mb-3">Asignar Nueva Rutina</h5>
                            <div class="mb-3">
                                <label class="form-label">Entrenador Responsable</label>
                                <asp:DropDownList ID="ddlEntrenadores" runat="server" CssClass="form-select" />
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Objetivo</label>
                                <asp:TextBox ID="txtObjetivo" runat="server" CssClass="form-control" placeholder="Ej. Hipertrofia / Pérdida de peso" />
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Descripción de Ejercicios</label>
                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Día 1: Pecho y Tríceps..." />
                            </div>
                            <asp:Button ID="btnGuardarRutina" runat="server" Text="Guardar Rutina" CssClass="btn btn-primary w-100" OnClick="btnGuardarRutina_Click" />
                        </div>
                    </div>
                </div>

                <!-- Columna Derecha: Historial de Rutinas -->
                <div class="col-md-7">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <h5 class="card-title mb-3">Historial de Rutinas del Cliente</h5>
                            <asp:GridView ID="gvRutinas" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False" EmptyDataText="Busque un cliente para ver sus rutinas.">
                                <Columns>
                                    <asp:BoundField DataField="Objetivo" HeaderText="Objetivo" />
                                    <asp:BoundField DataField="DescripcionRutina" HeaderText="Detalle" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>