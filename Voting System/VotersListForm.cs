using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class VotersListForm : Form
    {
        private DataGridView dgvVoters;
        private Button btnClose;
        private Label lblTitle;

        public VotersListForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadVoters();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Registered Voters";
            this.Size = new System.Drawing.Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label()
            {
                Text = "All Registered Voters",
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 30)
            };

            dgvVoters = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(840, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnClose = new Button()
            {
                Text = "Close",
                Location = new System.Drawing.Point(380, 420),
                Size = new System.Drawing.Size(120, 35)
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, dgvVoters, btnClose });
        }

        private void LoadVoters()
        {
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                    VoterID as 'ID',
                                    FullName as 'Full Name',
                                    Username,
                                    Email,
                                    PhoneNumber as 'Phone',
                                    CASE WHEN HasVoted = 1 THEN 'Yes' ELSE 'No' END as 'Has Voted',
                                    RegistrationDate as 'Registration Date'
                                    FROM Voters
                                    ORDER BY RegistrationDate DESC";

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvVoters.DataSource = dt;

                    if (dgvVoters.Columns.Count > 0)
                    {
                        //dgvVoters.Columns["ID"].Width = 50;
                        //dgvVoters.Columns["Has Voted"].Width = 80;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voters: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

/*using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using Voting_System;

namespace Voting_System
{
    public partial class VotersListForm : Form
    {
        private DataGridView dgvVoters;
        private Button btnClose;
        private Label lblTitle;

        public VotersListForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadVoters();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Registered Voters";
            this.Size = new System.Drawing.Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label()
            {
                Text = "All Registered Voters",
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 30)
            };

            dgvVoters = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(840, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnClose = new Button()
            {
                Text = "Close",
                Location = new System.Drawing.Point(380, 420),
                Size = new System.Drawing.Size(120, 35)
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, dgvVoters, btnClose });
        }

        private void LoadVoters()
        {
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                    VoterID as 'ID',
                                    FullName as 'Full Name',
                                    Username,
                                    Email,
                                    PhoneNumber as 'Phone',
                                    CASE WHEN HasVoted = 1 THEN 'Yes' ELSE 'No' END as 'Has Voted',
                                    RegistrationDate as 'Registration Date'
                                    FROM Voters
                                    ORDER BY RegistrationDate DESC";

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvVoters.DataSource = dt;

                    if (dgvVoters.Columns.Count > 0)
                    {
                        dgvVoters.Columns["ID"].Width = 50;
                        dgvVoters.Columns["Has Voted"].Width = 80;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voters: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}*/