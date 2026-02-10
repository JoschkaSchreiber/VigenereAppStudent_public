namespace VigenereAppStudent
{
    partial class FormDecipher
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
            textBoxCipher = new TextBox();
            buttonDecipher = new Button();
            textBoxKeyword = new TextBox();
            textBoxOutput = new TextBox();
            buttonHelp = new Button();
            SuspendLayout();
            // 
            // textBoxCipher
            // 
            textBoxCipher.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxCipher.Location = new Point(10, 54);
            textBoxCipher.Margin = new Padding(3, 2, 3, 2);
            textBoxCipher.Multiline = true;
            textBoxCipher.Name = "textBoxCipher";
            textBoxCipher.ReadOnly = true;
            textBoxCipher.ScrollBars = ScrollBars.Vertical;
            textBoxCipher.Size = new Size(342, 374);
            textBoxCipher.TabIndex = 0;
            // 
            // buttonDecipher
            // 
            buttonDecipher.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDecipher.Location = new Point(264, 432);
            buttonDecipher.Margin = new Padding(3, 2, 3, 2);
            buttonDecipher.Name = "buttonDecipher";
            buttonDecipher.Size = new Size(88, 20);
            buttonDecipher.TabIndex = 1;
            buttonDecipher.Text = "Dechiffrieren";
            buttonDecipher.UseVisualStyleBackColor = true;
            buttonDecipher.Click += buttonDecipher_Click;
            // 
            // textBoxKeyword
            // 
            textBoxKeyword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxKeyword.Location = new Point(10, 432);
            textBoxKeyword.Margin = new Padding(3, 2, 3, 2);
            textBoxKeyword.Name = "textBoxKeyword";
            textBoxKeyword.PlaceholderText = "Schlüsselwort";
            textBoxKeyword.Size = new Size(249, 23);
            textBoxKeyword.TabIndex = 2;
            textBoxKeyword.TextChanged += textBoxKeyword_TextChanged;
            // 
            // textBoxOutput
            // 
            textBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxOutput.Location = new Point(397, 54);
            textBoxOutput.Margin = new Padding(3, 2, 3, 2);
            textBoxOutput.Multiline = true;
            textBoxOutput.Name = "textBoxOutput";
            textBoxOutput.ReadOnly = true;
            textBoxOutput.ScrollBars = ScrollBars.Vertical;
            textBoxOutput.Size = new Size(540, 374);
            textBoxOutput.TabIndex = 3;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(901, 9);
            buttonHelp.Margin = new Padding(3, 2, 3, 2);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(35, 30);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // FormDecipher
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 470);
            Controls.Add(buttonHelp);
            Controls.Add(textBoxOutput);
            Controls.Add(textBoxKeyword);
            Controls.Add(buttonDecipher);
            Controls.Add(textBoxCipher);
            HelpButton = true;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormDecipher";
            Text = "FormDecipher";
            Load += FormDecipher_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxCipher;
        private Button buttonDecipher;
        private TextBox textBoxKeyword;
        private TextBox textBoxOutput;
        private Button buttonHelp;
    }
}