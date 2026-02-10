namespace VigenereAppStudent
{
    partial class FormStartup
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxInput = new TextBox();
            buttonOpenDecipherForm = new Button();
            buttonOpenFrequencyAnalysisForm = new Button();
            buttonOpenKeylengthForm = new Button();
            buttonHelp = new Button();
            buttonKappaTest = new Button();
            SuspendLayout();
            // 
            // textBoxInput
            // 
            textBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxInput.Location = new Point(22, 16);
            textBoxInput.Margin = new Padding(3, 2, 3, 2);
            textBoxInput.Multiline = true;
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(663, 503);
            textBoxInput.TabIndex = 0;
            // 
            // buttonOpenDecipherForm
            // 
            buttonOpenDecipherForm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenDecipherForm.Location = new Point(761, 104);
            buttonOpenDecipherForm.Margin = new Padding(3, 2, 3, 2);
            buttonOpenDecipherForm.Name = "buttonOpenDecipherForm";
            buttonOpenDecipherForm.Size = new Size(199, 26);
            buttonOpenDecipherForm.TabIndex = 4;
            buttonOpenDecipherForm.Text = "Dechiffrieren";
            buttonOpenDecipherForm.UseVisualStyleBackColor = true;
            buttonOpenDecipherForm.Click += buttonOpenDecipherForm_Click;
            // 
            // buttonOpenFrequencyAnalysisForm
            // 
            buttonOpenFrequencyAnalysisForm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenFrequencyAnalysisForm.Location = new Point(761, 74);
            buttonOpenFrequencyAnalysisForm.Margin = new Padding(3, 2, 3, 2);
            buttonOpenFrequencyAnalysisForm.Name = "buttonOpenFrequencyAnalysisForm";
            buttonOpenFrequencyAnalysisForm.Size = new Size(199, 26);
            buttonOpenFrequencyAnalysisForm.TabIndex = 3;
            buttonOpenFrequencyAnalysisForm.Text = "Schlüssel Bestimmen";
            buttonOpenFrequencyAnalysisForm.UseVisualStyleBackColor = true;
            buttonOpenFrequencyAnalysisForm.Click += buttonOpenFrequencyAnalysisForm_Click;
            // 
            // buttonOpenKeylengthForm
            // 
            buttonOpenKeylengthForm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenKeylengthForm.Location = new Point(707, 44);
            buttonOpenKeylengthForm.Margin = new Padding(3, 2, 3, 2);
            buttonOpenKeylengthForm.Name = "buttonOpenKeylengthForm";
            buttonOpenKeylengthForm.Size = new Size(145, 26);
            buttonOpenKeylengthForm.TabIndex = 1;
            buttonOpenKeylengthForm.Text = "Friedmann Test";
            buttonOpenKeylengthForm.UseVisualStyleBackColor = true;
            buttonOpenKeylengthForm.Click += buttonOpenNewForm_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(980, 9);
            buttonHelp.Margin = new Padding(3, 2, 3, 2);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(35, 30);
            buttonHelp.TabIndex = 5;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonKappaTest
            // 
            buttonKappaTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonKappaTest.Location = new Point(870, 44);
            buttonKappaTest.Margin = new Padding(3, 2, 3, 2);
            buttonKappaTest.Name = "buttonKappaTest";
            buttonKappaTest.Size = new Size(145, 26);
            buttonKappaTest.TabIndex = 6;
            buttonKappaTest.Text = "KappaTest";
            buttonKappaTest.UseVisualStyleBackColor = true;
            buttonKappaTest.Click += buttonKappaTest_Click;
            // 
            // FormStartup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 526);
            Controls.Add(buttonKappaTest);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpenDecipherForm);
            Controls.Add(buttonOpenFrequencyAnalysisForm);
            Controls.Add(buttonOpenKeylengthForm);
            Controls.Add(textBoxInput);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormStartup";
            Text = "Vigenere";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInput;
        private Button buttonOpenDecipherForm;
        private Button buttonOpenFrequencyAnalysisForm;
        private Button buttonOpenKeylengthForm;
        private Button buttonHelp;
        private Button buttonKappaTest;
    }
}
