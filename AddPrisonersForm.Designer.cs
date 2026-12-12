namespace prison_systm
{
    partial class AddPrisonerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblName = new System.Windows.Forms.Label();
            this.inpName = new System.Windows.Forms.TextBox();

            this.lblAge = new System.Windows.Forms.Label();
            this.inpAge = new System.Windows.Forms.NumericUpDown();

            this.lblCrime = new System.Windows.Forms.Label();
            this.inpCrime = new System.Windows.Forms.TextBox();

            this.lblSentence = new System.Windows.Forms.Label();
            this.inpSentence = new System.Windows.Forms.NumericUpDown();

            this.lblStartDate = new System.Windows.Forms.Label();
            this.inpStartDate = new System.Windows.Forms.DateTimePicker();

            this.btnSave = new System.Windows.Forms.Button();

            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            this.lblTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.inpAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inpSentence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();

            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTitle.Location = new System.Drawing.Point(40, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(267, 50);
            this.lblTitle.TabIndex = 16;
            this.lblTitle.Text = "Add Prisoner";

            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblName.Location = new System.Drawing.Point(55, 110);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(144, 25);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Prisoner Name";

            // 
            // inpName
            // 
            this.inpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inpName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpName.Location = new System.Drawing.Point(230, 105);
            this.inpName.Name = "inpName";
            this.inpName.Size = new System.Drawing.Size(390, 32);
            this.inpName.TabIndex = 1;

            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblAge.Location = new System.Drawing.Point(55, 165);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(47, 25);
            this.lblAge.TabIndex = 2;
            this.lblAge.Text = "Age";

            // 
            // inpAge
            // 
            this.inpAge.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpAge.Location = new System.Drawing.Point(230, 160);
            this.inpAge.Minimum = 1;
            this.inpAge.Maximum = 100;
            this.inpAge.Value = 18;
            this.inpAge.Name = "inpAge";
            this.inpAge.Size = new System.Drawing.Size(390, 32);
            this.inpAge.TabIndex = 3;

            // 
            // lblCrime
            // 
            this.lblCrime.AutoSize = true;
            this.lblCrime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCrime.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblCrime.Location = new System.Drawing.Point(55, 220);
            this.lblCrime.Name = "lblCrime";
            this.lblCrime.Size = new System.Drawing.Size(106, 25);
            this.lblCrime.TabIndex = 4;
            this.lblCrime.Text = "Crime Type";

            // 
            // inpCrime
            // 
            this.inpCrime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inpCrime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpCrime.Location = new System.Drawing.Point(230, 215);
            this.inpCrime.Name = "inpCrime";
            this.inpCrime.Size = new System.Drawing.Size(390, 32);
            this.inpCrime.TabIndex = 5;

            // 
            // lblSentence
            // 
            this.lblSentence.AutoSize = true;
            this.lblSentence.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSentence.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblSentence.Location = new System.Drawing.Point(55, 275);
            this.lblSentence.Name = "lblSentence";
            this.lblSentence.Size = new System.Drawing.Size(140, 25);
            this.lblSentence.TabIndex = 6;
            this.lblSentence.Text = "Sentence Years";

            // 
            // inpSentence
            // 
            this.inpSentence.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpSentence.Location = new System.Drawing.Point(230, 270);
            this.inpSentence.Minimum = 1;
            this.inpSentence.Maximum = 100;
            this.inpSentence.Value = 1;
            this.inpSentence.Name = "inpSentence";
            this.inpSentence.Size = new System.Drawing.Size(390, 32);
            this.inpSentence.TabIndex = 7;

            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblStartDate.Location = new System.Drawing.Point(55, 330);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(94, 25);
            this.lblStartDate.TabIndex = 9;
            this.lblStartDate.Text = "Start Date";

            // 
            // inpStartDate
            // 
            this.inpStartDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.inpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.inpStartDate.Location = new System.Drawing.Point(230, 325);
            this.inpStartDate.Name = "inpStartDate";
            this.inpStartDate.Size = new System.Drawing.Size(390, 32);
            this.inpStartDate.TabIndex = 10;

            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(230, 395);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(390, 55);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save Prisoner";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;

            // 
            // AddPrisonerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 250);
            this.ClientSize = new System.Drawing.Size(700, 500);

            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.inpName);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.inpAge);
            this.Controls.Add(this.lblCrime);
            this.Controls.Add(this.inpCrime);
            this.Controls.Add(this.lblSentence);
            this.Controls.Add(this.inpSentence);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.inpStartDate);
            this.Controls.Add(this.btnSave);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "AddPrisonerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Prisoner";

            this.Load += new System.EventHandler(this.AddPrisonerForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.inpAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inpSentence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox inpName;

        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.NumericUpDown inpAge;

        private System.Windows.Forms.Label lblCrime;
        private System.Windows.Forms.TextBox inpCrime;

        private System.Windows.Forms.Label lblSentence;
        private System.Windows.Forms.NumericUpDown inpSentence;

        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker inpStartDate;

        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.ErrorProvider errorProvider1;

        private System.Windows.Forms.Label lblTitle;
    }
}
