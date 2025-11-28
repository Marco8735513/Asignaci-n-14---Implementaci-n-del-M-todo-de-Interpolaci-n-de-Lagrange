using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace asignacion14_00000253313
{
    public partial class Form1: Form
    {
        private LagrangeService service;
        private Random rnd;

        public Form1()
        {
            InitializeComponent();
            service = new LagrangeService();
            rnd = new Random();


            rbLineal.Parent = panel3;
            rbCuadratica.Parent = panel3;
            rbCubica.Parent = panel3;

            dgvTablaPuntos.ColumnCount = 2;
            dgvTablaPuntos.Columns[0].Name = "X";
            dgvTablaPuntos.Columns[1].Name = "F(X)";
            dgvTablaPuntos.AllowUserToAddRows = false;

            // Selección por defecto
            rbLineal.Checked = true;

            // Asociar eventos CheckedChanged
            rbLineal.CheckedChanged += RadioButton_CheckedChanged;
            rbCuadratica.CheckedChanged += RadioButton_CheckedChanged;
            rbCubica.CheckedChanged += RadioButton_CheckedChanged;

            // Llenar tabla inicial
            ActualizarTabla();
        }

        /// <summary>
        /// Evento que se llama cuando cambia la selección de interpolación
        /// </summary>
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked) 
                ActualizarTabla();
        }

        /// <summary>
        /// Actualiza la tabla de puntos según el RadioButton seleccionado
        /// </summary>
        private void ActualizarTabla()
        {
            int numPuntos = rbLineal.Checked ? 2 : rbCuadratica.Checked ? 3 : 4;

            dgvTablaPuntos.Rows.Clear();

            double[] xValues = new double[numPuntos];

            for (int i = 0; i < numPuntos; i++)
            {
                double x = Math.Round(rnd.NextDouble() * 10, 2); // x aleatorio
                double y = Math.Round(rnd.NextDouble() * 50, 2); // f(x) aleatorio
                dgvTablaPuntos.Rows.Add(x.ToString("F2"), y.ToString("F2"));
                xValues[i] = x;
            }

            // Asignar valor predeterminado en medio de los X generados
            double minX = xValues.Min();
            double maxX = xValues.Max();
            double midX = Math.Round((minX + maxX) / 2, 2);

            txtPuntoInterpolar.Text = midX.ToString("F2", CultureInfo.InvariantCulture);
        }

        private void rbLineal_CheckedChanged(object sender, EventArgs e) => ActualizarTabla();
        private void rbCuadratica_CheckedChanged(object sender, EventArgs e) => ActualizarTabla();
        private void rbCubica_CheckedChanged(object sender, EventArgs e) => ActualizarTabla();



        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Botón Calcular
        /// </summary>

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                int n = dgvTablaPuntos.Rows.Count;
                double[,] puntos = new double[n, 2];
                double minX = double.MaxValue;
                double maxX = double.MinValue;

                // Leer valores de la tabla con validación
                for (int i = 0; i < n; i++)
                {
                    string xStr = dgvTablaPuntos.Rows[i].Cells[0].Value?.ToString().Trim();
                    xStr = xStr.Replace(',', '.');
                    if (!double.TryParse(xStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double xVal))
                    {
                        MessageBox.Show($"La celda X en la fila {i + 1} no es un número válido.");
                        return;
                    }

                    string yStr = dgvTablaPuntos.Rows[i].Cells[1].Value?.ToString().Trim();
                    yStr = yStr.Replace(',', '.');
                    if (!double.TryParse(yStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double yVal))
                    {
                        MessageBox.Show($"La celda F(X) en la fila {i + 1} no es un número válido.");
                        return;
                    }

                    puntos[i, 0] = xVal;
                    puntos[i, 1] = yVal;

                    if (xVal < minX) minX = xVal;
                    if (xVal > maxX) maxX = xVal;
                }

                // Leer el punto a interpolar
                string txtValor = txtPuntoInterpolar.Text.Trim();
                txtValor = txtValor.Replace(',', '.');
                if (!double.TryParse(txtValor, NumberStyles.Float, CultureInfo.InvariantCulture, out double xInterpolar))
                {
                    MessageBox.Show("El valor a interpolar no es un número válido.");
                    return;
                }

                // Validar que esté dentro del rango de la tabla
                if (xInterpolar < minX || xInterpolar > maxX)
                {
                    MessageBox.Show("El valor a interpolar excede los límites de los datos de la tabla.");
                    return;
                }

                // Calcular interpolación
                double resultado = service.Interpolacion(puntos, n - 1, xInterpolar);

                lblResultado.Text = $"f({xInterpolar:F2}) = {resultado:F6}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            ActualizarTabla();
        }
        
    }
}
