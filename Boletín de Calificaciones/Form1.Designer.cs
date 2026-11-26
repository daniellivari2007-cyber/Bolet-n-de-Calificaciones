namespace Boletín_de_Calificaciones
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtEstudiante = new TextBox();
            label1 = new Label();
            label2 = new Label();
            rdbMatutina = new RadioButton();
            rdbVespertina = new RadioButton();
            cmbAsignatura = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtP1 = new TextBox();
            txtP2 = new TextBox();
            txtP3 = new TextBox();
            txtP4 = new TextBox();
            chkAsistencia = new CheckBox();
            lstBoletin = new ListBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnRegistrar = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label5 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            lblSituacion = new Label();
            lblReprobadas = new Label();
            label20 = new Label();
            lblRecuperacion = new Label();
            label19 = new Label();
            lblAprobadas = new Label();
            label18 = new Label();
            lblPromedioGeneral = new Label();
            label17 = new Label();
            label10 = new Label();
            label16 = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(66, 25);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(100, 23);
            txtEstudiante.TabIndex = 0;
            txtEstudiante.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 28);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 74);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 2;
            label2.Text = "Tanda:";
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Location = new Point(66, 74);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(73, 19);
            rdbMatutina.TabIndex = 4;
            rdbMatutina.TabStop = true;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Location = new Point(145, 74);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(79, 19);
            rdbVespertina.TabIndex = 5;
            rdbVespertina.TabStop = true;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Location = new Point(79, 29);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(121, 23);
            cmbAsignatura.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 29);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 7;
            label3.Text = "Asignatura:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 66);
            label4.Name = "label4";
            label4.Size = new Size(195, 15);
            label4.TabIndex = 8;
            label4.Text = "Calificaciones por periodo (0 a 100):";
            // 
            // txtP1
            // 
            txtP1.Location = new Point(0, 105);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(60, 23);
            txtP1.TabIndex = 9;
            // 
            // txtP2
            // 
            txtP2.Location = new Point(66, 105);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(60, 23);
            txtP2.TabIndex = 10;
            // 
            // txtP3
            // 
            txtP3.Location = new Point(132, 105);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(56, 23);
            txtP3.TabIndex = 11;
            // 
            // txtP4
            // 
            txtP4.Location = new Point(194, 105);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(70, 23);
            txtP4.TabIndex = 12;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Location = new Point(0, 144);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(214, 19);
            chkAsistencia.TabIndex = 13;
            chkAsistencia.Text = "Cumple la asistencia minima (80 %)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // lstBoletin
            // 
            lstBoletin.FormattingEnabled = true;
            lstBoletin.Location = new Point(6, 20);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(277, 109);
            lstBoletin.TabIndex = 14;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtEstudiante);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(rdbMatutina);
            groupBox1.Controls.Add(rdbVespertina);
            groupBox1.Location = new Point(10, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 113);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del estudiante ";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cmbAsignatura);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(chkAsistencia);
            groupBox2.Controls.Add(txtP1);
            groupBox2.Controls.Add(txtP4);
            groupBox2.Controls.Add(txtP2);
            groupBox2.Controls.Add(txtP3);
            groupBox2.Location = new Point(10, 165);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(270, 218);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registro de asignatura";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(32, 179);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(182, 33);
            btnRegistrar.TabIndex = 19;
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(79, 87);
            label6.Name = "label6";
            label6.Size = new Size(20, 15);
            label6.TabIndex = 20;
            label6.Text = "P2";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(145, 87);
            label7.Name = "label7";
            label7.Size = new Size(20, 15);
            label7.TabIndex = 21;
            label7.Text = "P3";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(203, 87);
            label8.Name = "label8";
            label8.Size = new Size(20, 15);
            label8.TabIndex = 22;
            label8.Text = "P4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 87);
            label5.Name = "label5";
            label5.Size = new Size(20, 15);
            label5.TabIndex = 19;
            label5.Text = "P1";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstBoletin);
            groupBox3.Location = new Point(499, 22);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(289, 161);
            groupBox3.TabIndex = 17;
            groupBox3.TabStop = false;
            groupBox3.Text = "Boletin del estudiante";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblSituacion);
            groupBox4.Controls.Add(lblReprobadas);
            groupBox4.Controls.Add(label20);
            groupBox4.Controls.Add(lblRecuperacion);
            groupBox4.Controls.Add(label19);
            groupBox4.Controls.Add(lblAprobadas);
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(lblPromedioGeneral);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label16);
            groupBox4.Location = new Point(499, 210);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(283, 167);
            groupBox4.TabIndex = 18;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumen ";
            groupBox4.Enter += groupBox4_Enter;
            // 
            // lblSituacion
            // 
            lblSituacion.AutoSize = true;
            lblSituacion.Location = new Point(111, 143);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(44, 15);
            lblSituacion.TabIndex = 27;
            lblSituacion.Text = "label15";
            // 
            // lblReprobadas
            // 
            lblReprobadas.AutoSize = true;
            lblReprobadas.Location = new Point(176, 118);
            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Size = new Size(44, 15);
            lblReprobadas.TabIndex = 26;
            lblReprobadas.Text = "label14";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(13, 143);
            label20.Name = "label20";
            label20.Size = new Size(59, 15);
            label20.TabIndex = 20;
            label20.Text = "Situación:";
            // 
            // lblRecuperacion
            // 
            lblRecuperacion.AutoSize = true;
            lblRecuperacion.Location = new Point(176, 88);
            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Size = new Size(44, 15);
            lblRecuperacion.TabIndex = 25;
            lblRecuperacion.Text = "label13";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(13, 118);
            label19.Name = "label19";
            label19.Size = new Size(72, 15);
            label19.TabIndex = 19;
            label19.Text = "Reprobadas:";
            // 
            // lblAprobadas
            // 
            lblAprobadas.AutoSize = true;
            lblAprobadas.Location = new Point(176, 63);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(44, 15);
            lblAprobadas.TabIndex = 24;
            lblAprobadas.Text = "label12";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(13, 88);
            label18.Name = "label18";
            label18.Size = new Size(95, 15);
            label18.TabIndex = 19;
            label18.Text = "En recuperación:";
            label18.Click += lblRecuperacion_Click;
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Location = new Point(176, 35);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(44, 15);
            lblPromedioGeneral.TabIndex = 23;
            lblPromedioGeneral.Text = "label11";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(13, 61);
            label17.Name = "label17";
            label17.Size = new Size(67, 15);
            label17.TabIndex = 19;
            label17.Text = "Aprobadas:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(13, 61);
            label10.Name = "label10";
            label10.Size = new Size(0, 15);
            label10.TabIndex = 19;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(13, 35);
            label16.Name = "label16";
            label16.Size = new Size(104, 15);
            label16.TabIndex = 0;
            label16.Text = "Promedio general:";
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(16, 389);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(182, 49);
            btnResumen.TabIndex = 19;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(293, 389);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(202, 49);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(568, 389);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(214, 49);
            btnSalir.TabIndex = 21;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Boletin de calificaciones";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtEstudiante;
        private Label label1;
        private Label label2;
        private RadioButton rdbMatutina;
        private RadioButton rdbVespertina;
        private ComboBox cmbAsignatura;
        private Label label3;
        private Label label4;
        private TextBox txtP1;
        private TextBox txtP2;
        private TextBox txtP3;
        private TextBox txtP4;
        private CheckBox chkAsistencia;
        private ListBox lstBoletin;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label5;
        private Button btnRegistrar;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label10;
        private Label label16;
        private Label label20;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label lblRecuperacion;
        private Label lblAprobadas;
        private Label lblPromedioGeneral;
        private Label lblReprobadas;
        private Label lblSituacion;
    }
}
