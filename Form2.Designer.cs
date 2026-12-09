namespace prison_systm
{
    partial class AddPrisonerForm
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
            this.txName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textAge = new System.Windows.Forms.TextBox();
            this.txtCrime = new System.Windows.Forms.Label();
            this.textCrime = new System.Windows.Forms.TextBox();
            this.txtSentence = new System.Windows.Forms.Label();
            this.textSentence = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txName
            // 
            this.txName.AutoSize = true;
            this.txName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txName.Location = new System.Drawing.Point(14, 11);
            this.txName.Name = "txName";
            this.txName.Size = new System.Drawing.Size(184, 32);
            this.txName.TabIndex = 0;
            this.txName.Text = "Prisoner Name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(226, 17);
            this.txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(112, 26);
            this.txtName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Age";
            // 
            // textAge
            // 
            this.textAge.Location = new System.Drawing.Point(226, 79);
            this.textAge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textAge.Name = "textAge";
            this.textAge.Size = new System.Drawing.Size(112, 26);
            this.textAge.TabIndex = 3;
            // 
            // txtCrime
            // 
            this.txtCrime.AutoSize = true;
            this.txtCrime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCrime.Location = new System.Drawing.Point(14, 140);
            this.txtCrime.Name = "txtCrime";
            this.txtCrime.Size = new System.Drawing.Size(135, 32);
            this.txtCrime.TabIndex = 4;
            this.txtCrime.Text = "CrimeType";
            // 
            // textCrime
            // 
            this.textCrime.Location = new System.Drawing.Point(226, 146);
            this.textCrime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textCrime.Name = "textCrime";
            this.textCrime.Size = new System.Drawing.Size(112, 26);
            this.textCrime.TabIndex = 5;
            // 
            // txtSentence
            // 
            this.txtSentence.AutoSize = true;
            this.txtSentence.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSentence.Location = new System.Drawing.Point(14, 206);
            this.txtSentence.Name = "txtSentence";
            this.txtSentence.Size = new System.Drawing.Size(184, 32);
            this.txtSentence.TabIndex = 6;
            this.txtSentence.Text = "Sentence Years";
            // 
            // textSentence
            // 
            this.textSentence.Location = new System.Drawing.Point(226, 212);
            this.textSentence.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textSentence.Name = "textSentence";
            this.textSentence.Size = new System.Drawing.Size(112, 26);
            this.textSentence.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(14, 298);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(169, 50);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save Prisoner";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AddPrisonerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(655, 566);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.textSentence);
            this.Controls.Add(this.txtSentence);
            this.Controls.Add(this.textCrime);
            this.Controls.Add(this.txtCrime);
            this.Controls.Add(this.textAge);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txName);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "AddPrisonerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Prisoner";
            this.Load += new System.EventHandler(this.AddPrisonerForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textAge;
        private System.Windows.Forms.Label txtCrime;
        private System.Windows.Forms.TextBox textCrime;
        private System.Windows.Forms.Label txtSentence;
        private System.Windows.Forms.TextBox textSentence;
        private System.Windows.Forms.Button btnSave;
    }
}