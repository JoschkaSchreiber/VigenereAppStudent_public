namespace VigenereAppStudent
{
    partial class FormKappaTest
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
            buttonHelp = new Button();
            textBoxCipher = new TextBox();
            numericUpDownMaxKeyLength = new NumericUpDown();
            label1 = new Label();
            buttonAnalyze = new Button();
            dataGridViewICValues = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaxKeyLength).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewICValues).BeginInit();
            SuspendLayout();
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(861, 9);
            buttonHelp.Margin = new Padding(3, 2, 3, 2);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(35, 30);
            buttonHelp.TabIndex = 6;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // textBoxCipher
            // 
            textBoxCipher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxCipher.Location = new Point(10, 44);
            textBoxCipher.Margin = new Padding(3, 2, 3, 2);
            textBoxCipher.Multiline = true;
            textBoxCipher.Name = "textBoxCipher";
            textBoxCipher.ReadOnly = true;
            textBoxCipher.Size = new Size(315, 429);
            textBoxCipher.TabIndex = 8;
            // 
            // numericUpDownMaxKeyLength
            // 
            numericUpDownMaxKeyLength.Location = new Point(171, 14);
            numericUpDownMaxKeyLength.Margin = new Padding(3, 2, 3, 2);
            numericUpDownMaxKeyLength.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numericUpDownMaxKeyLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMaxKeyLength.Name = "numericUpDownMaxKeyLength";
            numericUpDownMaxKeyLength.Size = new Size(56, 23);
            numericUpDownMaxKeyLength.TabIndex = 9;
            numericUpDownMaxKeyLength.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMaxKeyLength.ValueChanged += numericUpDownMaxKeyLength_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 15);
            label1.Name = "label1";
            label1.Size = new Size(142, 15);
            label1.TabIndex = 10;
            label1.Text = "Maximale Schlüssellänge:";
            // 
            // buttonAnalyze
            // 
            buttonAnalyze.Location = new Point(232, 12);
            buttonAnalyze.Margin = new Padding(3, 2, 3, 2);
            buttonAnalyze.Name = "buttonAnalyze";
            buttonAnalyze.Size = new Size(82, 22);
            buttonAnalyze.TabIndex = 11;
            buttonAnalyze.Text = "Analysieren";
            buttonAnalyze.UseVisualStyleBackColor = true;
            buttonAnalyze.Click += buttonAnalyze_Click;
            // 
            // dataGridViewICValues
            // 
            dataGridViewICValues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewICValues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewICValues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewICValues.Location = new Point(331, 44);
            dataGridViewICValues.Name = "dataGridViewICValues";
            dataGridViewICValues.Size = new Size(565, 429);
            dataGridViewICValues.TabIndex = 12;
            // 
            // FormKappaTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(906, 484);
            Controls.Add(dataGridViewICValues);
            Controls.Add(buttonAnalyze);
            Controls.Add(label1);
            Controls.Add(numericUpDownMaxKeyLength);
            Controls.Add(textBoxCipher);
            Controls.Add(buttonHelp);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormKappaTest";
            Text = "FormKappaTest";
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaxKeyLength).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewICValues).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHelp;
        private TextBox textBoxCipher;
        private NumericUpDown numericUpDownMaxKeyLength;
        private Label label1;
        private Button buttonAnalyze;
        private DataGridView dataGridViewICValues;
    }
}