using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VigenereAppStudent
{
    public partial class FormDecipher : Form
    {
        private String _cipher;
        private String _helpText = "Die linke Textbox enthält das Chiffrat.\r\n\r\n" +
            "Geben Sie den vermuteten Schlüssel in das dafür vorgesehene Textfeld ein, und drücken auf \"Dechiffrieren\".\r\n\r\n" +
            "Auf der rechten Seite erscheint nun der dechiffrierte Text.";
        public FormDecipher(String cipher)
        {
            InitializeComponent();
            _cipher = cipher;
        }

        private void buttonDecipher_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = Vigenere.VigenereDecipher(_cipher, textBoxKeyword.Text);
        }

        private void FormDecipher_Load(object sender, EventArgs e)
        {
            textBoxCipher.Text = _cipher;
        }

        private void textBoxKeyword_TextChanged(object sender, EventArgs e)
        {
            textBoxKeyword.Text = Vigenere.SanitizeInput(textBoxKeyword.Text);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp(_helpText);
            formHelp.ShowDialog();
        }
    }
}
