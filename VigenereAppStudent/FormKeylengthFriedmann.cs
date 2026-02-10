using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VigenereAppStudent
{
    public partial class FormKeylengthFriedmann : Form
    {
        private String _cipher;
        private String _helpText = "Zunächst gilt es, die Schlüssellänge zu ermitteln. Die Formel hierfür lautet:\r\n\r\n" +
            "k = (I_n - I_z) * n / (I_c * (n - 1) - I_z * n + I_n,\r\n\r\n" +
            "k: Schlüssellänge\r\n\r\n" +
            "I_n: Koinzidenzindex der natürlichen Sprache (0.076 für deutsch, 0.065 für englisch)\r\n" +
            "I_z: Koinzidenzindex für Gleichverteilung (0.0385)\r\n" +
            "I_c: Koinzidenzindex des Chiffrats (von Ihnen zu berechnen)\r\n" +
            "n: Anzahl an Buchstaben im Chiffrat.\r\n\r\n" +
            "I_c muss über die Ergebnisse der Häufigkeitsanalyse von Ihnen berechnet werden, alle anderen Werte sind bekannt.\r\n\r\n" +
            "Das Ergebnis muss natürlich gerundet werden.";
        public FormKeylengthFriedmann(String cipher)
        {
            InitializeComponent();
            _cipher = cipher;
        }

        private void FormKeylength_Load(object sender, EventArgs e)
        {
            textBoxCipher.Text = _cipher;
        }

        private void buttonAnalyse_Click(object sender, EventArgs e)
        {
            int[] frequencies = Vigenere.GetFrequencyOfCharacters(_cipher);
            UpdateChart(frequencies);
        }
        private void UpdateChart(int[] frequencies)
        {
            //Clear old Data
            chartFrequency.Series.Clear();
            //Populate Chart
            Series series = new Series
            {
                Name = "Häufigkeiten",
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Int32,
                IsValueShownAsLabel = true,

            };
            int n = 0;
            int i;
            for (i = 0; i < frequencies.Length; i++)
            {
                //Add Point
                String xLabel = ((char)(i + 'A')).ToString();
                series.Points.AddXY(i, frequencies[i]);
                series.Points[i].AxisLabel = xLabel;
                //Get total characters
                n += frequencies[i];
            }
            series.Points.AddXY(i, n);
            series.Points[i].AxisLabel = "Gesamt";
            //Add Dataseries
            chartFrequency.Series.Add(series);

            // Ensure all Columns are displayed
            chartFrequency.ChartAreas[0].AxisX.Interval = 1;
            chartFrequency.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp(_helpText);
            formHelp.ShowDialog();
        }
    }
}
