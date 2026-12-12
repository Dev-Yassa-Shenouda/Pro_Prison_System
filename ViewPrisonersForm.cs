
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class ViewPrisonersForm : Form
    {
        string conStr = MainForm.con;

        public ViewPrisonersForm()
        {
            InitializeComponent();
            RefreshPrisoners();
        }

        private void RefreshPrisoners()
        {
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Prisoners", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPrisoners.DataSource = dt;
                dgvPrisoners.ClearSelection();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }

            int id = Convert.ToInt32(dgvPrisoners.SelectedRows[0].Cells["Id"].Value);

            AddPrisonerForm frm = new AddPrisonerForm(id);
            frm.ShowDialog();
            RefreshPrisoners();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this prisoner?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvPrisoners.SelectedRows[0].Cells["Id"].Value);

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Prisoners WHERE Id=@Id", conn);
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                RefreshPrisoners();
                MessageBox.Show("Prisoner Deleted Successfully");
            }
        }

        private void Release_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prisoner first.");
                return;
            }
            if (Convert.ToBoolean(dgvPrisoners.SelectedRows[0].Cells["IsReleased"].Value))
            {
                MessageBox.Show("This prisoner is already released.");
                return;
            }

            int id = Convert.ToInt32(dgvPrisoners.SelectedRows[0].Cells["Id"].Value);
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Prisoners SET IsReleased = 1 WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            RefreshPrisoners();
            MessageBox.Show("Prisoner Released Successfully");
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvPrisoners.Rows)
            {
                row.Selected = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = dgvPrisoners.DefaultCellStyle.BackColor;
                }
            }

            dgvPrisoners.ClearSelection();

            if (string.IsNullOrWhiteSpace(searchText))
                return;

            foreach (DataGridViewRow row in dgvPrisoners.Rows)
            {
                if (row.Cells["Name"].Value != null &&
                    row.Cells["Name"].Value
                        .ToString()
                        .ToLower()
                        .Contains(searchText))
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.Style.BackColor = Color.Yellow;
                    }
                    row.DefaultCellStyle.BackColor = Color.Yellow; 
                    dgvPrisoners.FirstDisplayedScrollingRowIndex = row.Index;
                }
            }
        }
 
    }
}
