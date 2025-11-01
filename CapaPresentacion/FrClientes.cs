using System.Windows.Forms;
using CapaDatos;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrClientes : Form

    {
        CNCliente cNCliente = new CNCliente();
        public FrClientes()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //LIMPIAR CAMPOS
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarForm();

        }

        private void LimpiarForm()
        {
            txtId.Value = 0;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            picFoto.Image = null;

        }

        //Carga la foto del cliente
        private void lnkFoto_LinkClicked_2(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofdFoto.FileName = string.Empty;


            if (ofdFoto.ShowDialog() == DialogResult.OK)
            {
                picFoto.Load(ofdFoto.FileName);
            }
            ofdFoto.FileName = string.Empty;

        }
        // Guarda los campos
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bool Resultado;

            CECliente cECliente = new CECliente();
            cECliente.Id = (int)txtId.Value;
            cECliente.Nombre = txtNombre.Text;
            cECliente.Apellido = txtApellido.Text;
            cECliente.Foto = picFoto.ImageLocation;

            //Valida desde la capa Negocio

            Resultado = cNCliente.ValidarDatos(cECliente);

            //Si lo hace correctamente, mandara un mensaje 
            //Despues del cambio solo se guarda
            if (Resultado == false)
            {
                return;
            }

            //Dependiendo si el id ya esta ocupado, realiza la accion de crearlo o actualizar el ya hecho
            if (cECliente.Id == 0)
            {
                cNCliente.CrearCliente(cECliente);
            }
            else
            {
                cNCliente.EditarCliente(cECliente);
            }

            
            CargarDatos();
            LimpiarForm();

        }
        //Cambio a funcion eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Value == 0) return;
            if (MessageBox.Show("Deseas eliminar el registro?", "Titulo",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CECliente cE = new CECliente();
                cE.Id= (int)txtId.Value;
                cNCliente.EliminarCliente(cE);
                CargarDatos();
                LimpiarForm();
            }
        }

        private void FrClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        //se cambio para que carge en la clase de frclientes
        private void CargarDatos()
        {
            gridDatos.DataSource = cNCliente.ObtenerDatos().Tables["tbl"];
        }

        private void gridDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Value = (int)gridDatos.CurrentRow.Cells["id"].Value;
            txtNombre.Text= gridDatos.CurrentRow.Cells["nombre"].Value.ToString();
            txtApellido.Text = gridDatos.CurrentRow.Cells["apellido"].Value.ToString();
            picFoto.Load(gridDatos.CurrentRow.Cells["foto"].Value.ToString());
        }
    }
}
