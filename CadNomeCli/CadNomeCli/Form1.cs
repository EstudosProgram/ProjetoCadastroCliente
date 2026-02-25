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

namespace CadNomeCli
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Click(object sender, EventArgs e)
        {

        }

        private void BtnSalvarNomeCliente_Click(object sender, EventArgs e)
        {
            string cnx = "Data Source=localhost;Initial Catalog=DB01;User ID=sa;Password=fiap;Encrypt=False";
            string query = "INSERT INTO dbo.tbCliente(Nome)VALUES('"+TxtNome.Text+"')";

            SqlConnection con = new SqlConnection(cnx);
            SqlCommand cmd = new SqlCommand(query,con);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sucesso!");
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                MessageBox.Show("Falhou!");
            }
            finally
            { 
                con.Close(); 
            }
        }
    }
}
