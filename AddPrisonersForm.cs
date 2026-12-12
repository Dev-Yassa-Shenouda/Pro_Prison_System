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
        private bool isEdit = false;
        public AddPrisonerForm()
        {
            InitializeComponent();
        }
        public AddPrisonerForm(int id)
        {
            InitializeComponent();
            prisonerId = id;
            isEdit = true;
        }
        private void AddPrisonerForm_Load(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            inpStartDate.Value = DateTime.Today;

            if (isEdit)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Prisoners WHERE Id=" + prisonerId, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        inpName.Text = dt.Rows[0]["Name"].ToString();
                        inpAge.Text = dt.Rows[0]["Age"].ToString();
                        inpCrime.Text = dt.Rows[0]["CrimeType"].ToString();
                        inpSentence.Text = dt.Rows[0]["YearsCount"].ToString();
                        inpStartDate.Value = Convert.ToDateTime(dt.Rows[0]["StartDate"]);
                    }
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

            if (string.IsNullOrWhiteSpace(inpAge.Text))
            {
                errorProvider1.SetError(inpAge, "Enter prisoner age");
                inpAge.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(inpCrime.Text))
            {
                errorProvider1.SetError(inpCrime, "Enter crime type");
                inpCrime.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(inpSentence.Text))
            {
                errorProvider1.SetError(inpSentence, "Enter sentence years");
                inpSentence.Focus();
                return;
            }

            int age;
            if (!int.TryParse(inpAge.Text, out age)) //(age = inpAge.Text) > == int 
            {
                errorProvider1.SetError(inpAge, "Age must be a number");
                inpAge.Focus();
                return;
            }

            int years;
            if (!int.TryParse(inpSentence.Text, out years))
            {
                errorProvider1.SetError(inpSentence, "Sentence years must be a number");
                inpSentence.Focus();
                return;
            }


            string sql;

            if (isEdit)
            {
                sql =
                "UPDATE Prisoners SET " +
                "Name=@Name," +
                "Age=@Age," +
                "CrimeType=@CrimeType," +
                "YearsCount=@YearsCount," +
                "StartDate=@StartDate " +
                "WHERE Id=@Id";
            }else
            {
                sql =
                "INSERT INTO Prisoners (Name,Age,CrimeType,YearsCount,StartDate) VALUES " +
                "(@Name,@Age,@CrimeType,@YearsCount,@StartDate)";
            }




            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Name", inpName.Text.Trim().ToLower());
                cmd.Parameters.AddWithValue("@Age", int.Parse(inpAge.Text));
                cmd.Parameters.AddWithValue("@CrimeType", inpCrime.Text.Trim().ToLower());
                cmd.Parameters.AddWithValue("@YearsCount", int.Parse(inpSentence.Text));
                cmd.Parameters.AddWithValue("@StartDate", inpStartDate.Value.Date);
                if (isEdit)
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
    }
   
}