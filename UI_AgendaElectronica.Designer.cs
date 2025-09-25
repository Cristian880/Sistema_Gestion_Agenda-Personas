namespace Gestor_Agenda_Electronica
{
    partial class UI_AgendaElectronica
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAgregar = new System.Windows.Forms.Button();
            this.comboBoxEstCivil = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.txtMovil = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtFecha = new System.Windows.Forms.TextBox();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBoxGenero = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.Lime;
            this.btnAgregar.ForeColor = System.Drawing.Color.Black;
            this.btnAgregar.Location = new System.Drawing.Point(123, 270);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(169, 36);
            this.btnAgregar.TabIndex = 0;
            this.btnAgregar.Text = "AGREGAR";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.UseWaitCursor = true;
            // 
            // comboBoxEstCivil
            // 
            this.comboBoxEstCivil.FormattingEnabled = true;
            this.comboBoxEstCivil.Location = new System.Drawing.Point(671, 154);
            this.comboBoxEstCivil.Name = "comboBoxEstCivil";
            this.comboBoxEstCivil.Size = new System.Drawing.Size(169, 24);
            this.comboBoxEstCivil.TabIndex = 1;
            this.comboBoxEstCivil.UseWaitCursor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Cyan;
            this.label1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label1.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label1.Location = new System.Drawing.Point(467, 9);
            this.label1.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label1.MinimumSize = new System.Drawing.Size(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "NUEVO REGISTRO";
            this.label1.UseWaitCursor = true;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(179, 89);
            this.txtNombre.Multiline = true;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(169, 25);
            this.txtNombre.TabIndex = 3;
            this.txtNombre.UseWaitCursor = true;
            this.txtNombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label2.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label2.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label2.Location = new System.Drawing.Point(176, 70);
            this.label2.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label2.MinimumSize = new System.Drawing.Size(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "NOMBRE";
            this.label2.UseWaitCursor = true;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(179, 153);
            this.txtDireccion.Multiline = true;
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(169, 25);
            this.txtDireccion.TabIndex = 9;
            this.txtDireccion.UseWaitCursor = true;
            // 
            // txtMovil
            // 
            this.txtMovil.Location = new System.Drawing.Point(179, 227);
            this.txtMovil.Multiline = true;
            this.txtMovil.Name = "txtMovil";
            this.txtMovil.Size = new System.Drawing.Size(169, 25);
            this.txtMovil.TabIndex = 10;
            this.txtMovil.UseWaitCursor = true;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(426, 227);
            this.txtTelefono.Multiline = true;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(169, 25);
            this.txtTelefono.TabIndex = 16;
            this.txtTelefono.UseWaitCursor = true;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(426, 89);
            this.txtApellido.Multiline = true;
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(169, 25);
            this.txtApellido.TabIndex = 11;
            this.txtApellido.UseWaitCursor = true;
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(671, 227);
            this.txtCorreo.Multiline = true;
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(169, 25);
            this.txtCorreo.TabIndex = 22;
            this.txtCorreo.UseWaitCursor = true;
            // 
            // txtFecha
            // 
            this.txtFecha.Location = new System.Drawing.Point(671, 89);
            this.txtFecha.Multiline = true;
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Size = new System.Drawing.Size(169, 25);
            this.txtFecha.TabIndex = 17;
            this.txtFecha.UseWaitCursor = true;
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.Yellow;
            this.btnEditar.Location = new System.Drawing.Point(314, 270);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(169, 36);
            this.btnEditar.TabIndex = 23;
            this.btnEditar.Text = "EDITAR";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.UseWaitCursor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Blue;
            this.btnBuscar.Location = new System.Drawing.Point(697, 270);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(169, 36);
            this.btnBuscar.TabIndex = 25;
            this.btnBuscar.Text = "BUSCAR REGISTRO";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.UseWaitCursor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Location = new System.Drawing.Point(506, 270);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(169, 36);
            this.btnEliminar.TabIndex = 24;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.UseWaitCursor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label7.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label7.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label7.Location = new System.Drawing.Point(423, 70);
            this.label7.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label7.MinimumSize = new System.Drawing.Size(10, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 16);
            this.label7.TabIndex = 26;
            this.label7.Text = "APELLIDO";
            this.label7.UseWaitCursor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label3.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label3.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label3.Location = new System.Drawing.Point(176, 134);
            this.label3.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label3.MinimumSize = new System.Drawing.Size(10, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 27;
            this.label3.Text = "DIRECCIÓN";
            this.label3.UseWaitCursor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label4.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label4.Location = new System.Drawing.Point(423, 208);
            this.label4.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label4.MinimumSize = new System.Drawing.Size(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 28;
            this.label4.Text = "TELEFONO";
            this.label4.UseWaitCursor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label5.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label5.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label5.Location = new System.Drawing.Point(423, 134);
            this.label5.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label5.MinimumSize = new System.Drawing.Size(10, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 16);
            this.label5.TabIndex = 29;
            this.label5.Text = "GENERO";
            this.label5.UseWaitCursor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label6.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label6.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label6.Location = new System.Drawing.Point(176, 208);
            this.label6.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label6.MinimumSize = new System.Drawing.Size(10, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 16);
            this.label6.TabIndex = 30;
            this.label6.Text = "MOVIL";
            this.label6.UseWaitCursor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label11.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label11.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label11.Location = new System.Drawing.Point(668, 70);
            this.label11.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label11.MinimumSize = new System.Drawing.Size(10, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(160, 16);
            this.label11.TabIndex = 31;
            this.label11.Text = "FECHA DE NACIMIENTO";
            this.label11.UseWaitCursor = true;
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label10.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label10.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label10.Location = new System.Drawing.Point(668, 134);
            this.label10.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label10.MinimumSize = new System.Drawing.Size(10, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 16);
            this.label10.TabIndex = 32;
            this.label10.Text = "ESTADO CIVIL";
            this.label10.UseWaitCursor = true;
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label8.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label8.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.label8.Location = new System.Drawing.Point(668, 208);
            this.label8.MaximumSize = new System.Drawing.Size(1000, 1000);
            this.label8.MinimumSize = new System.Drawing.Size(10, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(163, 16);
            this.label8.TabIndex = 33;
            this.label8.Text = "CORREO ELECTRONICO";
            this.label8.UseWaitCursor = true;
            // 
            // comboBoxGenero
            // 
            this.comboBoxGenero.FormattingEnabled = true;
            this.comboBoxGenero.Location = new System.Drawing.Point(426, 154);
            this.comboBoxGenero.Name = "comboBoxGenero";
            this.comboBoxGenero.Size = new System.Drawing.Size(169, 24);
            this.comboBoxGenero.TabIndex = 34;
            this.comboBoxGenero.UseWaitCursor = true;
            // 
            // UI_AgendaElectronica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 611);
            this.Controls.Add(this.comboBoxGenero);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.txtFecha);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.txtMovil);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxEstCivil);
            this.Controls.Add(this.btnAgregar);
            this.Name = "UI_AgendaElectronica";
            this.Text = "Agenda Electronica ";
            this.UseWaitCursor = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ComboBox comboBoxEstCivil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtMovil;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.TextBox txtFecha;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBoxGenero;
    }
}

