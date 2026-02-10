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
    public partial class FormKappaTest : Form
    {
        private String _helpText = "Der Kappa-Test muss für jede plausible Schlüssellänge durchgeführt werden\r\n\r\n" +
            "Hierbei wird für jede Schlüssellänge k das Chiffrat in k Textblöcke aufgeteilt. Da dann (bei richtiger Schlüssellänge) alle Zeichen innerhalb einer Gruppe mit dem gleichen Schlüsselzeichen verschlüsselt wurden, wird der Koinzidenzindex (in etwa) dem der natürlichen Sprache entsprechen.\r\n\r\n" +
            "Prüfen Sie also, für welche Anzahl an Textblöcken der Koinzidenzindex am plausibelsten erscheint. Die Anzahl der Textblöcke entspricht dann wahrscheinlich der Schlüssellänge.\r\n\r\n" +
            "Hinweis: Koinzidenzindex für...\r\ndeutsche Texte: 0.076, englische Texte: 0.065, gleichverteilte Texte: 0.0385\r\n";
        private String _cipher;
        public FormKappaTest(String cipher)
        {
            InitializeComponent();
            _cipher = cipher;
            textBoxCipher.Text = _cipher;
        }

        private void buttonAnalyze_Click(object sender, EventArgs e)
        {
            //Sanitize
            _cipher = Vigenere.SanitizeInput(_cipher);
            String filteredText = "";
            foreach (char c in _cipher)
            {
                if (Char.IsLetter(c)) filteredText += Char.ToUpper(c);
            }

            //Clear table
            dataGridViewICValues.Rows.Clear();

            //Calculate IC for multiple keylengths
            int maxKeyLength = (int)numericUpDownMaxKeyLength.Value;
            double[] ICValues = new double[maxKeyLength];
            for (int i = 0; i < maxKeyLength; i++)
            {
                ICValues[i] = Vigenere.AverageICForKeyLength(filteredText, i + 1);
            }

            //Add Data
            dataGridViewICValues.ColumnCount = 2;
            dataGridViewICValues.Columns[0].Name = "Schlüssellänge";
            dataGridViewICValues.Columns[1].Name = "Koinzidenzindex";
            for (int i = 0; i < maxKeyLength; i++)
            {
                dataGridViewICValues.Rows.Add(i + 1, ICValues[i]);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp(_helpText);
            formHelp.ShowDialog();
        }

        private void numericUpDownMaxKeyLength_ValueChanged(object sender, EventArgs e)
        {
            
        }
        
    }
}
