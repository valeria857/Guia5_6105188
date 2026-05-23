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
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();

            //Objeto de conexión
            conexion cn = new conexion();
            //Acceso a la función conec de la clase conexión
            cn.conec();
            //Variable para la cadena de conexión
            sCn = cn.cadena;
            //Conexión
            conn = new SqlConnection(sCn);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                //Variable insertar
                string insertCliente;
                insertCliente = "INSERT INTO CLIENTES(NombreCliente)";
                insertCliente += " VALUES (@nombreCliente)";
                insert1 = new SqlCommand(insertCliente, conn);
                insert1.Parameters.Add(
                    new SqlParameter("@nombreCliente", SqlDbType.VarChar));
                insert1.Parameters["@nombreCliente"].Value = txtCliente.Text;
                insert1.ExecuteNonQuery();
                txtCliente.Clear();
                MessageBox.Show("Registro ingresado...", "Ingresar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue ingresado...",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        private void btnVolverC_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();    
        }

        private void btnEliminarC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Escriba el nombre exacto del cliente que desea eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resp = MessageBox.Show("¿Está seguro que desea eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.No) return;

            try
            {
                conn.Open();
                // Eliminamos por nombre que es lo que digita el usuario en tu txtCliente
                string deleteCliente = "DELETE FROM CLIENTES WHERE NombreCliente = @NombreCliente";

                insert1 = new SqlCommand(deleteCliente, conn); // Reutilizamos tu variable insert1
                insert1.Parameters.AddWithValue("@NombreCliente", txtCliente.Text);

                int filas = insert1.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show("Cliente eliminado de la base de datos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCliente.Clear();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún cliente con ese nombre.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error: El cliente tiene pedidos asignados y no se puede borrar.\n" + ex.Message, "Error de Llave Foránea", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
