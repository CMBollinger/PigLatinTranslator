namespace Igpay_Atinlay_Anslatortray
{
    partial class frmPigLatinTranslator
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
            label1 = new Label();
            txtEnglish = new RichTextBox();
            label2 = new Label();
            txtPigLatin = new RichTextBox();
            btnTranslate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 26);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter English text here:";
            // 
            // txtEnglish
            // 
            txtEnglish.Location = new Point(12, 57);
            txtEnglish.Name = "txtEnglish";
            txtEnglish.Size = new Size(440, 109);
            txtEnglish.TabIndex = 1;
            txtEnglish.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 203);
            label2.Name = "label2";
            label2.Size = new Size(117, 15);
            label2.TabIndex = 2;
            label2.Text = "Pig Latin Translation:";
            // 
            // txtPigLatin
            // 
            txtPigLatin.Location = new Point(12, 233);
            txtPigLatin.Name = "txtPigLatin";
            txtPigLatin.ReadOnly = true;
            txtPigLatin.Size = new Size(440, 109);
            txtPigLatin.TabIndex = 3;
            txtPigLatin.Text = "";
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(12, 365);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(75, 23);
            btnTranslate.TabIndex = 4;
            btnTranslate.Text = "Translate";
            btnTranslate.UseVisualStyleBackColor = true;
            btnTranslate.Click += btnTranslate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(93, 365);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(377, 365);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmPigLatinTranslator
            // 
            AcceptButton = btnTranslate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(464, 400);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnTranslate);
            Controls.Add(txtPigLatin);
            Controls.Add(label2);
            Controls.Add(txtEnglish);
            Controls.Add(label1);
            Name = "frmPigLatinTranslator";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox txtEnglish;
        private Label label2;
        private RichTextBox txtPigLatin;
        private Button btnTranslate;
        private Button btnClear;
        private Button btnExit;
    }
}
