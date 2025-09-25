using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gestor_Agenda_Electronica
{
    public partial class UI_AgendaElectronica : Form
    {
        private ErrorProvider errorProvider1;
        private readonly GestorDB gestor = new GestorDB();
            
        public UI_AgendaElectronica()
        {
            InitializeComponent();
            InicializarComponentesPersonalizados();
            ConfigurarEventos();
            MostrarRegistro();


            comboBoxEstCivil.Items.AddRange(new object[] { "Soltero/a", "casado/a", "divorciado/a", "viudo/a" });
            comboBoxEstCivil.SelectedIndex = 0;

            comboBoxGenero.Items.AddRange(new object[] { "Masculino", "Femenino", "Otro" });
            comboBoxGenero.SelectedIndex = 0;

           // this.Load += new EventHandler(Form_Load);
        }

        /*private async void Form_Load(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() => {
                MostrarRegistro();
            }));
        }*/
        private void InicializarComponentesPersonalizados() 
        {
            dataGridView1 = new DataGridView();
            errorProvider1 = new ErrorProvider(this);

            btnAgregar.Location = new Point(95, 270);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Text = "AGREGAR";
            btnAgregar.BackColor = Color.LightGreen;
            btnAgregar.FlatStyle = FlatStyle.Flat;

            btnEditar.Location = new Point(245, 270);
            btnEditar.Size = new Size(100, 30);
            btnEditar.Text = "EDITAR";
            btnEditar.BackColor = Color.Yellow;
            btnEditar.FlatStyle = FlatStyle.Flat;

            btnEliminar.Location = new Point(395, 270);
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.BackColor = Color.Red;
            btnEliminar.FlatStyle = FlatStyle.Flat;

            btnBuscar.Location = new Point(545, 270);
            btnBuscar.Size = new Size(100, 30);
            btnBuscar.Text = "BUSCAR REGISTRO";
            btnBuscar.BackColor = Color.Blue;
            btnBuscar.FlatStyle = FlatStyle.Flat;

            dataGridView1.Location = new Point(20, 320); 
            dataGridView1.Size = new Size(740, 220);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.AllowUserToAddRows = false; 
            dataGridView1.AllowUserToDeleteRows = false; 
            dataGridView1.ReadOnly = true; 
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = true;
            ConfigurarDataGridView();

            this.Controls.AddRange(new Control[] {
                dataGridView1
            });

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
        private void ConfigurarEventos()
        {
            btnAgregar.Click += new EventHandler(BtnAgregar_Click);
            btnEditar.Click += new EventHandler(BtnEditar_Click);
            btnEliminar.Click += new EventHandler(BtnEliminar_Click);
            btnBuscar.Click += new EventHandler(BtnBuscar_Click);

            txtTelefono.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '-')
                {
                    e.Handled = true;
                }
            };

            txtMovil.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '-')
                {
                    e.Handled = true;
                }
            };
            txtFecha.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (!DateTime.TryParse(txtFecha.Text, out DateTime fecha))
                {
                    errorProvider1.SetError(txtFecha, "Ingrese una fecha válida (año-mes-dia).");
                    txtFecha.Focus();
                    return;
                }
            };

            txtCorreo.TextChanged += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txtCorreo.Text) && !txtCorreo.Text.Contains("@"))
                {
                    txtCorreo.BackColor = Color.MistyRose;
                }
                else
                {
                    txtCorreo.BackColor = SystemColors.Window;
                }
            };

            this.Load += (s, e) => MostrarRegistro();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            GuardarRegistro(true);
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            GuardarRegistro(false);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(fila.Cells[0].Value);

                DialogResult resultado = MessageBox.Show("¿Está seguro de eliminar este registro?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    gestor.EliminarRegistro(id);
                    MessageBox.Show("Registro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarRegistro();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnBuscar_Click(object sender, EventArgs e)
        { 
           BusquedaDePersonas VentanaBusqueda = new BusquedaDePersonas();
            VentanaBusqueda.Show();
               
        }

        private bool ValidarDatos()
        {
            errorProvider1.Clear();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre es requerido");
                if (esValido) txtNombre.Focus();
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errorProvider1.SetError(txtApellido, "El apellido es requerido");
                if (esValido) txtApellido.Focus();
                esValido = false;
            }

            string fechaTexto = txtFecha.Text.Trim();
            if (string.IsNullOrWhiteSpace(fechaTexto))
            {
                errorProvider1.SetError(txtFecha, "La fecha es requerida");
                if (esValido) txtFecha.Focus();
                esValido = false;
            }
            else
            {
                DateTime fecha;
                if (!(DateTime.TryParseExact(fechaTexto,
                    new[] { "yyyyMMdd", "yyyy-MM-dd", "dd/MM/yyyy" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out fecha)))
                {
                    errorProvider1.SetError(txtFecha, "Formato de fecha inválido. Use YYYYMMDD");
                    if (esValido) txtFecha.Focus();
                    esValido = false;
                }
                if (fecha > DateTime.Today)
                {
                    errorProvider1.SetError(txtFecha, "La fecha no puede ser futura");
                    if (esValido) txtFecha.Focus();
                    esValido = false;
                }
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                errorProvider1.SetError(txtDireccion, "La dirección es requerida");
                if (esValido) txtDireccion.Focus();
                esValido = false;
            }

            if (comboBoxGenero.SelectedIndex == -1)
            {
                errorProvider1.SetError(comboBoxGenero, "Seleccione un género");
                if (esValido) comboBoxGenero.Focus();
                esValido = false;
            }

            if (comboBoxEstCivil.SelectedIndex == -1)
            {
                errorProvider1.SetError(comboBoxEstCivil, "El Estado civil es requerido");
                if (esValido) comboBoxEstCivil.Focus();
                esValido = false;
            }

            if (!long.TryParse(txtMovil.Text, out long movil) || movil < 1000000000 || movil > 9999999999999)
            {
                errorProvider1.SetError(txtMovil, "Ingrese un móvil válido (9-13 dígitos)");
                if (esValido) txtMovil.Focus();
                esValido = false;
            }

            if (!long.TryParse(txtTelefono.Text, out long telefono) || telefono < 1000000000 || telefono > 9999999999999)
            {
                errorProvider1.SetError(txtTelefono, "Ingrese un teléfono válido (9-13 dígitos)");
                if (esValido) txtTelefono.Focus();
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !txtCorreo.Text.Contains("@"))
            {
                errorProvider1.SetError(txtCorreo, "Ingrese un correo válido");
                if (esValido) txtCorreo.Focus();
                esValido = false;
            }

            return esValido;
        }

        private void GuardarRegistro(bool esNuevo)
        {
            Cursor cursorAnterior = Cursor.Current;
            try
            {
                //Cursor.Current = Cursors.WaitCursor;

                if (!ValidarDatos())
                {
                    Cursor.Current = cursorAnterior;
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                string Apellido = txtApellido.Text.Trim();

                DateTime FechaNacimiento = DateTime.ParseExact(txtFecha.Text.Trim(),
                new[] { "yyyyMMdd", "yyyy-MM-dd", "dd/MM/yyyy" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None);

                string Direccion = txtDireccion.Text.Trim();
                string Genero = comboBoxGenero.SelectedItem.ToString();
                string EstadoCivil = comboBoxEstCivil.SelectedItem.ToString();
                long Movil = long.Parse(txtMovil.Text);
                long Telefono = long.Parse(txtTelefono.Text);
                string CorreoElectronico = txtCorreo.Text.Trim();

                Registro registro = new Registro
                {
                    Nombre = nombre,
                    Apellido = Apellido,
                    FechaNacimiento = FechaNacimiento,
                    Direccion = Direccion,
                    Genero = Genero,
                    EstadoCivil = EstadoCivil,
                    Movil = Movil, 
                    Telefono = Telefono,
                    CorreoElectronico = CorreoElectronico,
                };

                if (!esNuevo)
                {
                    if (dataGridView1.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Seleccione un registro para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    registro.ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    gestor.EditarRegistro(registro);
                    MessageBox.Show("Estudiante editado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    gestor.AgregarRegistro(registro);
                    MessageBox.Show("Registro agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCampos();
                MostrarRegistro();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = cursorAnterior;
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtFecha.Clear();
            txtDireccion.Clear();
            comboBoxGenero.SelectedIndex = 0;
            comboBoxEstCivil.SelectedIndex = 0;
            txtMovil.Clear();
            txtTelefono.Clear();
            txtCorreo.Text = "@gmail.com";

            errorProvider1.Clear();
        }

        private async void MostrarRegistro()
        {
            /*using (new CursorManager(this))
            {*/
                try
                {
                    List<Registro> registros = await gestor.ObtenerRegistroAsync();
                    dataGridView1.Rows.Clear();

                    foreach (var registro in registros)
                    {
                        dataGridView1.Rows.Add(
                            registro.ID,
                            registro.Nombre,
                            registro.Apellido,
                            registro.FechaNacimiento.ToString("yyyyMMdd"),
                            registro.Direccion,
                            registro.Genero,
                            registro.EstadoCivil,
                            registro.Movil,
                            registro.Telefono,
                            registro.CorreoElectronico
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar registro: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            //} 
        }

        private void ConfigurarDataGridView()
        {
            dataGridView1.ColumnCount = 10;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Nombre";
            dataGridView1.Columns[2].Name = "Apellido";
            dataGridView1.Columns[3].Name = "FchNacimiento";
            dataGridView1.Columns[4].Name = "Direccion";
            dataGridView1.Columns[5].Name = "Genero";
            dataGridView1.Columns[6].Name = "Estado";
            dataGridView1.Columns[7].Name = "Movil";
            dataGridView1.Columns[8].Name = "Telefono";
            dataGridView1.Columns[9].Name = "Correo";
        }
    }
}