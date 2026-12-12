using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class AddPrisonerForm : Form
    {
        string connStr = MainForm.con;
        private int prisonerId = 0;
        private bool isUpdate = false;
        public AddPrisonerForm()
        {
            InitializeComponent();
        }
        public AddPrisonerForm(int id)
        {
            InitializeComponent();
            prisonerId = id;
            isUpdate = true;
        }
        private void AddPrisonerForm_Load(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            inpStartDate.Value = DateTime.Today;

            if (isUpdate)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Prisoners WHERE Id=" + prisonerId, conn);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            inpName.Text = dt.Rows[0]["Name"].ToString();
                            inpBirth.Value = Convert.ToDateTime(dt.Rows[0]["Birth"]);
                            inpCrime.Text = dt.Rows[0]["CrimeType"].ToString();
                            years.Text = dt.Rows[0]["years"].ToString();
                            months.Text = dt.Rows[0]["months"].ToString();
                            days.Text = dt.Rows[0]["days"].ToString();
                            inpStartDate.Value = Convert.ToDateTime(dt.Rows[0]["StartDate"]);
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading prisoner: " + ex.Message);
                }
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(inpName.Text))
            {
                errorProvider1.SetError(inpName, "Enter prisoner name");
                inpName.Focus();
                return;
            }

            DateTime Birth = inpBirth.Value.Date;
            if (Birth < DateTime.Today.AddYears(-100) || Birth > DateTime.Today.AddYears(-10))
            {
                errorProvider1.SetError(inpBirth, "Invalid birth date.");
                inpBirth.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(inpCrime.Text))
            {
                errorProvider1.SetError(inpCrime, "Enter crime type");
                inpCrime.Focus();
                return;
            }

            int y = Convert.ToInt32(years.Value);
            int m = Convert.ToInt32(months.Value);
            int d = Convert.ToInt32(days.Value);
            if (y == 0 && m == 0 && d == 0)
            {
                errorProvider1.SetError(years, "Duration cannot be 0/0/0");
                errorProvider1.SetError(months, "Duration cannot be 0/0/0");
                errorProvider1.SetError(days, "Duration cannot be 0/0/0");

                years.Focus();
                return;
            }

            if (inpStartDate.Value.Date > DateTime.Today)
            {
                errorProvider1.SetError(inpStartDate, "Start date cannot be in the future");
                inpStartDate.Focus();
                return;
            }


        try {
                string sql;

                if (isUpdate)
                {
                    sql =
                    "UPDATE Prisoners SET " +
                    "Name=@Name," +
                    "Birth=@Birth," +
                    "CrimeType=@CrimeType," +
                    "years=@years," +
                    "months=@months," +
                    "days=@days," +
                    "StartDate=@StartDate " +
                    "WHERE Id=@Id";
                } else
                {
                    sql =
                    "INSERT INTO Prisoners (Name,Birth,CrimeType,years,months,days,StartDate) VALUES " +
                    "(@Name,@Birth,@CrimeType,@years,@months,@days,@StartDate)";
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", inpName.Text.Trim().ToLower());
                    cmd.Parameters.AddWithValue("@Birth", Birth);
                    cmd.Parameters.AddWithValue("@CrimeType", inpCrime.Text.Trim().ToLower());
                    cmd.Parameters.AddWithValue("@StartDate", inpStartDate.Value.Date);
                    cmd.Parameters.AddWithValue("@years", y);
                    cmd.Parameters.AddWithValue("@months", m);
                    cmd.Parameters.AddWithValue("@days", d);
                    if (isUpdate)
                    {
                        cmd.Parameters.AddWithValue("@Id", prisonerId);
                    }
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Prisoner Added Successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            } 
            catch (Exception ex){
                MessageBox.Show("Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        

 
    }
   
}