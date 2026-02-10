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
    public partial class FormHelp : Form
    {
        public FormHelp()
        {
            InitializeComponent();
            textBoxHelp.Text = "Zu diesem Fenster ist keine Hilfe vorhanden.";
        }
        public FormHelp(String helpText)
        {
            InitializeComponent();
            textBoxHelp.Text = helpText;
        }
        private void FormHelp_Load(object sender, EventArgs e)
        {

        }
    }
}
