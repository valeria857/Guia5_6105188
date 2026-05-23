using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Guia5_6105188
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private SqlCommand cmd;
        private string sCn;
        public Form4()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLibro.Text) || string.IsNullOrWhiteSpace(txtAño.Text) || string.IsNullOrWhiteSpace(txtGenero.Text))
            {
                MessageBox.Show("Por favor, llene todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                // Agregamos las columnas y los parámetros correspondientes en el INSERT
                string insertLibro = "INSERT INTO LIBROS(NombreLibro, AñoLanzamiento, Genero) VALUES (@NombreLibro, @AñoLanzamiento, @Genero)";

                cmd = new SqlCommand(insertLibro, conn);

                
                cmd.Parameters.Add(new SqlParameter("@NombreLibro", SqlDbType.VarChar, 200));
                cmd.Parameters["@NombreLibro"].Value = txtLibro.Text;
                cmd.Parameters.Add(new SqlParameter("@AñoLanzamiento", SqlDbType.Int));
                cmd.Parameters["@AñoLanzamiento"].Value = int.Parse(txtAño.Text);
                cmd.Parameters.Add(new SqlParameter("@Genero", SqlDbType.VarChar, 50));
                cmd.Parameters["@Genero"].Value = txtGenero.Text;
                cmd.ExecuteNonQuery();

                MessageBox.Show("Libro agregado correctamente...", "Libro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtLibro.Clear();
                txtAño.Clear();
                txtGenero.Clear();

                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error al ingresar el libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarL_Click(object sender, EventArgs e)
        {
            txtLibro.Clear();
            txtAño.Clear();
            txtGenero.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLibro.Text))
            {
                MessageBox.Show("Escriba el nombre exacto del libro que desea eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resp = MessageBox.Show("¿Seguro que desea eliminar este libro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.No) return;

            try
            {
                conn.Open();
                string deleteLibro = "DELETE FROM LIBROS WHERE NombreLibro = @NombreLibro";

                cmd = new SqlCommand(deleteLibro, conn);
                cmd.Parameters.AddWithValue("@NombreLibro", txtLibro.Text);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Libro eliminado con éxito.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtLibro.Clear();
                }
                else
                {
                    MessageBox.Show("No se encontró ningún libro con ese nombre.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("No se puede eliminar el libro porque está asociado a un pedido activo.\nDetalle: " + ex.Message, "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolverL_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }
    }
}
