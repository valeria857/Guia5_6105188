using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Guia5_6105188
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            //la conecion a usar con autentificacion de windows
            //Indicando la base de datos master
            SqlConnection cnn = new SqlConnection(
                "server=.\\SQLEXPRESS; database=master; integrated security=yes");
            //La orden T-SQL para crear la base de datos es
            string CrearBD = "CREATE DATABASE " + "BD_Avanzada";

            //---creacion de la tabla clientes---
            string tClientes = "USE BD_Avanzada;" +
                "CREATE TABLE CLIENTES(" +
                "id_Cliente int IDENTITY(1,1)," +
                "NombreCliente varchar(40)" +
                "CONSTRAINT PK_cliente PRIMARY KEY(id_Cliente));" ;

            //---creacion de la tabla pedidos---
            string tPedidos = "USE BD_Avanzada;" +
                "CREATE TABLE PEDIDOS(" +
                "id_Pedido int IDENTITY(1,1)," +
                "id_Cliente int not null," +
                "CantitadPedido int," +
                "FechaPedido varchar(70)," +
                "CONSTRAINT PK_pedido PRIMARY KEY(id_Pedido)," +
                "CONSTRAINT FK_Cliente FOREIGN KEY(id_Cliente)" +
                "REFERENCES CLIENTES(id_Cliente));";

            //---creacion de la tabla Libros---
            string tLibros = "USE BD_Avanzada;" +
                "CREATE TABLE LIBROS(" +
                "id_Libro int IDENTITY(1,1)," +
                "NombreLibro varchar(200)," +
                "AñoLanzamiento int," + 
                "Genero varchar(50)," +  
                "CONSTRAINT PK_libro PRIMARY KEY(id_Libro));";

            SqlCommand cmd = new SqlCommand(CrearBD, cnn);
            SqlCommand cmd1 = new SqlCommand(tClientes, cnn);
            SqlCommand cmd2 = new SqlCommand(tPedidos, cnn);
            SqlCommand cmd3 = new SqlCommand(tLibros, cnn);

            try
            {
                cnn.Open();
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                cmd2.ExecuteNonQuery();
                cmd3.ExecuteNonQuery();
                cnn.Close();
                MessageBox.Show("Base de datos" + 
                    "\nCreada correctamente...", "Generar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error al crear la base de Datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Form2 formu1 = new Form2();
            formu1.Show();
            this.Hide();
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            Form3 formu1 = new Form3();
            formu1.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            Form4 formu1 = new Form4();
            formu1.Show();
            this.Hide();
        }
    }
}
