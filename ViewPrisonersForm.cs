using System;
using System.Linq;
using System.Windows.Forms;
using PrisonManagementSystem;

namespace prison_systm
{
    public partial class ViewPrisonersForm : Form
    {
        public ViewPrisonersForm()
        {
            InitializeComponent();
            RefreshPrisoners();
        }

        private void RefreshPrisoners()
        {
            dgvPrisoners.DataSource = null;

            dgvPrisoners.DataSource = MainForm.prisoners
                .Where(p => !p.IsReleased)
                .ToList();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.CurrentRow == null ||
                dgvPrisoners.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please Select a Prisoner");
                return;
            }

            Prisoner selectedPrisoner =
                (Prisoner)dgvPrisoners.CurrentRow.DataBoundItem;

            selectedPrisoner.IsReleased = true;

            RefreshPrisoners();

            MessageBox.Show("Prisoner Released Successfully");
        }
    }
}