using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=.;Initial Catalog=LoginFormDB;Integrated Security=True";


        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username=@username AND Password=@password", conn);

            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                MessageBox.Show("Login Successful!");
            }
            else
            {
                MessageBox.Show("Invalid Credentials.");
            }

            conn.Close();
        }
    }
}