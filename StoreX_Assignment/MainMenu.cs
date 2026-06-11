using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace StoreX_Assignment
{
    public partial class MainMenu : Form
    {
        private int roleID;
        string connStr = "Server=YOUR_SERVER;Database=StoreX_Assignment;Trusted_Connection=True;";
        public MainMenu(int roleID)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.roleID = roleID;
            lblID.Text = roleID.ToString();
            LoadCategory();
            LoadProduct();
            LoadCustomer();
            LoadInvoice();
            LoadStaff();
            LoadInvoiceProduct();
            LoadRoles();
            LoadYear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FormLoading();
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void customerManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Update_Product();
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Staff_Add();
        }



        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage tab = tabControl1.TabPages[e.Index];

            Color bgColor;
            Color textColor = Color.White;

            if (e.Index == tabControl1.SelectedIndex)
            {
                bgColor = Color.Blue;
            }
            else
            {
                bgColor = Color.Gray;
            }

            e.Graphics.FillRectangle(new SolidBrush(bgColor), e.Bounds);

            TextRenderer.DrawText(
                e.Graphics,
                tab.Text,
                this.Font,
                e.Bounds,
                textColor
            );
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void btnload_Click(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void btnProduct_Clear_Click(object sender, EventArgs e)
        {
            ClearProduct();
            LoadCategory();
            LoadProduct();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProduct_Find_Click(object sender, EventArgs e)
        {
            FindProduct();
        }

        private void chart1_Click_1(object sender, EventArgs e)
        {

        }
        private void txtCheck_Click(object sender, EventArgs e)
        {
            //LoaddataReu();
        }

        private void LoaddataReu()
        {
            //    int year;

            //    if (!int.TryParse(txtYear.Text.Trim(), out year))
            //    {
            //        MessageBox.Show("Please enter a specific year");
            //        return;
            //    }

            //    using (SqlConnection conn = DatabaseHelper.GetConnection())
            //    {
            //        string query = @"
            //SELECT
            //    s.Staff_ID as [Staff ID],s.Staff_Name AS [Staff Name],
            //    COUNT(i.Invoice_ID) AS [Total Invoices],
            //    SUM(i.TotalAmount) AS [Total Revenue]
            //FROM Invoice i
            //INNER JOIN Staff s
            //    ON i.Staff_ID = s.Staff_ID
            //WHERE YEAR(i.Invoice_Date) = @year
            //GROUP BY s.Staff_Name, s.Staff_ID
            //ORDER BY [Total Revenue] DESC";

            //        SqlCommand cmd = new SqlCommand(query, conn);
            //        cmd.Parameters.AddWithValue("@year", year);

            //        SqlDataAdapter da = new SqlDataAdapter(cmd);

            //        DataTable dt = new DataTable();

            //        da.Fill(dt);

            //        dgvStatistic.DataSource = dt;
            //    }
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            TestingConnected();
        }
        private void btnProduct_Add_Click(object sender, EventArgs e)
        {
            Product_Add();
            LoadProduct();
        }
        private void btnProduct_Delete_Click(object sender, EventArgs e)
        {
            Product_Delete();
        }

        private void btnCustomer_Find_Click(object sender, EventArgs e)
        {
            FindCustomer();
        }

        private void btnCreateAcc_Click(object sender, EventArgs e)
        {
            CreateAccount main = new CreateAccount();
            main.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCustomer_Add_Click(object sender, EventArgs e)
        {
            Customer_Add();
        }

        private void btnCustomer_Delete_Click(object sender, EventArgs e)
        {
            Customer_Delete();
        }

        private void btnCustomer_Update_Click(object sender, EventArgs e)
        {
            Customer_Update();
        }

        private void btnCustomer_Clear_Click(object sender, EventArgs e)
        {
            Customer_Clear();
        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInvoice_Create_Click(object sender, EventArgs e)
        {
            Invoice_Add();
        }

        private void cboInvoice_Product_SelectedIndexChanged(object sender, EventArgs e)
        {
            Invoice_cbo();
        }
        private void btnInvoice_Find_Click(object sender, EventArgs e)
        {
            Invoice_Find();
        }

        private void txtInvoice_CusName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInvoice_Update_Click(object sender, EventArgs e)
        {
            Invoice_Update();
        }

        private void dgvInvoice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInvoice.Rows[e.RowIndex];

                txtInvoice_ID.Text = row.Cells["Invoice_ID"].Value.ToString();
                txtInvoice_StaffID.Text = row.Cells["Staff_ID"].Value.ToString();
                //txtInvoice_StaffName.Text = row.Cells["Staff_Name"].Value.ToString();

                txtInvoice_CustomerID.Text = row.Cells["Customer_ID"].Value.ToString();
                //txtInvoice_CusName.Text = row.Cells["Customer_Name"].Value.ToString();

                cboInvoice_Product.SelectedValue = Convert.ToInt32(row.Cells["Product_ID"].Value);
                txtInvoice_ProductPrice.Text = row.Cells["InvoiceD_UnitPrice"].Value.ToString();
                txtInvoice_quantity.Text = row.Cells["InvoiceD_Quantity"].Value.ToString();

                txtInvoice_Total.Text = row.Cells["TotalAmount"].Value.ToString();
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    int staffId = int.Parse(row.Cells["Staff_ID"].Value.ToString());
                    int cusId = int.Parse(row.Cells["Customer_ID"].Value.ToString());

                    string query =
                    @"select (select Staff_Name from Staff where Staff_ID = @staffID) as Staff_Name, (select Customer_Name from Customer where Customer_ID = @cusID) as Customer_Name";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@staffID", staffId);
                    cmd.Parameters.AddWithValue("@cusID", cusId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtInvoice_StaffName.Text = reader["Staff_Name"].ToString();
                        txtInvoice_CusName.Text = reader["Customer_Name"].ToString();
                    }
                }
            }
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                txtCustomer_ID.Text = row.Cells["Customer_ID"].Value.ToString();
                txtCustomer_Name.Text = row.Cells["Customer_Name"].Value.ToString();
                txtCustomer_Phone.Text = row.Cells["Customer_Phone"].Value.ToString();
                txtCustomer_Address.Text = row.Cells["Customer_Address"].Value.ToString();
                txtCustomer_AccountID.Text = row.Cells["Account_ID"].Value.ToString();

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    int accID = int.Parse(row.Cells["Account_ID"].Value.ToString());

                    string query = "select Account_UserName from UserAccounts where Account_ID = @accID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@accID", accID);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtCustomer_AccountName.Text = reader["Account_Username"].ToString();
                    }
                }
            }
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

                txtProductID.Text = row.Cells["Product_ID"].Value.ToString();
                txtProductName.Text = row.Cells["ProducT_Name"].Value.ToString();
                txtProduct_Price.Text = row.Cells["Product_Price"].Value.ToString();
                txtProduct_Quantity.Text = row.Cells["Product_Quantity"].Value.ToString();

                txtCategory.Text = row.Cells["Category_ID"].Value.ToString();

                cboCategory.SelectedValue = Convert.ToInt32(row.Cells["Category_ID"].Value);

            }
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnStaff_Find_Click(object sender, EventArgs e)
        {
            Staff_Find();
        }

        private void btnStaff_Delete_Click(object sender, EventArgs e)
        {
            Staff_Delete();
        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void btnStaff_Update_Click(object sender, EventArgs e)
        {
            Staff_Update();
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStaff.Rows[e.RowIndex];

                txtStaff_ID.Text = row.Cells["Staff_ID"].Value.ToString();
                txtStaff_Name.Text = row.Cells["Staff_Name"].Value.ToString();

                cboStaff_Roles.SelectedValue = Convert.ToInt32(row.Cells["Role_ID"].Value);
                txtStaff_UserName.Text = row.Cells["Account_UserName"].Value.ToString();

                txtStaff_Pass.Text = row.Cells["Account_Password"].Value.ToString();


                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    int staffID = int.Parse(row.Cells["Staff_ID"].Value.ToString());

                    string query = "select ua.Account_ID from Staff s inner join UserAccounts ua on s.Account_ID = ua.Account_ID where s.Staff_ID = @staffID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@staffID", staffID);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtStaff_AccountID.Text = reader["Account_ID"].ToString();
                    }
                }

            }
        }

        private void dgvStaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnStaff_Clear_Click(object sender, EventArgs e)
        {
            Staff_Clear();
        }
        private void btnInvoice_Clear_Click(object sender, EventArgs e)
        {
            Invoice_Clear();

        }

        private void cboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
        SELECT
            s.Staff_ID as [Staff ID],s.Staff_Name AS [Staff Name],
            COUNT(i.Invoice_ID) AS [Total Invoices],
            SUM(i.TotalAmount) AS [Total Revenue]
        FROM Invoice i
        INNER JOIN Staff s
            ON i.Staff_ID = s.Staff_ID
        WHERE YEAR(i.Invoice_Date) = @year
        GROUP BY s.Staff_Name, s.Staff_ID
        ORDER BY [Total Revenue] DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                //cmd.Parameters.AddWithValue("@year", cboYear.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@year", cboYear.SelectedValue);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvStatistic.DataSource = dt;
            }
        }

        private void FormLoading()
        {
            if (roleID == 1)
            {
                tabControl1.TabPages.Remove(tabPage4);
                tabControl1.TabPages.Remove(tabPage5);
                btnCreateAcc.Visible = false;
            }
        }


        private void Update_Product()
        {
            if (txtProductName.Text == "")
            {
                MessageBox.Show("Please enter the product name");
                return;
            }
            if (txtProduct_Price.Text == "")
            {
                MessageBox.Show("Please enter the product price");
                return;
            }
            else if (Double.Parse(txtProduct_Price.Text) <= 0)
            {
                MessageBox.Show("Product price must be greater than 0");
                return;
            }
            if (!int.TryParse(txtProductID.Text.Trim(), out int ProductID))
            {
                MessageBox.Show("Something went wrong");
                return;
            }
            else
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"update Product set Product_Name = @name, Product_Price = @price, Product_Quantity = @qty, Category_ID = @catID where Product_ID = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", txtProductID.Text);
                    cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@price", txtProduct_Price.Text);
                    cmd.Parameters.AddWithValue("@qty", txtProduct_Quantity.Text);
                    cmd.Parameters.AddWithValue("@catID", cboCategory.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Update successful");
                }
            }
            LoadProduct();
        }


        private void Staff_Add()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string checkQuery = @" SELECT COUNT(*) FROM( SELECT Account_ID FROM Staff UNION SELECT Account_ID FROM Customer) AS Users WHERE Account_ID = @AccID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@AccID", txtStaff_AccountID.Text);
                int count = (int)checkCmd.ExecuteScalar();

                string existQuery = @"select count(*) from UserAccounts where Account_ID = @AccID";
                SqlCommand existCmd = new SqlCommand(existQuery, conn);
                existCmd.Parameters.AddWithValue("@AccID", txtStaff_AccountID.Text);
                int existCount = (int)existCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This Account ID is already used");
                    return;
                }

                if (existCount == 0)
                {
                    MessageBox.Show("Account ID does not exist");
                    return;
                }
                else
                {
                    string query = @"insert into Staff values(@name, (select Role_name from Roles where Role_ID = @roleid), @roleid, @acountID)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@name", txtStaff_Name.Text);
                    cmd.Parameters.AddWithValue("@roleid", cboStaff_Roles.SelectedValue);
                    cmd.Parameters.AddWithValue("@acountID", txtStaff_AccountID.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Adding successful");
                    LoadStaff();
                }
            }
        }

        private void LoadProduct()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Product";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProduct.DataSource = dt;
            }
        }

        private void LoadCustomer()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "select c.Customer_ID,c.Customer_Name,c.Customer_Phone,c.Customer_Address,c.Account_ID, u.Account_Username from customer c inner join UserAccounts u on c.Account_ID = u.Account_ID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCustomer.DataSource = dt;
            }
        }

        private void LoadInvoice()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "select i.Invoice_ID, Invoice_Date, Staff_ID, Customer_ID, Product_ID, InvoiceD_Quantity, InvoiceD_Unitprice, TotalAmount from Invoice i inner join InvoiceDetail iD on i.Invoice_ID = iD.Invoice_ID\r\n";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvInvoice.DataSource = dt;
            }
        }
        private void LoadStaff()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"select Staff_Id, Staff_Name, r.Role_ID, r.Role_Name, ua.Account_Username, ua.Account_Password from Staff s 
                                inner join UserAccounts ua on s.Account_ID = ua.Account_ID
                                inner join Roles r on s.Role_ID = r.Role_ID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvStaff.DataSource = dt;
            }
        }


        private void FindProduct()
        {
            String ProductID = txtProduct_Find.Text.Trim();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query =
"select Product_ID, Product_Name, Product_Price, Product_Quantity, Category_ID from Product a where a.Product_ID = @u";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", ProductID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtProductID.Text = reader["Product_ID"].ToString();
                    txtProductName.Text = reader["Product_Name"].ToString();
                    txtProduct_Price.Text = reader["Product_Price"].ToString();
                    txtProduct_Quantity.Text = reader["Product_Quantity"].ToString();
                    txtCategory.Text = reader["Category_ID"].ToString();
                    cboCategory.SelectedValue = Convert.ToInt32(reader["Category_ID"]);
                }
                else
                {
                    MessageBox.Show("Not found");

                    txtProductName.Clear();
                    txtProduct_Price.Clear();
                    txtProduct_Quantity.Clear();
                    txtCategory.Clear();
                    cboCategory.SelectedIndex = -1;
                }
            }
        }

        private void FindCustomer()
        {
            String CustomerID = txtCustomer_Find.Text.Trim();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query =
"select c.Customer_ID,c.Customer_Name,c.Customer_Phone,c.Customer_Address,c.Account_ID, u.Account_Username from customer c inner join UserAccounts u on c.Account_ID = u.Account_ID where c.Customer_ID = @Uid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Uid", CustomerID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtCustomer_Name.Text = reader["Customer_Name"].ToString();
                    txtCustomer_Phone.Text = reader["Customer_Phone"].ToString();
                    txtCustomer_Address.Text = reader["Customer_Address"].ToString();
                    txtCustomer_ID.Text = reader["Customer_ID"].ToString();
                    txtCustomer_AccountID.Text = reader["Account_ID"].ToString();
                    txtCustomer_AccountName.Text = reader["Account_Username"].ToString();
                }
                else
                {
                    MessageBox.Show("Not found");
                    txtCustomer_Name.Clear();
                    txtCustomer_Phone.Clear();
                    txtCustomer_Address.Clear();
                    txtCustomer_ID.Clear();
                    txtCustomer_AccountID.Clear();
                    txtCustomer_AccountName.Clear();
                }
            }
        }

        private void ClearProduct()
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            txtProduct_Price.Text = "";
            txtProduct_Quantity.Text = "";
            txtCategory.Text = "";
        }

        private void LoadChart()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"
        SELECT
            YEAR(Invoice_Date) AS SaleYear,
            SUM(TotalAmount) AS Revenue
        FROM Invoice
        GROUP BY YEAR(Invoice_Date)
        ORDER BY SaleYear";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                chart1.Series.Clear();

                Series series = new Series("Revenue");
                series.ChartType = SeriesChartType.Column;

                chart1.Series.Add(series);

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY(
                        row["SaleYear"],
                        row["Revenue"]
                    );
                }
            }
        }

        private void LoadRevenue()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Product";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProduct.DataSource = dt;
            }
        }
        private void TestingConnected()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    MessageBox.Show(
                        "Connect successed!",
                        "Database",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Connect failed\n\n" + ex.Message,
                    "Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Product_Add()
        {
            if (txtProductName.Text == "")
            {
                MessageBox.Show("Please enter the product name");
                return;
            }
            if (txtProduct_Quantity.Text == "")
            {
                MessageBox.Show("Please enter the product quantity");
                return;
            }
            if (txtProduct_Price.Text == "")
            {
                MessageBox.Show("Please enter the product price");
                return;
            }
            else if (Double.Parse(txtProduct_Price.Text) <= 0)
            {
                MessageBox.Show("Product price must be greater than 0");
                return;
            }
            else
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"
        INSERT INTO Product
        (Product_Name, Product_Price, Product_Quantity, Category_ID)
        VALUES
        (@name, @price, @qty, @catID)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@price", txtProduct_Price.Text);
                    cmd.Parameters.AddWithValue("@qty", txtProduct_Quantity.Text);
                    cmd.Parameters.AddWithValue("@catID", cboCategory.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Adding successful");
                }
            }
            LoadCategory();
        }

        private void LoadCategory()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT Category_ID, Category_Name FROM Category";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboCategory.DataSource = dt;
                cboCategory.DisplayMember = "Category_Name";
                cboCategory.ValueMember = "Category_ID";
            }
        }

        private void LoadYear()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "select distinct year(i.Invoice_Date) as 'Year' from Invoice i inner join Staff s on i.Staff_ID = s.Staff_ID group by i.Invoice_Date";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboYear.DataSource = dt;
                cboYear.DisplayMember = "Year";
                cboYear.ValueMember = "Year";
            }
        }

        private void LoadRoles()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "select Role_ID, Role_Name from Roles";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboStaff_Roles.DataSource = dt;
                cboStaff_Roles.DisplayMember = "Role_Name";
                cboStaff_Roles.ValueMember = "Role_ID";
            }
        }

        private void LoadInvoiceProduct()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "select Product_ID, Product_Name FROM Product";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboInvoice_Product.DataSource = dt;
                cboInvoice_Product.DisplayMember = "Product_Name";
                cboInvoice_Product.ValueMember = "Product_ID";
            }
        }

        private void Product_Delete()
        {
            if (!int.TryParse(txtProductID.Text.Trim(), out int ProductID))
            {
                MessageBox.Show("Something went wrong");
                return;
            }

            DialogResult result = MessageBox.Show(
               "Do you want to delete this?",
               "Confirm Delete",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
           );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"delete from Product where Product_ID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ID", ProductID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Delete success");
                LoadProduct();
            }
        }

        private void Customer_Add()
        {
            if (txtCustomer_Name.Text == "" || txtCustomer_Phone.Text == "" || txtCustomer_Address.Text == "" || txtCustomer_AccountID.Text == "")
            {
                MessageBox.Show("Please enter all the text fields");
                return;
            }
            int num = int.Parse(txtCustomer_Phone.Text);
            if (txtCustomer_Phone.Text.Length > 9)
            {
                MessageBox.Show("Phone number cannot have more than 9 numbers");
                return;
            }
            if (txtCustomer_Phone.Text.Length < 0)
            {
                MessageBox.Show("Please enter the phone number again");
                return;
            }
            else
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string checkQuery = @" SELECT COUNT(*) FROM( SELECT Account_ID FROM Staff UNION SELECT Account_ID FROM Customer) AS Users WHERE Account_ID = @AccID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@AccID", txtCustomer_AccountID.Text);
                    int count = (int)checkCmd.ExecuteScalar();

                    string existQuery = @"select count(*) from UserAccounts where Account_ID = @AccID";
                    SqlCommand existCmd = new SqlCommand(existQuery, conn);
                    existCmd.Parameters.AddWithValue("@AccID", txtCustomer_AccountID.Text);
                    int existCount = (int)existCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("This Account ID is already used");
                        return;
                    }

                    if (existCount == 0)
                    {
                        MessageBox.Show("Account ID does not exist");
                        return;
                    }
                    else
                    {
                        string query = @"
                        insert into Customer values(@name, @phone, @address, @AccID)";

                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@name", txtCustomer_Name.Text);
                        cmd.Parameters.AddWithValue("@phone", txtCustomer_Phone.Text);
                        cmd.Parameters.AddWithValue("@address", txtCustomer_Address.Text);
                        cmd.Parameters.AddWithValue("@AccID", txtCustomer_AccountID.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Adding successful");
                    }
                }
            }
            LoadCustomer();
        }

        private void Customer_Delete()
        {
            if (!int.TryParse(txtCustomer_ID.Text.Trim(), out int CustomerID))
            {
                MessageBox.Show("Something went wrong");
                return;
            }

            DialogResult result = MessageBox.Show(
               "Do you want to delete this?",
               "Confirm Delete",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"delete from Customer where Customer_ID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ID", CustomerID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Delete success");
                LoadCustomer();
            }
        }

        private void Customer_Update()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string checkQuery = @" SELECT COUNT(*) FROM( SELECT Account_ID FROM Staff UNION SELECT Account_ID FROM Customer) AS Users WHERE Account_ID = @AccID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@AccID", txtCustomer_AccountID.Text);
                int count = (int)checkCmd.ExecuteScalar();

                string existQuery = @"select count(*) from UserAccounts where Account_ID = @AccID";
                SqlCommand existCmd = new SqlCommand(existQuery, conn);
                existCmd.Parameters.AddWithValue("@AccID", txtCustomer_AccountID.Text);
                int existCount = (int)existCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This Account ID is already used");
                    return;
                }

                if (existCount == 0)
                {
                    MessageBox.Show("Account ID does not exist");
                    return;
                }
                else
                {

                    string query = @"update Customer set Customer_Name = @name, Customer_Address = @add, Customer_Phone = @phone, Account_ID = @acc where Customer_ID = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@add", txtCustomer_Address.Text);
                    cmd.Parameters.AddWithValue("@name", txtCustomer_Name.Text);
                    cmd.Parameters.AddWithValue("@phone", txtCustomer_Phone.Text);
                    cmd.Parameters.AddWithValue("@acc", txtCustomer_AccountID.Text);
                    cmd.Parameters.AddWithValue("@id", txtCustomer_ID.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Update successful");
                    LoadCustomer();

                }
            }
        }

        private void Customer_Clear()
        {
            txtCustomer_ID.Clear();
            txtCustomer_Name.Clear();
            txtCustomer_AccountID.Clear();
            txtCustomer_AccountName.Clear();
            txtCustomer_Address.Clear();
            txtCustomer_Phone.Clear();
        }


        private void Invoice_Add()
        {
            if (txtInvoice_CustomerID.Text == "" || txtInvoice_StaffID.Text == "" || txtInvoice_quantity.Text == "")
            {
                MessageBox.Show("Please enter all required fields");
                return;
            }
            if (int.Parse(txtInvoice_quantity.Text) <= 0)
            {
                MessageBox.Show("The quantity have to larger than 0");
                return;
            }

            int customerID = int.Parse(txtInvoice_CustomerID.Text);
            int staffID = int.Parse(txtInvoice_StaffID.Text);
            int productID = Convert.ToInt32(cboInvoice_Product.SelectedValue);
            int quantity = int.Parse(txtInvoice_quantity.Text);
            decimal unitPrice = decimal.Parse(txtInvoice_ProductPrice.Text);
            decimal totalAmount = quantity * unitPrice;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string invoiceQuery = @"
            INSERT INTO Invoice
            VALUES (@date, @total, @cusID, @staffID);
            SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdInvoice = new SqlCommand(invoiceQuery, conn, tran);
                    cmdInvoice.Parameters.AddWithValue("@date", DateTime.Now);
                    cmdInvoice.Parameters.AddWithValue("@total", totalAmount);
                    cmdInvoice.Parameters.AddWithValue("@cusID", customerID);
                    cmdInvoice.Parameters.AddWithValue("@staffID", staffID);

                    int invoiceID = Convert.ToInt32(cmdInvoice.ExecuteScalar());

                    string detailQuery = @"
            INSERT INTO InvoiceDetail
            VALUES (@invoiceID, @productID, @quantity, @unitPrice)";

                    SqlCommand cmdDetail = new SqlCommand(detailQuery, conn, tran);
                    cmdDetail.Parameters.AddWithValue("@invoiceID", invoiceID);
                    cmdDetail.Parameters.AddWithValue("@productID", productID);
                    cmdDetail.Parameters.AddWithValue("@quantity", quantity);
                    cmdDetail.Parameters.AddWithValue("@unitPrice", unitPrice);
                    cmdDetail.ExecuteNonQuery();

                    string updateQuery = @"
            UPDATE Product
            SET Product_Quantity = Product_Quantity - @quantity
            WHERE Product_ID = @productID";

                    SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@quantity", quantity);
                    cmdUpdate.Parameters.AddWithValue("@productID", productID);
                    cmdUpdate.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Invoice created successfully.");
                    LoadInvoice();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Invoice_cbo()
        {
            if (cboInvoice_Product.SelectedValue == null)
                return;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT Product_Price FROM Product WHERE Product_ID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", cboInvoice_Product.SelectedValue);

                conn.Open();

                object price = cmd.ExecuteScalar();

                if (price != null)
                    txtInvoice_ProductPrice.Text = price.ToString();
            }
        }

        private void Invoice_Find()
        {
            String InvoiceID = txtInvoice_Find.Text.Trim();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query =
                    @"select c.Invoice_ID, c.Staff_ID, s.Staff_Name, c.Customer_ID, cu.Customer_Name, p.Product_ID, p.Product_Price, id.InvoiceD_Quantity, c.TotalAmount
                    from Invoice c inner join InvoiceDetail id on c.Invoice_ID = id.Invoice_ID 
                    inner join Product p on p.Product_ID = id.Product_ID 
                    inner join Staff s on s.Staff_ID = c.Staff_ID
                    inner join Customer cu on cu.Customer_ID = c.Customer_ID
                    where c.Invoice_ID = @u";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", InvoiceID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtInvoice_ID.Text = reader["Invoice_ID"].ToString();
                    txtInvoice_StaffID.Text = reader["Staff_ID"].ToString();
                    txtInvoice_StaffName.Text = reader["Staff_Name"].ToString();

                    txtInvoice_CustomerID.Text = reader["Customer_ID"].ToString();
                    txtInvoice_CusName.Text = reader["Customer_Name"].ToString();
                    cboInvoice_Product.SelectedValue = Convert.ToInt32(reader["Product_ID"]);

                    txtInvoice_ProductPrice.Text = reader["Product_Price"].ToString();
                    txtInvoice_quantity.Text = reader["InvoiceD_Quantity"].ToString();
                    txtInvoice_Total.Text = reader["TotalAmount"].ToString();
                }
                else
                {
                    MessageBox.Show("Not found");

                    txtInvoice_ID.Clear();
                    txtInvoice_StaffID.Clear();
                    txtInvoice_StaffName.Clear();

                    txtInvoice_CustomerID.Clear();
                    txtInvoice_CusName.Clear();

                    txtInvoice_ProductPrice.Clear();
                    txtInvoice_quantity.Clear();
                    txtInvoice_Total.Clear();
                    cboInvoice_Product.SelectedIndex = -1;
                }
            }
        }

        private void Invoice_Update()
        {
            int customerID = int.Parse(txtInvoice_CustomerID.Text);
            int staffID = int.Parse(txtInvoice_StaffID.Text);
            int productID = Convert.ToInt32(cboInvoice_Product.SelectedValue);
            int quantity = int.Parse(txtInvoice_quantity.Text);
            decimal unitPrice = decimal.Parse(txtInvoice_ProductPrice.Text);
            decimal totalAmount = quantity * unitPrice;
            int invoiceID = int.Parse(txtInvoice_ID.Text);
            int oldQuantity = 0;
            int newQuantity = int.Parse(txtInvoice_quantity.Text);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    string getOldQty =
                    @"SELECT InvoiceD_Quantity FROM InvoiceDetail WHERE Invoice_ID = @invoiceID";
                    SqlCommand cmdOld = new SqlCommand(getOldQty, conn, tran);
                    cmdOld.Parameters.AddWithValue("@invoiceID", invoiceID);
                    oldQuantity = Convert.ToInt32(cmdOld.ExecuteScalar());

                    string invoiceQuery = @"
            update Invoice set Invoice_Date = @date, TotalAmount = @total, Customer_ID = @cusID, Staff_ID = @staffID where Invoice_ID = @invoiceID";

                    SqlCommand cmdInvoice = new SqlCommand(invoiceQuery, conn, tran);
                    cmdInvoice.Parameters.AddWithValue("@date", DateTime.Now);
                    cmdInvoice.Parameters.AddWithValue("@total", totalAmount);
                    cmdInvoice.Parameters.AddWithValue("@cusID", customerID);
                    cmdInvoice.Parameters.AddWithValue("@staffID", staffID);
                    cmdInvoice.Parameters.AddWithValue("@invoiceID", invoiceID);
                    cmdInvoice.ExecuteNonQuery();

                    string detailQuery = @"
            update InvoiceDetail set Invoice_ID = @invoiceID, Product_ID = @productID, InvoiceD_Quantity = @quantity, InvoiceD_UnitPrice = @unitprice where Invoice_ID = @invoiceID2";

                    SqlCommand cmdDetail = new SqlCommand(detailQuery, conn, tran);
                    cmdDetail.Parameters.AddWithValue("@invoiceID", invoiceID);
                    cmdDetail.Parameters.AddWithValue("@productID", productID);
                    cmdDetail.Parameters.AddWithValue("@quantity", quantity);
                    cmdDetail.Parameters.AddWithValue("@unitprice", unitPrice);
                    cmdDetail.Parameters.AddWithValue("@invoiceID2", invoiceID);
                    cmdDetail.ExecuteNonQuery();

                    if (newQuantity > oldQuantity)
                    {
                        int minusQuantity = newQuantity - oldQuantity;
                        string updateQuery =
                         @"UPDATE Product
                        SET Product_Quantity = Product_Quantity - @minusQuantity
                        WHERE Product_ID = @productID";

                        SqlCommand cmdUpdate =
                            new SqlCommand(updateQuery, conn, tran);

                        cmdUpdate.Parameters.AddWithValue("@minusQuantity", minusQuantity);
                        cmdUpdate.Parameters.AddWithValue("@productID", productID);

                        cmdUpdate.ExecuteNonQuery();
                    }
                    if (newQuantity < oldQuantity)
                    {
                        int plusquantity = oldQuantity - newQuantity;
                        string updateQuery =
                         @"UPDATE Product
                        SET Product_Quantity = Product_Quantity + @plusquantity
                        WHERE Product_ID = @productID";

                        SqlCommand cmdUpdate =
                            new SqlCommand(updateQuery, conn, tran);

                        cmdUpdate.Parameters.AddWithValue("@plusquantity", plusquantity);
                        cmdUpdate.Parameters.AddWithValue("@productID", productID);
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        string updateQuery =
                         @"UPDATE Product
                        SET Product_Quantity = Product_Quantity
                        WHERE Product_ID = @productID";

                        SqlCommand cmdUpdate =
                            new SqlCommand(updateQuery, conn, tran);
                        cmdUpdate.Parameters.AddWithValue("@productID", productID);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Invoice update successfully.");
                    LoadInvoice();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }


        private void Staff_Find()
        {
            String staffID = txtStaff_Find.Text.Trim();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"select s.Staff_ID, s.Staff_Name, r.Role_ID, ua.Account_ID, ua.Account_Username, ua.Account_Password from Staff s 
                                inner join Roles r on s.Role_ID = r.Role_ID
                                inner join UserAccounts ua on s.Account_ID = ua.Account_ID
                                where s.Staff_ID = @staffid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@staffid", staffID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtStaff_ID.Text = reader["Staff_ID"].ToString();
                    txtStaff_Name.Text = reader["Staff_Name"].ToString();

                    cboStaff_Roles.SelectedValue = Convert.ToInt32(reader["Role_ID"]);
                    txtStaff_AccountID.Text = reader["Account_ID"].ToString();

                    txtStaff_UserName.Text = reader["Account_Username"].ToString();
                    txtStaff_Pass.Text = reader["Account_Password"].ToString();
                }
                else
                {
                    MessageBox.Show("Not found");
                    txtStaff_ID.Clear();
                    txtStaff_Name.Clear();
                    txtStaff_AccountID.Clear();
                    txtStaff_UserName.Clear();
                    txtStaff_Pass.Clear();
                }
            }
        }

        private void Staff_Delete()
        {
            if (!int.TryParse(txtStaff_ID.Text.Trim(), out int staffID))
            {
                MessageBox.Show("Something went wrong");
                return;
            }

            DialogResult result = MessageBox.Show(
               "Do you want to delete this?",
               "Confirm Delete",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"delete from Staff where Staff_ID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ID", staffID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Delete success");
                LoadStaff();
            }
        }

        private void Staff_Update()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                //Checking if the account id are alr taken
                string checkQuery = @" SELECT COUNT(*) FROM( SELECT Account_ID FROM Staff UNION SELECT Account_ID FROM Customer) AS Users WHERE Account_ID = @AccID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@AccID", txtStaff_AccountID.Text);
                int count = (int)checkCmd.ExecuteScalar();

                //checking if the account ID is existed are not
                string existQuery = @"select count(*) from UserAccounts where Account_ID = @AccID";
                SqlCommand existCmd = new SqlCommand(existQuery, conn);
                existCmd.Parameters.AddWithValue("@AccID", txtStaff_AccountID.Text);
                int existCount = (int)existCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This Account ID is already used");
                    return;
                }

                if (existCount == 0)
                {
                    MessageBox.Show("Account ID does not exist");
                    return;
                }

                //Start the query
                else
                {
                    string query = @"update Staff set Staff_Name = @name, Staff_Positiom = (select Role_Name from Roles where Role_ID = @roleID), Role_ID = @roleID, Account_ID = @accountID where Staff_ID = @staffID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtStaff_Name.Text);
                    cmd.Parameters.AddWithValue("@roleID", cboStaff_Roles.SelectedValue);
                    cmd.Parameters.AddWithValue("@accountID", txtStaff_AccountID.Text);
                    cmd.Parameters.AddWithValue("@staffID", txtStaff_ID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("update success");
                    LoadStaff();
                }
            }
        }

        private void Staff_Clear()
        {
            txtStaff_AccountID.Clear();
            txtStaff_Pass.Clear();
            txtStaff_Name.Clear();
            txtStaff_AccountID.Clear();
            txtStaff_UserName.Clear();
            txtStaff_ID.Clear();
        }

        private void Invoice_Clear()
        {
            txtInvoice_CusName.Clear();
            txtInvoice_CustomerID.Clear();
            txtInvoice_ID.Clear();
            txtInvoice_ProductPrice.Clear();
            txtInvoice_quantity.Clear();
            txtInvoice_StaffID.Clear();
            txtInvoice_StaffName.Clear();
            txtInvoice_Total.Clear();
        }
    }
}
