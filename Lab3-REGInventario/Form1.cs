using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab3_REGInventario.Data;
using Lab3_REGInventario.Models;
using Lab3_REGInventario.Repositories;
using RepoDb;

namespace Lab3_REGInventario
{
    public partial class Form1 : Form
    {
        private string connectionString;
        private Repository<Usuario> usuarioRepository;

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                DatabaseHelper.ConnectionString = connectionString;
                
                await DatabaseHelper.InitializeDatabaseAsync();
                
                usuarioRepository = new Repository<Usuario>(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la aplicación: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
                {
                    MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = new SqlConnection(connectionString))
                {
                    var usuarios = await connection.QueryAsync<Usuario>(where: new { NombreUsuario = txtUsuario.Text });
                    var usuario = usuarios?.FirstOrDefault();

                    if (usuario != null && usuario.Contraseña == txtContraseña.Text)
                    {
                        this.Hide();
                        Form2 form2 = new Form2(connectionString);
                        form2.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtContraseña.Clear();
                        txtUsuario.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al autenticar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

//Autoevaluacion Lab 3:
// Carlos Manuel Hernandez Rodriguez   Autoevluacion: 9/10
