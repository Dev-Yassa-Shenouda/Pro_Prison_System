using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; 
using System.Windows.Forms;
namespace prison_systm
{
    public partial class MainForm : Form
    {
        //public static List<Prisoner> prisoners = new List<Prisoner>();
       public static string con =
               @"Data Source=(LocalDB)\MSSQLLocalDB;" +
               @"AttachDbFilename=|DataDirectory|\db.mdf;" +
               "Integrated Security=True";
        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Normal;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateDashboard();
        }
        private void UpdateDashboard()
        {
            //lblTotalCount.Text = prisoners.Count(p => !p.IsReleased).ToString();
            //lblReleasedCount.Text = prisoners.Count(p => p.IsReleased).ToString();

            using (SqlConnection c = new SqlConnection(con))
            {
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();

                SqlDataAdapter da1 =new SqlDataAdapter("SELECT * FROM Prisoners WHERE IsReleased = 0", c);
                SqlDataAdapter da2 =new SqlDataAdapter("SELECT * FROM Prisoners WHERE IsReleased = 1", c);
                
                da1.Fill(dt1);
                da2.Fill(dt2);

                lblTotalCount.Text = dt1.Rows.Count.ToString();
                lblReleasedCount.Text = dt2.Rows.Count.ToString();
            }
        }
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPrisonerForm form = new AddPrisonerForm();
            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnAdd.BackColor = Color.FromArgb(45, 120, 255);
            form.ShowDialog();
            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnAdd.BackColor = Color.FromArgb(45, 60, 85);
            UpdateDashboard();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewPrisonersForm form = new ViewPrisonersForm();
            btnDashboard.BackColor = Color.FromArgb(45, 60, 85);
            btnView.BackColor = Color.FromArgb(45, 120, 255);
            form.ShowDialog();
            btnDashboard.BackColor = Color.FromArgb(45, 120, 255);
            btnView.BackColor = Color.FromArgb(45, 60, 85);
            UpdateDashboard();             
        }
    }
}