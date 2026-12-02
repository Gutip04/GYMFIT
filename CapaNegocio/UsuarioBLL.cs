using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class UsuarioBLL
    {
        UsuarioDAL objUsuarioDAL = new UsuarioDAL();

        // Validar inicio de sesión
        public Usuario ValidarLogin(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new Exception("Debe ingresar el nombre de usuario.");

            if (string.IsNullOrWhiteSpace(contrasena))
                throw new Exception("Debe ingresar la contraseña.");

            return objUsuarioDAL.ValidarLogin(nombreUsuario, contrasena);
        }

        // Listar usuarios
        public List<Usuario> Listar()
        {
            return objUsuarioDAL.Listar();
        }

        // Listar roles
        public List<Rol> ListarRoles()
        {
            return objUsuarioDAL.ListarRoles();
        }

        // Registrar usuario
        public bool Registrar(Usuario obj)
        {
            if (obj == null)
                throw new Exception("El usuario no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(obj.Documento))
                throw new Exception("El documento es obligatorio.");

            if (string.IsNullOrWhiteSpace(obj.NombreCompleto))
                throw new Exception("El nombre completo es obligatorio.");

            if (string.IsNullOrWhiteSpace(obj.NombreUsuario))
                throw new Exception("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(obj.ContrasenaHash))
                throw new Exception("La contraseña es obligatoria.");

            if (obj.IdRol <= 0)
                throw new Exception("Debe seleccionar un rol válido.");

            return objUsuarioDAL.Registrar(obj);
        }
    }
}
