using System;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;
using Voting_System;

namespace Voting_System
{
    public partial class VotingForm : Form
    {
        private int currentVoterID;

        public VotingForm(int voterID)
        {
            InitializeComponent();
            currentVoterID = voterID;
            SetupCheckboxTags();
            CheckIfAlreadyVoted();
        }

        private void CheckIfAlreadyVoted()
        {
            if (DatabaseHelper.HasVoterVoted(currentVoterID))
            {
                MessageBox.Show("You have already voted! You cannot vote again.",
                    "Already Voted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Disable all checkboxes and vote button
                DisableVoting();
            }
        }

        private void DisableVoting()
        {
            chkricky.Enabled = false;
            chkmist.Enabled = false;
            chkannel.Enabled = false;
            chkdali.Enabled = false;
            chksasha.Enabled = false;
            chksim.Enabled = false;
            chklisp.Enabled = false;
            chkkinsa.Enabled = false;
            btnvote.Enabled = false;
            btnvote.Text = "Already Voted";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
        }

        private void SetupCheckboxTags()
        {
            // Map checkbox Tag to candidate IDs
            chkricky.Tag = 1;
            chkmist.Tag = 2;
            chkannel.Tag = 3;
            chkdali.Tag = 4;
            chksasha.Tag = 5;
            chksim.Tag = 6;
            chklisp.Tag = 7;
            chkkinsa.Tag = 8;
        }

        private void btnvote_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if already voted (double-check)
                if (DatabaseHelper.HasVoterVoted(currentVoterID))
                {
                    MessageBox.Show("You have already voted!", "Already Voted",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Allow one selection per category
                var presChecks = new[] { chkricky, chkmist, chkannel, chkdali }
                    .Where(c => c.Checked).ToList();
                var secChecks = new[] { chksasha, chksim, chklisp, chkkinsa }
                    .Where(c => c.Checked).ToList();

                if (presChecks.Count != 1 || secChecks.Count != 1)
                {
                    MessageBox.Show("Please select one President and one Secretary candidate.",
                        "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm vote
                var result = MessageBox.Show(
                    "Are you sure you want to cast your vote? This action cannot be undone.",
                    "Confirm Vote",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                int presID = Convert.ToInt32(presChecks.First().Tag);
                int secID = Convert.ToInt32(secChecks.First().Tag);

                // Record vote
                DatabaseHelper.RecordVote(currentVoterID, presID, secID);

                MessageBox.Show("Your vote has been recorded successfully. Thank you for voting!",
                    "Vote Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Disable voting after successful vote
                DisableVoting();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording vote: " + ex.Message,
                    "Vote Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gboxpresidents_Enter(object sender, EventArgs e)
        {
        }

        private void Votingform_Load(object sender, EventArgs e)
        {
        }

        // Add logout functionality
        private void btnLogout_Click(object sender, EventArgs e)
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
    }
}