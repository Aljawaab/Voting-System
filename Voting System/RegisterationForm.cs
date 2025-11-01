using System;
using System.Windows.Forms;
using Voting_System;

namespace Voting_System
{
    public partial class RegisterationForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private Button btnRegister;
        private Button btnCancel;
        private Label lblFullName;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblTitle;


        private void RegisterationForm_Load(object sender, EventArgs e)
        {
            // This method runs when the form loads.
            // You can leave it empty or initialize something here.
        }


        public RegisterationForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Voter Registration";
            this.Size = new System.Drawing.Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            lblTitle = new Label()
            {
                Text = "Register New Voter",
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(100, 20),
                Size = new System.Drawing.Size(250, 30)
            };

            // Full Name
            lblFullName = new Label()
            {
                Text = "Full Name:",
                Location = new System.Drawing.Point(50, 70),
                Size = new System.Drawing.Size(100, 20)
            };
            txtFullName = new TextBox()
            {
                Location = new System.Drawing.Point(180, 70),
                Size = new System.Drawing.Size(200, 25)
            };

            // Username
            lblUsername = new Label()
            {
                Text = "Username:",
                Location = new System.Drawing.Point(50, 110),
                Size = new System.Drawing.Size(100, 20)
            };
            txtUsername = new TextBox()
            {
                Location = new System.Drawing.Point(180, 110),
                Size = new System.Drawing.Size(200, 25)
            };

            // Password
            lblPassword = new Label()
            {
                Text = "Password:",
                Location = new System.Drawing.Point(50, 150),
                Size = new System.Drawing.Size(100, 20)
            };
            txtPassword = new TextBox()
            {
                Location = new System.Drawing.Point(180, 150),
                Size = new System.Drawing.Size(200, 25),
                PasswordChar = '*'
            };

            // Confirm Password
            lblConfirmPassword = new Label()
            {
                Text = "Confirm Password:",
                Location = new System.Drawing.Point(50, 190),
                Size = new System.Drawing.Size(120, 20)
            };
            txtConfirmPassword = new TextBox()
            {
                Location = new System.Drawing.Point(180, 190),
                Size = new System.Drawing.Size(200, 25),
                PasswordChar = '*'
            };

            // Email
            lblEmail = new Label()
            {
                Text = "Email:",
                Location = new System.Drawing.Point(50, 230),
                Size = new System.Drawing.Size(100, 20)
            };
            txtEmail = new TextBox()
            {
                Location = new System.Drawing.Point(180, 230),
                Size = new System.Drawing.Size(200, 25)
            };

            // Phone
            lblPhone = new Label()
            {
                Text = "Phone Number:",
                Location = new System.Drawing.Point(50, 270),
                Size = new System.Drawing.Size(100, 20)
            };
            txtPhone = new TextBox()
            {
                Location = new System.Drawing.Point(180, 270),
                Size = new System.Drawing.Size(200, 25)
            };

            // Register Button
            btnRegister = new Button()
            {
                Text = "Register",
                Location = new System.Drawing.Point(120, 350),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White
            };
            btnRegister.Click += BtnRegister_Click;

            // Cancel Button
            btnCancel = new Button()
            {
                Text = "Cancel",
                Location = new System.Drawing.Point(240, 350),
                Size = new System.Drawing.Size(100, 35)
            };
            btnCancel.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblTitle, lblFullName, txtFullName, lblUsername, txtUsername,
                lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword,
                lblEmail, txtEmail, lblPhone, txtPhone, btnRegister, btnCancel
            });
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please fill in all required fields (Name, Username, Password)!",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtPassword.Text.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long!",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Register voter
                bool success = DatabaseHelper.RegisterVoter(
                    txtFullName.Text.Trim(),
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim()
                );

                if (success)
                {
                    MessageBox.Show("Registration successful! You can now login.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username already exists! Please choose a different username.",
                        "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Registration Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

