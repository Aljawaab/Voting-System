using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtusername.Text.Trim();
                string password = txtpass.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Try admin login first
                if (DatabaseHelper.AuthenticateAdmin(username, password))
                {
                    MessageBox.Show("Welcome Admin!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    admindashboard admin = new admindashboard();
                    admin.Show();
                    this.Hide();
                    return;
                }

                // Try voter login
                int? voterID = DatabaseHelper.AuthenticateVoter(username, password);
                if (voterID.HasValue)
                {
                    //MessageBox.Show("Welcome Voter!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VotingForm voter = new VotingForm(voterID.Value);
                    voter.Show();
                    this.Hide();
                    return;
                }

                // If both fail
                MessageBox.Show("Invalid username or password!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Login Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RegisterationForm regForm = new RegisterationForm();
            regForm.ShowDialog();
        }
    }
}
