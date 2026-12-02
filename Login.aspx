<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CapaPresentacion.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login - GymSystem</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light d-flex align-items-center justify-content-center" style="height: 100vh;">
    <form id="form1" runat="server" class="card shadow-sm p-4" style="width: 380px;">
        <h4 class="text-center mb-4 fw-bold text-primary">GymSystem</h4>
        
        <asp:Label ID="lblMensaje" runat="server" CssClass="alert alert-danger d-none" />

        <div class="mb-3">
            <label class="form-label">Usuario</label>
            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Ej. admin" />
        </div>
        <div class="mb-3">
            <label class="form-label">Contraseña</label>
            <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" TextMode="Password" />
        </div>
        <asp:Button ID="btnIngresar" runat="server" Text="Iniciar Sesión" CssClass="btn btn-primary w-100" OnClick="btnIngresar_Click" />
    </form>
</body>
</html>