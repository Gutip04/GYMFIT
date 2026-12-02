using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class ClienteBLL
    {
        ClienteDAL objClienteDAL = new ClienteDAL();

        // Listar clientes
        public List<Cliente> Listar()
        {
            return objClienteDAL.Listar();
        }

        // Buscar cliente por documento
        public Cliente BuscarPorDocumento(string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                throw new Exception("Debe ingresar el documento.");

            return objClienteDAL.BuscarPorDocumento(documento);
        }

        // Registrar cliente
        public bool Registrar(Cliente obj)
        {
            if (obj == null)
                throw new Exception("El cliente no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(obj.Documento))
                throw new Exception("El documento es obligatorio.");

            if (string.IsNullOrWhiteSpace(obj.NombreCompleto))
                throw new Exception("El nombre es obligatorio.");

            // Verificar si el documento ya existe
            Cliente existente = objClienteDAL.BuscarPorDocumento(obj.Documento);

            if (existente != null)
                throw new Exception("El documento ya está registrado.");

            return objClienteDAL.Registrar(obj);
        }
    }
}
