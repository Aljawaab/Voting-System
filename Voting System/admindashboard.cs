/*using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using Voting_System;

namespace Voting_System
{
    public partial class admindashboard : Form
    {
        private DataGridView dgvResults;
        private Button btnRefresh;
        private Button btnLogout;
        private Button btnViewVoters;
        private Label lblTotalVotes;
        private Label lblRegisteredVoters;
        //private GroupBox gboxpresidents;
        //private GroupBox gboxsecretaries;
        private GroupBox gbStatistics;

        public admindashboard()
        {
            //InitializeComponent();
            InitializeCustomComponents();
            LoadResults();
            LoadStatistics();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Admin Dashboard - Voting Results";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Statistics GroupBox
            gbStatistics = new GroupBox()
            {
                Text = "Statistics",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(840, 80)
            };

            lblTotalVotes = new Label()
            {
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(300, 25),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };

            lblRegisteredVoters = new Label()
            {
                Location = new System.Drawing.Point(350, 30),
                Size = new System.Drawing.Size(300, 25),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };

            gbStatistics.Controls.Add(lblTotalVotes);
            gbStatistics.Controls.Add(lblRegisteredVoters);

            // Results DataGridView
            dgvResults = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 120),
                Size = new System.Drawing.Size(840, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            // Buttons
            btnRefresh = new Button()
            {
                Text = "Refresh Results",
                Location = new System.Drawing.Point(20, 490),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.Blue,
                ForeColor = System.Drawing.Color.White
            };
            btnRefresh.Click += (s, e) => { LoadResults(); LoadStatistics(); };

            btnViewVoters = new Button()
            {
                Text = "View All Voters",
                Location = new System.Drawing.Point(190, 490),
                Size = new System.Drawing.Size(150, 35)
            };
            btnViewVoters.Click += BtnViewVoters_Click;

            btnLogout = new Button()
            {
                Text = "Logout",
                Location = new System.Drawing.Point(710, 490),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White
            };
            btnLogout.Click += BtnLogout_Click;

            // Add controls
            this.Controls.AddRange(new Control[] {
                gbStatistics, dgvResults, btnRefresh, btnViewVoters, btnLogout
            });
        }

        private void LoadResults()
        {
            try
            {
                // Check if dgvResults is initialized
                if (dgvResults == null)
                {
                    MessageBox.Show("DataGridView is not initialized");
                    return;
                }

                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT CandidateID as ""ID"", 
                            Name as ""Candidate Name"", 
                            Position, 
                            Votes as ""Total Votes""
                            FROM Candidates 
                            ORDER BY Position, Votes DESC";

                    using (var adapter = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Check if DataTable has data
                        if (dt.Rows.Count > 0)
                        {
                            dgvResults.DataSource = dt;

                            if (dgvResults.Columns.Count > 0 && dgvResults.Columns["ID"] != null)
                            {
                                dgvResults.Columns["ID"].Width = 50;
                            }
                        }
                        else
                        {
                            MessageBox.Show("No data available to display.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading results: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    // Get total votes cast
                    string votesQuery = "SELECT COUNT(*) FROM Votes";
                    using (var cmd = new SQLiteCommand(votesQuery, conn))
                    {
                        long totalVotes = (long)cmd.ExecuteScalar();
                        lblTotalVotes.Text = $"Total Votes Cast: {totalVotes}";
                    }

                    // Get registered voters
                    string votersQuery = "SELECT COUNT(*) FROM Voters";
                    using (var cmd = new SQLiteCommand(votersQuery, conn))
                    {
                        long totalVoters = (long)cmd.ExecuteScalar();
                        lblRegisteredVoters.Text = $"Registered Voters: {totalVoters}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewVoters_Click(object sender, EventArgs e)
        {
            VotersListForm votersForm = new VotersListForm();
            votersForm.ShowDialog();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void admindashboard_Load(object sender, EventArgs e)
        {

        }
    }
}*/

