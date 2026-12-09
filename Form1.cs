using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using PrisonManagementSystem;

namespace prison_systm
{
    public partial class MainForm : Form
    {
        public static List<Prisoner> prisoners = new List<Prisoner>();

        public MainForm()
        {
            InitializeComponent();
            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            lblTotalCount.Text = prisoners.Count(p => !p.IsReleased).ToString();

            lblReleasedCount.Text = prisoners.Count(p => p.IsReleased).ToString();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateDashboard();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPrisonerForm form = new AddPrisonerForm();
            form.ShowDialog();

            UpdateDashboard();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewPrisonersForm form = new ViewPrisonersForm();
            form.ShowDialog();

            UpdateDashboard();
        }

        private void panelTotal_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }
    }
}