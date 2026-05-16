using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   // <-- Requiere el conector NuGet (ver instrucciones)

namespace SumarElementosListbox
{
    public partial class Form1 : Form
    {
        // -------------------------------------------------------
        //  CADENA DE CONEXIÓN
        //  Ajusta usuario/contraseña si los cambiaste en XAMPP
        // -------------------------------------------------------
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=remuneraciones;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        // -------------------------------------------------------
        //  AL CARGAR EL FORMULARIO: llena el combo Y carga datos
        // -------------------------------------------------------
        
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarCondiciones();   // <-- carga desde MySQL en lugar del código fijo
            CargarDesdeBD();
        }

        // -------------------------------------------------------
        //  NUEVO MÉTODO: carga las condiciones desde MySQL
        // -------------------------------------------------------
        private void CargarCondiciones()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT nombre FROM condiciones ORDER BY id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        cbxCondicion.Items.Clear();
                        while (reader.Read())
                        {
                            cbxCondicion.Items.Add(reader["nombre"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar condiciones:\n" + ex.Message,
                                "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        //  CARGAR los registros guardados desde MySQL
        // -------------------------------------------------------
        private void CargarDesdeBD()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT colaborador, sueldo_basico, condicion, descuento, sueldo_neto FROM planilla ORDER BY id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        double total = 0;
                        while (reader.Read())
                        {
                            lsbColaboradores.Items.Add(reader["colaborador"].ToString());
                            lsbBasico.Items.Add(Convert.ToDouble(reader["sueldo_basico"]));
                            lsbCondicion.Items.Add(reader["condicion"].ToString());
                            lsbDescuento.Items.Add(Convert.ToDouble(reader["descuento"]));
                            double neto = Convert.ToDouble(reader["sueldo_neto"]);
                            lsbS_Neto.Items.Add(neto);
                            total += neto;
                        }
                        lblPlanilla.Text = total.ToString("F2");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message,
                                "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        //  GUARDAR un colaborador en MySQL
        // -------------------------------------------------------
        private void GuardarEnBD(string nombre, double sueldoB, string condicion,
                                  string sistema, double descuento, double sueldoNeto)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO planilla
                                     (colaborador, sueldo_basico, condicion, sistema, descuento, sueldo_neto)
                                     VALUES (@nombre, @sueldoB, @condicion, @sistema, @descuento, @sueldoNeto)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@sueldoB", sueldoB);
                        cmd.Parameters.AddWithValue("@condicion", condicion);
                        cmd.Parameters.AddWithValue("@sistema", sistema);
                        cmd.Parameters.AddWithValue("@descuento", descuento);
                        cmd.Parameters.AddWithValue("@sueldoNeto", sueldoNeto);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en base de datos:\n" + ex.Message,
                                "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------
        //  BOTÓN AGREGAR
        // -------------------------------------------------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(textColaborador.Text))
            {
                MessageBox.Show("Ingresa el nombre del colaborador.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(textSueldo.Text, out double sueldoB))
            {
                MessageBox.Show("El sueldo básico debe ser un número.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbxCondicion.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona una condición.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = textColaborador.Text.Trim();
            string condicion = cbxCondicion.SelectedItem.ToString();
            string sistema = rbtAfp.Checked ? "AFP" : "ONP";
            double descuento = rbtAfp.Checked ? sueldoB * 0.11 : sueldoB * 0.13;
            double sueldoNeto = sueldoB - descuento;

            // Guardar en MySQL ANTES de agregar a los ListBox
            GuardarEnBD(nombre, sueldoB, condicion, sistema, descuento, sueldoNeto);

            // Agregar a los ListBox (comportamiento original)
            lsbColaboradores.Items.Add(nombre);
            lsbBasico.Items.Add(sueldoB);
            lsbCondicion.Items.Add(condicion);
            lsbDescuento.Items.Add(descuento);
            lsbS_Neto.Items.Add(sueldoNeto);

            // Recalcular total planilla
            double total = 0;
            foreach (object item in lsbS_Neto.Items)
                total += Convert.ToDouble(item);
            lblPlanilla.Text = total.ToString("F2");

            limpiar();
        }

        // -------------------------------------------------------
        //  BOTÓN QUITAR
        // -------------------------------------------------------
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            int i = lsbColaboradores.SelectedIndex;
            if (i >= 0)
            {
                // Opcional: podrías eliminar también de la BD aquí si lo necesitas
                lsbS_Neto.Items.RemoveAt(i);
                lsbDescuento.Items.RemoveAt(i);
                lsbBasico.Items.RemoveAt(i);
                lsbCondicion.Items.RemoveAt(i);
                lsbColaboradores.Items.RemoveAt(i);
            }

            double total = 0;
            foreach (object item in lsbS_Neto.Items)
                total += Convert.ToDouble(item);
            lblPlanilla.Text = total.ToString("F2");
        }

        private void limpiar()
        {
            textColaborador.Clear();
            textSueldo.Clear();
            cbxCondicion.SelectedIndex = -1;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
