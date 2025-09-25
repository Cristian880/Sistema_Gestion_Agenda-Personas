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

namespace Gestor_Agenda_Electronica
{
    public partial class BusquedaDePersonas : Form
    {
        private readonly GestorDB gestor = new GestorDB();
        private ErrorProvider errorProvider1;
        private readonly string conexionConDB = "Server=DESKTOP-CUUOMB2;Database=Agenda_electronica;Integrated Security=True;";

        public BusquedaDePersonas()
        {
            InitializeComponent();
            InicializarComponentesPersonalizados();
            ConfigurarEventos();
            LimpiarCamposResultado();
        }
        private void LimpiarCamposResultado()
        {
            try
            {
                EspacioID.Text = "";
                EspacioNombre.Text = "";
                EspacioApellido.Text = "";
                EspacioFecha.Text = "";
                EspacioDireccion.Text = "";
                EspacioGenero.Text = "";
                EspacioEstado.Text = "";
                EspacioMovil.Text = "";
                EspacioTelefono.Text = "";
                EspacioCorreo.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al limpiar campos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void InicializarComponentesPersonalizados()
        {
            errorProvider1 = new ErrorProvider(this);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ConfigurarEventos()
        {
            errorProvider1.Clear();
            txtID.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    errorProvider1.SetError(txtID, "Solo se permiten números");
                }
                else
                {
                    errorProvider1.SetError(txtID, "");
                }
            };
        }


        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                LimpiarCamposResultado();

                int id = 0;
                string nombre = txtNombre.Text.Trim();

                // Validar si hay criterios de búsqueda
                if (string.IsNullOrWhiteSpace(txtID.Text) && string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("Ingrese un ID o un nombre para buscar.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar si el ID es un número
                if (!string.IsNullOrWhiteSpace(txtID.Text) && !int.TryParse(txtID.Text, out id))
                {
                    MessageBox.Show("El ID debe ser un número válido.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Depuración: Mostrar los criterios de búsqueda
                MessageBox.Show($"Buscando con ID: {id}, Nombre: '{nombre}'", "Depuración",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Mostrar cursor de espera
                Cursor = Cursors.WaitCursor;

                // Realizar la búsqueda
                bool encontrado = await BuscarRegistro(id, nombre);

                if (!encontrado)
                {
                    MessageBox.Show("No se encontraron resultados con los criterios especificados.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la búsqueda: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Restaurar cursor normal
                Cursor = Cursors.Default;
            }
        }

        private async Task<bool> BuscarRegistro(int id, string nombre)
        {
            using (SqlConnection conexion = new SqlConnection(conexionConDB))
            {
                try
                {
                    await conexion.OpenAsync();

                    // Consulta SQL mejorada
                    string query;

                    if (id > 0)
                    {
                        query = "SELECT * FROM Registro WHERE ID = @ID";
                    }
                    else
                    {
                        query = "SELECT * FROM Registro WHERE Nombre LIKE @Nombre";
                    }

                    MessageBox.Show($"Consulta SQL: {query}", "Depuración", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        if (id > 0)
                        {
                            cmd.Parameters.AddWithValue("@ID", id);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Nombre", "%" + nombre + "%");
                        }

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                // Depuración: Verificar que se encontraron datos
                                MessageBox.Show($"Registro encontrado: ID={reader["ID"]}, Nombre={reader["Nombre"]}",
                                    "Depuración", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Mostrar los resultados en los campos correspondientes
                                MostrarResultado(reader);
                                return true;
                            }
                            else
                            {
                                // Depuración: No se encontraron datos
                                MessageBox.Show("No se encontraron registros con la consulta.",
                                    "Depuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al buscar en la base de datos: {ex.Message}");
                }
            }
        }

        private void MostrarResultado(SqlDataReader reader)
        {
            try
            {
                // Verificar que cada control existe antes de asignarle un valor
                if (EspacioID != null) { EspacioID.Text = reader["ID"].ToString(); }
                if (EspacioNombre != null){ EspacioNombre.Text = reader["Nombre"].ToString(); }
                if (EspacioApellido != null){ EspacioApellido.Text = reader["Apellido"].ToString(); }
                if (EspacioFecha != null) {EspacioFecha.Text = Convert.ToDateTime(reader["FechaNacimiento"]).ToString("yyyy-MM-dd"); }
                if (EspacioDireccion != null){ EspacioDireccion.Text = reader["Direccion"].ToString(); }
                if (EspacioGenero != null){ EspacioGenero.Text = reader["Genero"].ToString();}
                if (EspacioEstado != null){ EspacioEstado.Text = reader["EstadoCivil"].ToString();}
                if (EspacioMovil != null){ EspacioMovil.Text = reader["Movil"].ToString();}
                if (EspacioTelefono != null){ EspacioTelefono.Text = reader["Telefono"].ToString();}
                if (EspacioCorreo != null){ EspacioCorreo.Text = reader["CorreoElectronico"].ToString();}

                // Depuración: Confirmar que se asignaron los valores
                MessageBox.Show("Datos asignados a los controles correctamente.", "Depuración", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al mostrar los resultados: {ex.Message}");
            }
        }
    }
}