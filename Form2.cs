using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SumarElementosListbox
{
    public partial class Form2 : Form
    {
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=remuneraciones;Uid=root;Pwd=;";

        private int intentosFallidos = 0;
        private const int MAX_INTENTOS = 3;

        public Form2()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Por favor ingresa usuario y contraseña.",
                                "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidarCredenciales(usuario, clave))
            {
                // Login exitoso: abre el formulario principal
                Form1 frmPrincipal = new Form1();
                frmPrincipal.Show();
                this.Hide(); // Oculta el login (no lo cierra para que la app siga viva)
            }
            else
            {
                intentosFallidos++;
                int restantes = MAX_INTENTOS - intentosFallidos;

                if (intentosFallidos >= MAX_INTENTOS)
                {
                    MessageBox.Show("Has superado el número máximo de intentos.\nLa aplicación se cerrará.",
                                    "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show($"Usuario o contraseña incorrectos.\nIntentos restantes: {restantes}",
                                    "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
        }

        private bool ValidarCredenciales(string usuario, string clave)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM usuarios
                                     WHERE usuario = @usuario
                                       AND contrasena = @clave
                                       AND activo = 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@clave", clave);
                        int resultado = Convert.ToInt32(cmd.ExecuteScalar());
                        return resultado > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión con la base de datos:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Permitir presionar ENTER para ingresar
        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnIngresar_Click(sender, e);
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtClave.Focus();
        }
    }
}