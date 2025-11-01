using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class ManageVotersForm : Form
    {
        private DataGridView dgvVoters;
        private Button btnDelete;
        private Button btnResetVoteStatus;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private int selectedVoterID = -1;

        public ManageVotersForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadVoters();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Manage Voters";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title
            lblTitle = new Label()
            {
                Text = "Voter Management",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(350, 20),
                Size = new System.Drawing.Size(300, 30)
            };

            // Search Controls
            lblSearch = new Label()
            {
                Text = "Search by Name:",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(120, 20)
            };

            txtSearch = new TextBox()
            {
                Location = new System.Drawing.Point(140, 67),
                Size = new System.Drawing.Size(200, 25)
            };

            btnSearch = new Button()
            {
                Text = "Search",
                Location = new System.Drawing.Point(350, 65),
                Size = new System.Drawing.Size(80, 30),
                BackColor = System.Drawing.Color.LightBlue
            };
            btnSearch.Click += BtnSearch_Click;

            // DataGridView
            dgvVoters = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 110),
                Size = new System.Drawing.Size(940, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvVoters.CellClick += DgvVoters_CellClick;

            // Buttons
            btnDelete = new Button()
            {
                Text = "Delete Selected Voter",
                Location = new System.Drawing.Point(20, 480),
                Size = new System.Drawing.Size(180, 40),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White,
                Enabled = false
            };
            btnDelete.Click += BtnDelete_Click;

            btnResetVoteStatus = new Button()
            {
                Text = "Reset Vote Status",
                Location = new System.Drawing.Point(220, 480),
                Size = new System.Drawing.Size(180, 40),
                BackColor = System.Drawing.Color.Orange,
                ForeColor = System.Drawing.Color.White,
                Enabled = false
            };
            btnResetVoteStatus.Click += BtnResetVoteStatus_Click;

            btnRefresh = new Button()
            {
                Text = "Refresh List",
                Location = new System.Drawing.Point(420, 480),
                Size = new System.Drawing.Size(150, 40),
                BackColor = System.Drawing.Color.Blue,
                ForeColor = System.Drawing.Color.White
            };
            btnRefresh.Click += (s, e) => LoadVoters();

            btnClose = new Button()
            {
                Text = "Close",
                Location = new System.Drawing.Point(810, 480),
                Size = new System.Drawing.Size(150, 40)
            };
            btnClose.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblTitle, lblSearch, txtSearch, btnSearch, dgvVoters,
                btnDelete, btnResetVoteStatus, btnRefresh, btnClose
            });
        }

        private void LoadVoters(string searchName = "")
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
                                    FROM Voters";

                    if (!string.IsNullOrWhiteSpace(searchName))
                    {
                        query += " WHERE FullName LIKE @search OR Username LIKE @search";
                    }

                    query += " ORDER BY RegistrationDate DESC";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchName))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchName + "%");
                        }

                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading voters: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadVoters(txtSearch.Text.Trim());
        }

        private void DgvVoters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVoters.Rows[e.RowIndex];
                selectedVoterID = Convert.ToInt32(row.Cells["ID"].Value);

                btnDelete.Enabled = true;
                btnResetVoteStatus.Enabled = true;
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedVoterID == -1)
            {
                MessageBox.Show("Please select a voter to delete!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this voter?\n\n" +
                "This will also delete:\n" +
                "• Their vote records\n" +
                "• Their account information\n\n" +
                "This action CANNOT be undone!",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                    {
                        conn.Open();

                        // First, delete their votes
                        string deleteVotes = "DELETE FROM Votes WHERE VoterID = @id";
                        using (var cmd = new SQLiteCommand(deleteVotes, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedVoterID);
                            cmd.ExecuteNonQuery();
                        }

                        // Then delete the voter
                        string deleteVoter = "DELETE FROM Voters WHERE VoterID = @id";
                        using (var cmd = new SQLiteCommand(deleteVoter, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedVoterID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Voter deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    selectedVoterID = -1;
                    btnDelete.Enabled = false;
                    btnResetVoteStatus.Enabled = false;
                    LoadVoters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting voter: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnResetVoteStatus_Click(object sender, EventArgs e)
        {
            if (selectedVoterID == -1)
            {
                MessageBox.Show("Please select a voter!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to reset this voter's voting status?\n\n" +
                "This will:\n" +
                "• Delete their vote record\n" +
                "• Allow them to vote again\n" +
                "• Update candidate vote counts\n\n" +
                "Continue?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                    {
                        conn.Open();

                        // Get the vote details before deleting
                        string getVoteQuery = "SELECT PresidentID, SecretaryID FROM Votes WHERE VoterID = @id";
                        int? presID = null;
                        int? secID = null;

                        using (var cmd = new SQLiteCommand(getVoteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedVoterID);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    presID = reader.IsDBNull(0) ? (int?)null : reader.GetInt32(0);
                                    secID = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1);
                                }
                            }
                        }

                        // Delete the vote
                        string deleteVote = "DELETE FROM Votes WHERE VoterID = @id";
                        using (var cmd = new SQLiteCommand(deleteVote, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedVoterID);
                            cmd.ExecuteNonQuery();
                        }

                        // Reset voter status
                        string resetStatus = "UPDATE Voters SET HasVoted = 0 WHERE VoterID = @id";
                        using (var cmd = new SQLiteCommand(resetStatus, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedVoterID);
                            cmd.ExecuteNonQuery();
                        }

                        // Decrease candidate vote counts
                        if (presID.HasValue)
                        {
                            string updatePres = "UPDATE Candidates SET Votes = Votes - 1 WHERE CandidateID = @id";
                            using (var cmd = new SQLiteCommand(updatePres, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", presID.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (secID.HasValue)
                        {
                            string updateSec = "UPDATE Candidates SET Votes = Votes - 1 WHERE CandidateID = @id";
                            using (var cmd = new SQLiteCommand(updateSec, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", secID.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    MessageBox.Show("Voter's voting status has been reset successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    selectedVoterID = -1;
                    btnDelete.Enabled = false;
                    btnResetVoteStatus.Enabled = false;
                    LoadVoters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error resetting vote status: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}