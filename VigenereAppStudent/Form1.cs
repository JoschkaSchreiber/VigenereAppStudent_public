namespace VigenereAppStudent
{
    public partial class FormStartup : Form
    {
        private String _helpText = "Das Dechiffrieren von Vigenere-chiffrierten Texten erfolgt immer nach dem gleichen Schema:\r\n\r\n" +
            "1: Kopieren Sie das Chiffrat in die Textbox.\r\n\r\n" +
            "2: Bestimmen Sie die Schlüssellänge über den Friedmann- oder Kappatest\r\n\r\n" +
            "3: Führen Sie der von Ihnen ermittelten Schlüssellänge entsprechend viele Häufigkeitsanalysen durch, und ermitteln Sie das Schlüsselwort.\r\n\r\n" +
            "4: Dechiffrieren Sie das Chiffrat mit dem von Ihnen ermittelten Schlüssel.";
        public FormStartup()
        {
            InitializeComponent();
        }

        private void buttonOpenNewForm_Click(object sender, EventArgs e)
        {
            FormKeylengthFriedmann formKeylengthFriedmann = new FormKeylengthFriedmann(textBoxInput.Text);
            formKeylengthFriedmann.Show();
        }

        private void buttonOpenDecipherForm_Click(object sender, EventArgs e)
        {
            FormDecipher formDecipher = new FormDecipher(textBoxInput.Text);
            formDecipher.Show();
        }

        private void buttonOpenFrequencyAnalysisForm_Click(object sender, EventArgs e)
        {
            FormFrequencyAnalysis formFrequencyAnalysis = new FormFrequencyAnalysis(textBoxInput.Text, false);
            formFrequencyAnalysis.Show();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            FormHelp formHelp = new FormHelp(_helpText);
            formHelp.Show();
        }

        private void buttonKappaTest_Click(object sender, EventArgs e)
        {
            FormKappaTest formKappaTest = new FormKappaTest(textBoxInput.Text);
            formKappaTest.ShowDialog();
        }
    }
}
