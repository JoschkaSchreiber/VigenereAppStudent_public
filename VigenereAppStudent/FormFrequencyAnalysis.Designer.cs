namespace VigenereAppStudent
{
    partial class FormFrequencyAnalysis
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            buttonAnalyse = new Button();
            numericUpDownKeylength = new NumericUpDown();
            label1 = new Label();
            buttonHelp = new Button();
            textBoxCipher = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKeylength).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(345, 59);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(578, 462);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // buttonAnalyse
            // 
            buttonAnalyse.Location = new Point(169, 4);
            buttonAnalyse.Margin = new Padding(3, 2, 3, 2);
            buttonAnalyse.Name = "buttonAnalyse";
            buttonAnalyse.Size = new Size(82, 22);
            buttonAnalyse.TabIndex = 2;
            buttonAnalyse.Text = "Analysieren";
            buttonAnalyse.UseVisualStyleBackColor = true;
            buttonAnalyse.Click += buttonAnalyse_Click;
            // 
            // numericUpDownKeylength
            // 
            numericUpDownKeylength.Location = new Point(121, 5);
            numericUpDownKeylength.Margin = new Padding(3, 2, 3, 2);
            numericUpDownKeylength.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            numericUpDownKeylength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownKeylength.Name = "numericUpDownKeylength";
            numericUpDownKeylength.Size = new Size(44, 23);
            numericUpDownKeylength.TabIndex = 3;
            numericUpDownKeylength.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownKeylength.ValueChanged += numericUpDownKeylength_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 7);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 4;
            label1.Text = "Anzahl Analysen:";
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(888, 9);
            buttonHelp.Margin = new Padding(3, 2, 3, 2);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(35, 30);
            buttonHelp.TabIndex = 5;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // textBoxCipher
            // 
            textBoxCipher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxCipher.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            textBoxCipher.Location = new Point(10, 59);
            textBoxCipher.Margin = new Padding(3, 2, 3, 2);
            textBoxCipher.Name = "textBoxCipher";
            textBoxCipher.ReadOnly = true;
            textBoxCipher.Size = new Size(330, 463);
            textBoxCipher.TabIndex = 6;
            textBoxCipher.Text = "";
            // 
            // FormFrequencyAnalysis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 531);
            Controls.Add(textBoxCipher);
            Controls.Add(buttonHelp);
            Controls.Add(label1);
            Controls.Add(numericUpDownKeylength);
            Controls.Add(buttonAnalyse);
            Controls.Add(flowLayoutPanel1);
            HelpButton = true;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormFrequencyAnalysis";
            Text = "FormFrequencyAnalysis";
            Load += FormFrequencyAnalysis_Load;
            SizeChanged += FormFrequencyAnalysis_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)numericUpDownKeylength).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Button buttonAnalyse;
        private NumericUpDown numericUpDownKeylength;
        private Label label1;
        private Button buttonHelp;
        private RichTextBox textBoxCipher;
    }
}