namespace StoreX_Assignment
{
    partial class CreateAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCreateUsername = new TextBox();
            txtCreatePassword = new TextBox();
            txtCreateRePassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnConfirmAcc = new Button();
            btnExitCreateAcc = new Button();
            SuspendLayout();
            // 
            // txtCreateUsername
            // 
            txtCreateUsername.Location = new Point(178, 41);
            txtCreateUsername.Margin = new Padding(3, 4, 3, 4);
            txtCreateUsername.Name = "txtCreateUsername";
            txtCreateUsername.Size = new Size(195, 27);
            txtCreateUsername.TabIndex = 0;
            // 
            // txtCreatePassword
            // 
            txtCreatePassword.Location = new Point(178, 104);
            txtCreatePassword.Margin = new Padding(3, 4, 3, 4);
            txtCreatePassword.Name = "txtCreatePassword";
            txtCreatePassword.Size = new Size(195, 27);
            txtCreatePassword.TabIndex = 1;
            txtCreatePassword.UseSystemPasswordChar = true;
            // 
            // txtCreateRePassword
            // 
            txtCreateRePassword.Location = new Point(178, 172);
            txtCreateRePassword.Margin = new Padding(3, 4, 3, 4);
            txtCreateRePassword.Name = "txtCreateRePassword";
            txtCreateRePassword.Size = new Size(195, 27);
            txtCreateRePassword.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 45);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 3;
            label1.Text = "Enter username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 108);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 4;
            label2.Text = "Enter password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 172);
            label3.Name = "label3";
            label3.Size = new Size(136, 20);
            label3.TabIndex = 5;
            label3.Text = "Re-enter password:";
            // 
            // btnConfirmAcc
            // 
            btnConfirmAcc.Location = new Point(478, 53);
            btnConfirmAcc.Margin = new Padding(3, 4, 3, 4);
            btnConfirmAcc.Name = "btnConfirmAcc";
            btnConfirmAcc.Size = new Size(129, 59);
            btnConfirmAcc.TabIndex = 6;
            btnConfirmAcc.Text = "Confirm";
            btnConfirmAcc.UseVisualStyleBackColor = true;
            btnConfirmAcc.Click += btnConfirmAcc_Click;
            // 
            // btnExitCreateAcc
            // 
            btnExitCreateAcc.Location = new Point(478, 136);
            btnExitCreateAcc.Margin = new Padding(3, 4, 3, 4);
            btnExitCreateAcc.Name = "btnExitCreateAcc";
            btnExitCreateAcc.Size = new Size(129, 59);
            btnExitCreateAcc.TabIndex = 7;
            btnExitCreateAcc.Text = "Exit";
            btnExitCreateAcc.UseVisualStyleBackColor = true;
            btnExitCreateAcc.Click += btnExitCreateAcc_Click;
            // 
            // CreateAccount
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 239);
            Controls.Add(btnExitCreateAcc);
            Controls.Add(btnConfirmAcc);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCreateRePassword);
            Controls.Add(txtCreatePassword);
            Controls.Add(txtCreateUsername);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CreateAccount";
            Text = "CreateAccount";
            Load += CreateAccount_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCreateUsername;
        private TextBox txtCreatePassword;
        private TextBox txtCreateRePassword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnConfirmAcc;
        private Button btnExitCreateAcc;
    }
}