using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class admindashboard : Form
    {
        private DataGridView dgvResults;
        private Button btnRefresh;
        private Button btnLogout;
        private Button btnViewVoters;
        private Button btnManageCandidates;
        private Button btnManageVoters;
        private Button btnResetVoting;
        private Label lblTotalVotes;
        private Label lblRegisteredVoters;
        private GroupBox gbStatistics;
        private TabControl tabControl;
        private TabPage tabResults;
        private TabPage tabManagement;

        public admindashboard()
        {
            //InitializeComponent();
            InitializeCustomComponents();
            LoadResults();
            LoadStatistics();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Admin Dashboard - Voting Management System";
            this.Size = new System.Drawing.Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create Tab Control
            tabControl = new TabControl()
            {
                Location = new System.Drawing.Point(10, 10),
                Size = new System.Drawing.Size(910, 580)
            };

            // Results Tab
            tabResults = new TabPage("Voting Results");
            InitializeResultsTab();

            // Management Tab
            tabManagement = new TabPage("Management");
            InitializeManagementTab();

            tabControl.TabPages.Add(tabResults);
            tabControl.TabPages.Add(tabManagement);

            // Logout Button
            btnLogout = new Button()
            {
                Text = "Logout",
                Location = new System.Drawing.Point(790, 600),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White
            };
            btnLogout.Click += BtnLogout_Click;

            this.Controls.Add(tabControl);
            this.Controls.Add(btnLogout);
        }

        private void InitializeResultsTab()
        {
            // Statistics GroupBox
            gbStatistics = new GroupBox()
            {
                Text = "Statistics",
                Location = new System.Drawing.Point(20, 10),
                Size = new System.Drawing.Size(850, 80)
            };

            lblTotalVotes = new Label()
            {
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(300, 25),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };

            lblRegisteredVoters = new Label()
            {
                Location = new System.Drawing.Point(350, 30),
                Size = new System.Drawing.Size(300, 25),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };

            gbStatistics.Controls.Add(lblTotalVotes);
            gbStatistics.Controls.Add(lblRegisteredVoters);

            // Results DataGridView
            dgvResults = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 100),
                Size = new System.Drawing.Size(850, 380),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            // Refresh Button
            btnRefresh = new Button()
            {
                Text = "Refresh Results",
                Location = new System.Drawing.Point(20, 490),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.Blue,
                ForeColor = System.Drawing.Color.White
            };
            btnRefresh.Click += (s, e) => { LoadResults(); LoadStatistics(); };

            tabResults.Controls.Add(gbStatistics);
            tabResults.Controls.Add(dgvResults);
            tabResults.Controls.Add(btnRefresh);
        }

        private void InitializeManagementTab()
        {
            Label lblManagement = new Label()
            {
                Text = "System Management",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(300, 20),
                Size = new System.Drawing.Size(300, 30)
            };

            // Manage Candidates Button
            btnManageCandidates = new Button()
            {
                Text = "Manage Candidates",
                Location = new System.Drawing.Point(150, 80),
                Size = new System.Drawing.Size(250, 60),
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnManageCandidates.Click += BtnManageCandidates_Click;

            // Manage Voters Button
            btnManageVoters = new Button()
            {
                Text = "Manage Voters",
                Location = new System.Drawing.Point(500, 80),
                Size = new System.Drawing.Size(250, 60),
                BackColor = System.Drawing.Color.Blue,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnManageVoters.Click += BtnManageVoters_Click;

            // View All Voters Button
            btnViewVoters = new Button()
            {
                Text = "View All Voters",
                Location = new System.Drawing.Point(150, 170),
                Size = new System.Drawing.Size(250, 60),
                BackColor = System.Drawing.Color.Orange,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnViewVoters.Click += BtnViewVoters_Click;

            // Reset Voting System Button
            btnResetVoting = new Button()
            {
                Text = "Reset Voting System",
                Location = new System.Drawing.Point(500, 170),
                Size = new System.Drawing.Size(250, 60),
                BackColor = System.Drawing.Color.DarkRed,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold)
            };
            btnResetVoting.Click += BtnResetVoting_Click;

            // Info Labels
            Label lblInfo = new Label()
            {
                Text = "Management Features:\n\n" +
                       "• Manage Candidates: Add, Edit, Delete candidates\n" +
                       "• Manage Voters: View, Delete voters\n" +
                       "• View All Voters: See complete voter list with voting status\n" +
                       "• Reset Voting: Clear all votes (use with caution!)",
                Location = new System.Drawing.Point(150, 260),
                Size = new System.Drawing.Size(600, 150),
                Font = new System.Drawing.Font("Arial", 10)
            };

            tabManagement.Controls.Add(lblManagement);
            tabManagement.Controls.Add(btnManageCandidates);
            tabManagement.Controls.Add(btnManageVoters);
            tabManagement.Controls.Add(btnViewVoters);
            tabManagement.Controls.Add(btnResetVoting);
            tabManagement.Controls.Add(lblInfo);
        }

        private void LoadResults()
        {
            try
            {
                if (dgvResults == null)
                {
                    MessageBox.Show("DataGridView is not initialized");
                    return;
                }

                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT CandidateID as 'ID', 
                            Name as 'Candidate Name', 
                            Position, 
                            Votes as 'Total Votes'
                            FROM Candidates 
                            ORDER BY Position, Votes DESC";

                    using (var adapter = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dgvResults.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No data available to display.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading results: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    string votesQuery = "SELECT COUNT(*) FROM Votes";
                    using (var cmd = new SQLiteCommand(votesQuery, conn))
                    {
                        long totalVotes = (long)cmd.ExecuteScalar();
                        lblTotalVotes.Text = $"Total Votes Cast: {totalVotes}";
                    }

                    string votersQuery = "SELECT COUNT(*) FROM Voters";
                    using (var cmd = new SQLiteCommand(votersQuery, conn))
                    {
                        long totalVoters = (long)cmd.ExecuteScalar();
                        lblRegisteredVoters.Text = $"Registered Voters: {totalVoters}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnManageCandidates_Click(object sender, EventArgs e)
        {
            ManageCandidatesForm candidatesForm = new ManageCandidatesForm();
            candidatesForm.ShowDialog();
            LoadResults(); // Refresh after managing
        }

        private void BtnManageVoters_Click(object sender, EventArgs e)
        {
            ManageVotersForm votersForm = new ManageVotersForm();
            votersForm.ShowDialog();
            LoadStatistics(); // Refresh after managing
        }

        private void BtnViewVoters_Click(object sender, EventArgs e)
        {
            VotersListForm votersForm = new VotersListForm();
            votersForm.ShowDialog();
        }

        private void BtnResetVoting_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "WARNING: This will reset all votes and voting status!\n\n" +
                "• All vote records will be deleted\n" +
                "• All voters will be marked as 'not voted'\n" +
                "• Candidate vote counts will be reset to 0\n\n" +
                "This action CANNOT be undone!\n\n" +
                "Are you sure you want to continue?",
                "Reset Voting System",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                    {
                        conn.Open();

                        // Delete all votes
                        new SQLiteCommand("DELETE FROM Votes", conn).ExecuteNonQuery();

                        // Reset voter status
                        new SQLiteCommand("UPDATE Voters SET HasVoted = 0", conn).ExecuteNonQuery();

                        // Reset candidate vote counts
                        new SQLiteCommand("UPDATE Candidates SET Votes = 0", conn).ExecuteNonQuery();
                    }

                    MessageBox.Show("Voting system has been reset successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadResults();
                    LoadStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error resetting voting system: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void admindashboard_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // admindashboard
            // 
            this.ClientSize = new System.Drawing.Size(659, 298);
            this.Name = "admindashboard";
            this.ResumeLayout(false);

        }
    }
} 