using System;
using System.Globalization;
using System.Windows.Forms;

namespace Boletín_de_Calificaciones
{
    public partial class Form1 : Form
    {
        // Constantes obligatorias para evitar valores fijos repetidos
        private const double NOTA_APROBADA = 70.0;
        private const double NOTA_RECUPERACION = 60.0;
        private const int CANTIDAD_PERIODOS = 4;

        // Variables a nivel de formulario para acumular promedios y contar asignaturas
        private double sumaPromedios = 0.0;
        private int totalAsignaturas = 0;
        private int aprobadas = 0;
        private int enRecuperacion = 0;
        private int reprobadas = 0;

        public Form1()
        {
            InitializeComponent();
            CargarAsignaturas();
            ReiniciarControlesYEstado();
        }

        // Carga las asignaturas en el ComboBox
        private void CargarAsignaturas()
        {
            cmbAsignatura.Items.Clear();
            cmbAsignatura.Items.AddRange(new object[]
            {
                "Matemática",
                "Lengua Española",
                "Ciencias Naturales",
                "Inglés",
                "Informática"
            });
        }

        // Evento Click de btnRegistrar: valida entradas, calcula promedio y agrega al boletín
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar que el nombre del estudiante no esté vacío
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del estudiante.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            // Validar que haya una tanda seleccionada
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar una tanda (Matutina o Vespertina).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que haya una asignatura seleccionada
            if (cmbAsignatura.SelectedIndex < 0 || cmbAsignatura.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar una asignatura.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            // Validar que las 4 calificaciones sean numéricas y estén entre 0 y 100
            TextBox[] cajasNotas = { txtP1, txtP2, txtP3, txtP4 };
            double[] notas = new double[CANTIDAD_PERIODOS];

            for (int i = 0; i < CANTIDAD_PERIODOS; i++)
            {
                string textoNota = cajasNotas[i].Text.Trim().Replace(',', '.');
                if (!double.TryParse(textoNota, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor)
                    || valor < 0 || valor > 100)
                {
                    MessageBox.Show($"La calificación P{i + 1} debe ser un número entre 0 y 100.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cajasNotas[i].Focus();
                    return;
                }
                notas[i] = valor;
            }

            // Calcular promedio de los 4 períodos y determinar estado de la asignatura
            double promedio = (notas[0] + notas[1] + notas[2] + notas[3]) / CANTIDAD_PERIODOS;

            string estadoAsignatura;
            if (!chkAsistencia.Checked)
            {
                estadoAsignatura = "Reprobada por asistencia";
                reprobadas++;
            }
            else if (promedio >= NOTA_APROBADA)
            {
                estadoAsignatura = "Aprobada";
                aprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                estadoAsignatura = "En recuperación";
                enRecuperacion++;
            }
            else
            {
                estadoAsignatura = "Reprobada";
                reprobadas++;
            }

            // Actualizar acumuladores y mostrar la línea en el ListBox
            sumaPromedios += promedio;
            totalAsignaturas++;

            string asignaturaNombre = cmbAsignatura.SelectedItem.ToString();
            lstBoletin.Items.Add($"{asignaturaNombre} · {promedio:0.00} · {estadoAsignatura}");

            LimpiarCamposAsignatura();
        }

        // Evento Click de btnResumen: calcula promedio general y muestra conteos y situación general
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (totalAsignaturas == 0)
            {
                MessageBox.Show("No hay asignaturas registradas para mostrar el resumen.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double promedioGeneral = sumaPromedios / totalAsignaturas;

            string situacionGeneral;
            if (reprobadas > 0)
            {
                situacionGeneral = "Tiene asignaturas reprobadas";
            }
            else if (enRecuperacion > 0)
            {
                situacionGeneral = "Tiene asignaturas en recuperación";
            }
            else
            {
                situacionGeneral = "Aprobó todas las asignaturas";
            }

            lblPromedioGeneral.Text = promedioGeneral.ToString("0.00");
            lblAprobadas.Text = aprobadas.ToString();
            lblRecuperacion.Text = enRecuperacion.ToString();
            lblReprobadas.Text = reprobadas.ToString();
            lblSituacion.Text = situacionGeneral;
        }

        // Evento Click de btnLimpiar: restablece el formulario como al iniciar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarControlesYEstado();
        }

        // Evento Click de btnSalir: cierra la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Eventos asociados desde el diseñador para mantener la compatibilidad
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {
        }

        private void lblRecuperacion_Click(object sender, EventArgs e)
        {
        }

        // Limpia solo los controles del registro de asignatura
        private void LimpiarCamposAsignatura()
        {
            cmbAsignatura.SelectedIndex = -1;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = false;
            cmbAsignatura.Focus();
        }

        // Restablece todos los controles y variables a su estado inicial
        private void ReiniciarControlesYEstado()
        {
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            LimpiarCamposAsignatura();

            lstBoletin.Items.Clear();

            sumaPromedios = 0.0;
            totalAsignaturas = 0;
            aprobadas = 0;
            enRecuperacion = 0;
            reprobadas = 0;

            lblPromedioGeneral.Text = "";
            lblAprobadas.Text = "";
            lblRecuperacion.Text = "";
            lblReprobadas.Text = "";
            lblSituacion.Text = "";

            txtEstudiante.Focus();
        }
    }
}