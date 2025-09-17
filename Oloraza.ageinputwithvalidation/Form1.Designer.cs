namespace Oloraza.ageinputwithvalidation
{
    partial class Form1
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
            txtAge = new TextBox();
            btnAge = new Button();
            lblAgeResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(489, 221);
            label1.Name = "label1";
            label1.Size = new Size(154, 41);
            label1.TabIndex = 0;
            label1.Text = "Enter Age:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(325, 59);
            txtAge.Multiline = true;
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(486, 137);
            txtAge.TabIndex = 1;
            // 
            // btnAge
            // 
            btnAge.Location = new Point(469, 348);
            btnAge.Name = "btnAge";
            btnAge.Size = new Size(188, 58);
            btnAge.TabIndex = 2;
            btnAge.Text = "Submit";
            btnAge.UseVisualStyleBackColor = true;
            btnAge.Click += btnAge_Click;
            // 
            // lblAgeResult
            // 
            lblAgeResult.AutoSize = true;
            lblAgeResult.Location = new Point(847, 289);
            lblAgeResult.Name = "lblAgeResult";
            lblAgeResult.Size = new Size(97, 41);
            lblAgeResult.TabIndex = 3;
            lblAgeResult.Text = "label2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1247, 837);
            Controls.Add(lblAgeResult);
            Controls.Add(btnAge);
            Controls.Add(txtAge);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAge;
        private Button btnAge;
        private Label lblAgeResult;
    }
}
