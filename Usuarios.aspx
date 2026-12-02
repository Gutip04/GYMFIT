<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="GYMFIT.Usuarios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Personal y Novedades - GYMFIT</title>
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
                    <a class="nav-link" href="Rutinas.aspx">Rutinas</a>
                    <a class="nav-link active" href="Usuarios.aspx">Personal</a>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <h3 class="mb-4">Gestión de Personal y Novedades</h3>
            <asp:Label ID="lblAlerta" runat="server" Visible="false" />

            <!-- SECCIÓN 1: REGISTRO DE USUARIOS / EMPLEADOS -->
            <div class="card shadow-sm mb-4">
                <div class="card-body">
                    <h5 class="card-title mb-3">Registrar Nuevo Empleado / Usuario</h5>
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label">Documento</label>
                            <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Nombre Completo</label>
                            <asp:TextBox ID="txtNombreCompleto" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Rol</label>
                            <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Nombre de Usuario</label>
                            <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Contraseña</label>
                            <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" TextMode="Password" />
                        </div>
                        <div class="col-md-3 d-flex align-items-end">
                            <asp:Button ID="btnRegistrarUsuario" runat="server" Text="Registrar Usuario" CssClass="btn btn-primary w-100" OnClick="btnRegistrarUsuario_Click" />
                        </div>
                    </div>

                    <hr class="my-4" />
                    <h6>Personal Registrado</h6>
                    <asp:GridView ID="gvUsuarios" runat="server" CssClass="table table-sm table-hover" AutoGenerateColumns="False" EmptyDataText="No hay usuarios registrados.">
                        <Columns>
                            <asp:BoundField DataField="IdUsuario" HeaderText="ID" />
                            <asp:BoundField DataField="Documento" HeaderText="Documento" />
                            <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre" />
                            <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- SECCIÓN 2: NOVEDADES DEL PERSONAL -->
            <div class="row">
                <div class="col-md-5 mb-4">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <h5 class="card-title mb-3">Registrar Novedad del Personal</h5>
                            <div class="mb-3">
                                <label class="form-label">Empleado</label>
                                <asp:DropDownList ID="ddlUsuariosNovedad" runat="server" CssClass="form-select" />
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Tipo de Registro</label>
                                <asp:DropDownList ID="ddlTipoNovedad" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="-- Seleccione --" Value="" />
                                    <asp:ListItem Text="Turno / Asistencia" Value="Turno" />
                                    <asp:ListItem Text="Incapacidad / Permiso" Value="Permiso" />
                                    <asp:ListItem Text="Llamado de Atención" Value="Observacion" />
                                    <asp:ListItem Text="Otro" Value="Otro" />
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Detalle</label>
                                <asp:TextBox ID="txtDetalleNovedad" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>
                            <asp:Button ID="btnGuardarNovedad" runat="server" Text="Registrar Novedad" CssClass="btn btn-dark w-100" OnClick="btnGuardarNovedad_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-md-7">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <h5 class="card-title mb-3">Historial de Novedades</h5>
                            <asp:GridView ID="gvNovedades" runat="server" CssClass="table table-bordered table-sm" AutoGenerateColumns="False" EmptyDataText="No hay novedades registradas.">
                                <Columns>
                                    <asp:BoundField DataField="IdUsuario" HeaderText="ID Emp." />
                                    <asp:BoundField DataField="TipoRegistro" HeaderText="Tipo" />
                                    <asp:BoundField DataField="Detalle" HeaderText="Detalle" />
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