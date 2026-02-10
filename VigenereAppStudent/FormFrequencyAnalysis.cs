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
    public partial class FormFrequencyAnalysis : Form
    {
        private String _cipher;
        private String _helpText = "Sie sollten nun die Länge des Schlüsselwortes ermittelt haben. Geben Sie diese in der entsprechenden Box an.\r\n\r\n" +
            "Wenn Sie nun den Knopf \"Analysieren\" betätigen, wird das Chiffrat in entsprechend viele Teilchiffrate zerlegt, für die dann jeweils eine Häufigkeitsanalyse durchgeführt wird.\r\n\r\n" +
            "Die Gruppen sind farblich markiert, um Ihnen eine bessere Übersicht zu bieten.\r\n\r\n" +
            "Versuchen Sie anschließend, die einzelnen Schlüsselbuchstaben zuzuordnen.\r\n\r\n" +
            "Hinweis: Der häufigste Buchstabe in deutschen und englischen Texten ist das E. Die Differenz zwischen dem E und dem häufigsten Buchstaben im Teilchiffrat ist also mit hoher Wahrscheinlichkeit die Differenz zwischen dem A und dem Schlüsselbuchstaben.\r\n" +
            "In seltenen Fällen ist das E, insbesondere bei englischen Texten, auch nur der zweit- oder dritthäufigste Buchstabe.";
        private Color[] colors = { Color.Black, Color.Red, Color.Green, Color.Blue, Color.YellowGreen, Color.Violet, Color.Brown, Color.Silver, Color.Gold, Color.Lime};
        public FormFrequencyAnalysis(String cipher, bool isKappaTest)
        {
            InitializeComponent();
            _cipher = cipher;
        }

        private void buttonAnalyse_Click(object sender, EventArgs e)
        {
            //Sanitize
            _cipher = Vigenere.SanitizeInput(_cipher);
            String filteredText = "";
            foreach (char c in _cipher)
            {
                if (Char.IsLetter(c)) filteredText += Char.ToUpper(c);
            }

            //Seperate Text into k Blocks
            int k = (int)numericUpDownKeylength.Value;
            String[] textBlocks = new String[k];
            for (int i = 0; i < k; i++)
            {
                for (int j = i; j < filteredText.Length; j += k)
                {
                    textBlocks[i] += filteredText[j];
                }
            }

            //Calculate frequencies for all blocks
            int[][] frequencies = new int[k][];
            for (int i = 0; i < k; i++)
            {
                frequencies[i] = Vigenere.GetFrequencyOfCharacters(textBlocks[i]);
            }

            //Calculate I_c for each group
            double[] i_cValues = new double[k];
            for(int i = 0; i < k; i++)
            {
                i_cValues[i] = Vigenere.AverageICForKeyLength(filteredText, i + 1);
            }

            //Populate Charts
            for (int i = 0; i < k; i++)
            {
                Chart chart = flowLayoutPanel1.Controls.OfType<Chart>().ElementAt(i);
                int n = 0;
                for (int j = 0; j < frequencies[i].Length; j++)
                {
                    String xLabel = ((char)(j + 'A')).ToString();
                    chart.Series[0].Points.AddXY(j, frequencies[i][j]);
                    chart.Series[0].Points[j].AxisLabel = xLabel;
                }

                // Ensure all Columns are displayed
                chart.ChartAreas[0].AxisX.Interval = 1;
                chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            }

            //Update Textbox to Display correct colors
            textBoxCipher.Clear();
            //Iterate over every textblock position, textBlocks[0] is always the largest
            for(int i = 0; i < textBlocks[0].Length; i++)
            {
                //Iterate over every Textblock
                for(int j = 0; j < textBlocks.Length; j++)
                {
                    textBoxCipher.SelectionColor = colors[j % colors.Length];
                    if (textBlocks[j].Length > i)
                    {
                        textBoxCipher.AppendText(textBlocks[j][i].ToString());
                    }
                }
            }
        }

        private void numericUpDownKeylength_ValueChanged(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            int numberOfCharts = (int)numericUpDownKeylength.Value;
            for (int i = 0; i < numberOfCharts; i++)
            {
                AddChart($"Häufigkeitsanalyse {i + 1}", colors[i % colors.Length]);
            }
        }
        private void AddChart(String title, Color color)
        {
            //Chart
            Chart chart = new Chart();
            chart.Width = 800;
            chart.Height = flowLayoutPanel1.Height - 40;

            ChartArea chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);

            Series series = new Series
            {
                Name = "Häufigkeiten",
                Color = color,
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Int32,
                IsValueShownAsLabel = true,
            };

            Title _title = new Title(title);
            _title.ForeColor = color;
            _title.Font = new Font("Arial", 14, FontStyle.Bold);

            chart.Series.Add(series);
            chart.Titles.Add(_title);

            flowLayoutPanel1.Controls.Add(chart);
        }
        private void FormFrequencyAnalysis_SizeChanged(object sender, EventArgs e)
        {
            foreach (Chart chart in flowLayoutPanel1.Controls.OfType<Chart>())
            {
                chart.Height = flowLayoutPanel1.Height - 40;
            }
        }

        private void FormFrequencyAnalysis_Load(object sender, EventArgs e)
        {
            textBoxCipher.Text = _cipher;
            AddChart("Häufigkeitsanalyse 1", Color.Black);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp(_helpText);
            formHelp.ShowDialog();
        }
    }
}
