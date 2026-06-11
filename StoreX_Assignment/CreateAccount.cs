using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace StoreX_Assignment
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {

        }
        public class PasswordHelper
        {
            public static string HashPassword(string password)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] bytes = sha.ComputeHash(
                        Encoding.UTF8.GetBytes(password));

                    StringBuilder sb = new StringBuilder();

                    foreach (byte b in bytes)
                    {
                        sb.Append(b.ToString("x2"));
                    }

                    return sb.ToString();
                }
            }
        }

        private void btnConfirmAcc_Click(object sender, EventArgs e)
        {
            string name = txtCreateUsername.Text;
            string pass = txtCreatePassword.Text;
            string repass = txtCreatePassword.Text;
            if (name == "")
            {
                MessageBox.Show("Username cannot be empty.");
                return;
            }
            if (pass == "")
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }
            if (pass != repass)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string checkQuery = @"select count(*) from UserAccounts WHERE Account_Username = @username";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@username", name);
                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show(
                        "Username already exists.");
                    return;
                }

                string hashedPassword = PasswordHelper.HashPassword(pass);
                string insertQuery = @"insert into UserAccounts (Account_Username, Account_Password) values (@username,@password )";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);

                insertCmd.Parameters.AddWithValue("@username", name);
                insertCmd.Parameters.AddWithValue("@password", hashedPassword);
                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully.");
                txtCreateRePassword.Clear();
                txtCreatePassword.Clear();
                txtCreateUsername.Clear();
            }
        }

        private void btnExitCreateAcc_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
