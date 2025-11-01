using System;
using System.Windows.Forms;
using CapaEntidad;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
    public class CNCliente
    {
        CDCliente cDCliente = new CDCliente();
        public bool ValidarDatos(CECliente cliente)
        {
            bool Resultado = true;

            //Condicional para devolver el resultado si esta en blanco
            if (cliente.Nombre == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El nombre es obligatorio");
            }
            if (cliente.Apellido == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("El apellido es obligatorio");
            }

            if (cliente.Foto == null)
            {
                Resultado = false;
                MessageBox.Show("La foto es obligatoria");
            }


            return Resultado;
        }
        //Directamente la conexion
        public void PruebaMySql()
        {
            cDCliente.PruebaConexion();
        }
        
        public void CrearCliente(CECliente cE)
        {
            cDCliente.Crear(cE);
        }
        public void EditarCliente(CECliente cE)
        {
            cDCliente.Editar(cE);
        }
        public void EliminarCliente(CECliente cE)
        {
            cDCliente.Eliminar(cE);
        }


        public DataSet ObtenerDatos()
        {
            return cDCliente.Listar();
        }
    }
}
