
using MySql.Data.MySqlClient;
using CapaEntidad;
using System.Windows.Forms;
using System.Data;

namespace CapaDatos
{
    public class CDCliente
    {
        //Establecemos los datos que agregamos en Mysql anteriormente
        string CadenaConexion = "Server=localhost;User=root;Password=123456;Port=3306;database=curso_cs";

        public void PruebaConexion()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);

            //Manda mensaje de error, si la conexión hay algo inconcluso
            try
            {
                mySqlConnection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectarse.." + ex.Message);
                return;
            }
            //Cerramos para que no genere error a futuro
            mySqlConnection.Close();    

            MessageBox.Show("Conectado!!");
        }
        public void Crear(CECliente cE)
        {
            //creamos un variable donde vaya dirigido los datos de Clientes
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            //Nombre de la tabla + campos + Nombres que tienen aca en VS
            string Query = "INSERT INTO `clientes` (`Nombre`, `Apellido`, `Foto`) VALUES ('" +cE.Nombre +"','" +cE.Apellido + "','" +MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) +"');";
            MySqlCommand mySqlCommand = new MySqlCommand(Query,mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registrado!!");

        }

        public void Editar(CECliente cE)
        {
            
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "UPDATE `clientes` SET `Nombre`='" +cE.Nombre + "', `Apellido`='" +cE.Apellido + "', `Foto`='" +MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "' WHERE  `Id`='" +cE.Id + "';";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registrado Actualizado!!");

        }

        public void Eliminar(CECliente cE)
        {

            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "DELETE FROM `clientes` WHERE  `Id`='" +cE.Id + "';";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("Registrado Eliminado!!");

        }

        public DataSet Listar()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
           
            string Query = "SELECT * FROM `clientes` LIMIT 1000;";
            MySqlDataAdapter Adaptador;
            DataSet dataSet = new DataSet();

            Adaptador = new MySqlDataAdapter(Query, mySqlConnection);
            Adaptador.Fill(dataSet,"tbl"); //Referencia para el nombre de la tabla clientes

            return dataSet;
        }

    }

    
    
}
