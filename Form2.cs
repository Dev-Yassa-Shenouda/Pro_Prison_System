using PrisonManagementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class AddPrisonerForm : Form
    {
        public AddPrisonerForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Prisoner p = new Prisoner();

            p.ID = MainForm.prisoners.Count + 1;
            p.Name = txtName.Text;
            p.Age = int.Parse(textAge.Text);
            p.Crime = txtCrime.Text;
            p.SentenceYears = int.Parse(textSentence.Text);

            MainForm.prisoners.Add(p);

            MessageBox.Show("Prisoner Added Successfully");

            this.Close();
        }

        private void AddPrisonerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
