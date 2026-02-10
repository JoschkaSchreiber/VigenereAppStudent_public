namespace VigenereAppStudent
{
    partial class FormKeylengthFriedmann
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonAnalyse = new Button();
            textBoxCipher = new TextBox();
            buttonHelp = new Button();
            chartFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)chartFrequency).BeginInit();
            SuspendLayout();
            // 
            // buttonAnalyse
            // 
            buttonAnalyse.Location = new Point(12, 12);
            buttonAnalyse.Name = "buttonAnalyse";
            buttonAnalyse.Size = new Size(94, 29);
            buttonAnalyse.TabIndex = 1;
            buttonAnalyse.Text = "Analysieren";
            buttonAnalyse.UseVisualStyleBackColor = true;
            buttonAnalyse.Click += buttonAnalyse_Click;
            // 
            // textBoxCipher
            // 
            textBoxCipher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxCipher.Location = new Point(12, 73);
            textBoxCipher.Multiline = true;
            textBoxCipher.Name = "textBoxCipher";
            textBoxCipher.ReadOnly = true;
            textBoxCipher.ScrollBars = ScrollBars.Vertical;
            textBoxCipher.Size = new Size(298, 583);
            textBoxCipher.TabIndex = 2;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(1049, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(40, 40);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // chartFrequency
            // 
            chartFrequency.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.BorderWidth = 0;
            chartArea1.Name = "ChartArea1";
            chartFrequency.ChartAreas.Add(chartArea1);
            legend1.Name = "Legende";
            chartFrequency.Legends.Add(legend1);
            chartFrequency.Location = new Point(316, 73);
            chartFrequency.Name = "chartFrequency";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legende";
            series1.Name = "Häufigkeiten";
            chartFrequency.Series.Add(series1);
            chartFrequency.Size = new Size(773, 583);
            chartFrequency.TabIndex = 4;
            // 
            // FormKeylength
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1101, 668);
            Controls.Add(chartFrequency);
            Controls.Add(buttonHelp);
            Controls.Add(textBoxCipher);
            Controls.Add(buttonAnalyse);
            Name = "FormKeylength";
            Text = "Schlüssellänge bestimmen";
            Load += FormKeylength_Load;
            ((System.ComponentModel.ISupportInitialize)chartFrequency).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonAnalyse;
        private TextBox textBoxCipher;
        private Button buttonHelp;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFrequency;
    }
}