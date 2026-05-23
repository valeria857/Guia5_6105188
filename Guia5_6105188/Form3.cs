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
    public partial class Form3 : Form
    {
        //variables
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        public Form3()
        {

            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }
        public void llenar()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_Cliente FROM CLIENTES", conn);
            da.Fill(ds, "CLIENTES");
            cbCliente.DataSource = ds.Tables[0].DefaultView;
            cbCliente.ValueMember = "id_Cliente";
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            llenar();
        }

        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            int numero;
            if (!Int32.TryParse(this.cbCliente.Text, out numero))
            {
                // Bloque vacío en la imagen
            }
            else
            {
                try
                {
                    conn.Open();
                    int num1 = int.Parse(cbCliente.Text);
                    string seleccion;
                    seleccion = "SELECT * FROM CLIENTES WHERE Id_Cliente = " + num1;

                    da1 = new SqlDataAdapter(seleccion, conn);
                    SqlParameter prm = new SqlParameter("Id_Cliente", SqlDbType.Int);

                    prm.Value = num1;
                    da1.SelectCommand.Parameters.Add(prm);
                    dr1 = da1.SelectCommand.ExecuteReader();

                    while (dr1.Read())
                    {
                        lbNombreC.Visible = true;
                        lbNombreC.Text = dr1["NombreCliente"].ToString().Trim();
                    }

                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex + "");
                }

                if (dr1 != null)
                {
                    dr1.Close();
                }
            }
        }

        private void btnIngresarP_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertPedido;
                insertPedido = "INSERT INTO PEDIDOS(id_Cliente, CantitadPedido, FechaPedido)";
                insertPedido += "VALUES (@id_Cliente, @CantitadPedido, @FechaPedido)";

                insert1 = new SqlCommand(insertPedido, conn);

                // Parámetro ID Cliente
                insert1.Parameters.Add(new SqlParameter("@id_Cliente", SqlDbType.Int));
                insert1.Parameters["@id_Cliente"].Value = cbCliente.Text;

                // Parámetro Cantidad
                insert1.Parameters.Add(new SqlParameter("@CantitadPedido", SqlDbType.Int));
                insert1.Parameters["@CantitadPedido"].Value = nUDcant.Value;

                // Parámetro Fecha
                insert1.Parameters.Add(new SqlParameter("@FechaPedido", SqlDbType.VarChar, 200));
                insert1.Parameters["@FechaPedido"].Value = dTime1.Text;

                insert1.ExecuteNonQuery();

                // Limpiar controles
                cbCliente.Text = "";
                nUDcant.Value = 0;
                dTime1.Text = "";

                MessageBox.Show("Registro agregado...", "Pedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue agregado...", "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarP_Click(object sender, EventArgs e)
        {
            cbCliente.Text = "";
            nUDcant.Value = 0; 
            dTime1.Text = "";
            lbNombreC.Text = "";
        }

        private void btnVolverP_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }

        private void btnEliminarP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbCliente.Text))
            {
                MessageBox.Show("Seleccione el ID de Cliente para eliminar sus pedidos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resp = MessageBox.Show("¿Desea eliminar TODOS los pedidos de este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.No) return;

            try
            {
                conn.Open();
                // Eliminamos todos los pedidos vinculados al ID de cliente seleccionado
                string deletePedido = "DELETE FROM PEDIDOS WHERE id_Cliente = @id_Cliente";

                insert1 = new SqlCommand(deletePedido, conn);
                insert1.Parameters.AddWithValue("@id_Cliente", cbCliente.Text);

                int filas = insert1.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show("Se eliminaron " + filas + " pedido(s) del cliente correctamente.", "Mantenimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpieza usando el método correcto según el tipo de control que tienes
                    cbCliente.Text = "";
                    nUDcant.Value = 0;
                    dTime1.Text = "";
                    lbNombreC.Text = "";
                }
                else
                {
                    MessageBox.Show("Este cliente no tiene pedidos registrados.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error al intentar eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
