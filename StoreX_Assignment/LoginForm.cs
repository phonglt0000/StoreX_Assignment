using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static StoreX_Assignment.CreateAccount;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace StoreX_Assignment
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            txtPassword.Text = "abc321";
            txtUserName.Text = "phong";

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            checkLogin();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {

        }

        private void checkLogin()
        {
            String UserName = txtUserName.Text.Trim();

            String Password =
                PasswordHelper.HashPassword(
                    txtPassword.Text.Trim());

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"
        SELECT s.Role_ID
        FROM UserAccounts ua
        JOIN Staff s
            ON ua.Account_ID = s.Account_ID
        WHERE ua.Account_Username = @u
        AND ua.Account_Password = @p";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", UserName);
                cmd.Parameters.AddWithValue("@p", Password);
                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                if (result != null)
                {
                    int roleID = Convert.ToInt32(result);
                    MessageBox.Show("Login successful!");
                    txtPassword.Text = "";
                    txtUserName.Text = "";
                    this.Hide();
                    MainMenu main = new MainMenu(roleID);
                    main.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username or password.");
                }
            }
        }
    }
}
