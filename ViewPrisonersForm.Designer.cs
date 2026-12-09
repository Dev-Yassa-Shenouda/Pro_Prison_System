
namespace prison_systm
{
    partial class ViewPrisonersForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvPrisoners;
        private System.Windows.Forms.Button btnRelease;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvPrisoners = new System.Windows.Forms.DataGridView();
            this.btnRelease = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisoners)).BeginInit();
            this.SuspendLayout();

            // dgvPrisoners
            this.dgvPrisoners.AllowUserToAddRows = false;
            this.dgvPrisoners.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrisoners.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrisoners.Location = new System.Drawing.Point(14, 15);
            this.dgvPrisoners.Name = "dgvPrisoners";
            this.dgvPrisoners.ReadOnly = true;
            this.dgvPrisoners.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrisoners.MultiSelect = false;
            this.dgvPrisoners.RowHeadersWidth = 62;
            this.dgvPrisoners.Size = new System.Drawing.Size(855, 420);
            this.dgvPrisoners.TabIndex = 0;

            // btnRelease
            this.btnRelease.Location = new System.Drawing.Point(348, 455);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(180, 45);
            this.btnRelease.TabIndex = 1;
            this.btnRelease.Text = "Release Prisoner";
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click +=
                new System.EventHandler(this.btnRelease_Click);

            // ViewPrisonersForm
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 539);

            this.Controls.Add(this.dgvPrisoners);
            this.Controls.Add(this.btnRelease);

            this.Name = "ViewPrisonersForm";
            this.Text = "View Prisoners";

            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisoners)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
