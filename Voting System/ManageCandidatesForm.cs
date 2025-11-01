using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class ManageCandidatesForm : Form
    {
        private DataGridView dgvCandidates;
        private TextBox txtName;
        private ComboBox cmbPosition;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClose;
        private Label lblName;
        private Label lblPosition;
        private Label lblTitle;
        private int selectedCandidateID = -1;

        public ManageCandidatesForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadCandidates();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Manage Candidates";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title
            lblTitle = new Label()
            {
                Text = "Candidate Management",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(250, 20),
                Size = new System.Drawing.Size(300, 30)
            };

            // DataGridView
            dgvCandidates = new DataGridView()
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(740, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvCandidates.CellClick += DgvCandidates_CellClick;

            // Input Fields
            lblName = new Label()
            {
                Text = "Candidate Name:",
                Location = new System.Drawing.Point(50, 400),
                Size = new System.Drawing.Size(120, 20)
            };

            txtName = new TextBox()
            {
                Location = new System.Drawing.Point(180, 397),
                Size = new System.Drawing.Size(200, 25)
            };

            lblPosition = new Label()
            {
                Text = "Position:",
                Location = new System.Drawing.Point(50, 440),
                Size = new System.Drawing.Size(120, 20)
            };

            cmbPosition = new ComboBox()
            {
                Location = new System.Drawing.Point(180, 437),
                Size = new System.Drawing.Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPosition.Items.AddRange(new object[] { "President", "Secretary" });
            cmbPosition.SelectedIndex = 0;

            // Buttons
            btnAdd = new Button()
            {
                Text = "Add Candidate",
                Location = new System.Drawing.Point(420, 397),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White
            };
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button()
            {
                Text = "Update Selected",
                Location = new System.Drawing.Point(560, 397),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.Blue,
                ForeColor = System.Drawing.Color.White,
                Enabled = false
            };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button()
            {
                Text = "Delete Selected",
                Location = new System.Drawing.Point(420, 447),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White,
                Enabled = false
            };
            btnDelete.Click += BtnDelete_Click;

            btnClose = new Button()
            {
                Text = "Close",
                Location = new System.Drawing.Point(560, 447),
                Size = new System.Drawing.Size(120, 35)
            };
            btnClose.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblTitle, dgvCandidates, lblName, txtName, lblPosition, cmbPosition,
                btnAdd, btnUpdate, btnDelete, btnClose
            });
        }

        private void LoadCandidates()
        {
            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT CandidateID as 'ID', 
                                    Name as 'Candidate Name', 
                                    Position, 
                                    Votes as 'Total Votes'
                                    FROM Candidates 
                                    ORDER BY Position, Name";

                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCandidates.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading candidates: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCandidates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCandidates.Rows[e.RowIndex];
                selectedCandidateID = Convert.ToInt32(row.Cells["ID"].Value);
                txtName.Text = row.Cells["Candidate Name"].Value.ToString();
                cmbPosition.SelectedItem = row.Cells["Position"].Value.ToString();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter candidate name!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Candidates (Name, Position, Votes) VALUES (@name, @position, 0)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@position", cmbPosition.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Candidate added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadCandidates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding candidate: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCandidateID == -1)
            {
                MessageBox.Show("Please select a candidate to update!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter candidate name!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE Candidates SET Name = @name, Position = @position WHERE CandidateID = @id";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@position", cmbPosition.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@id", selectedCandidateID);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Candidate updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadCandidates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating candidate: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCandidateID == -1)
            {
                MessageBox.Show("Please select a candidate to delete!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this candidate?\n\n" +
                "WARNING: All votes for this candidate will also be affected!",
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
                        string query = "DELETE FROM Candidates WHERE CandidateID = @id";
                        using (var cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedCandidateID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Candidate deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadCandidates();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting candidate: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            cmbPosition.SelectedIndex = 0;
            selectedCandidateID = -1;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }
}