using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ISA
{
    public partial class FrmInvoiceDetail : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        decimal Total = 0;

        public FrmInvoiceDetail()
        {
            InitializeComponent();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
        }

        private void FrmInvoiceDetail_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadStaffIDs();
            SetupListView();
        }

        private void LoadCustomers()
        {
            string query = "SELECT CusID FROM tbCustomer";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboBox1.Items.Clear();
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader["CusID"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load customers: " + ex.Message);
                }
            }
        }

        private void LoadStaffIDs()
        {
            string query = "SELECT StaffID FROM tbStaff";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboBox2.Items.Clear();
                        while (reader.Read())
                        {
                            comboBox2.Items.Add(reader["StaffID"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load staff: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            string selectedCusID = comboBox1.SelectedItem.ToString();
            string query = "SELECT CusName FROM tbCustomer WHERE CusID = @CusID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CusID", selectedCusID);
                        object result = cmd.ExecuteScalar();
                        textBox1.Text = result?.ToString() ?? "Not found";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading customer name: " + ex.Message);
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null) return;
            string selectedStaffID = comboBox2.SelectedItem.ToString();
            string query = "SELECT StaffName FROM tbStaff WHERE StaffID = @StaffID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StaffID", selectedStaffID);
                        object result = cmd.ExecuteScalar();
                        textBox2.Text = result?.ToString() ?? "Not found";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading staff name: " + ex.Message);
                }
            }
        }

        private void SetupListView()
        {
            listView.View = View.Details;
            listView.FullRowSelect = true;
            listView.Columns.Clear();
            listView.Columns.Add("ProductCode", 100);
            listView.Columns.Add("ProductName", 100);
            listView.Columns.Add("Qty", 50);
            listView.Columns.Add("Price", 80);
            listView.Columns.Add("Amount", 80);
        }

        private void txtprocode_TextChanged(object sender, EventArgs e)
        {
            string productCode = txtprocode.Text.Trim();
            if (string.IsNullOrEmpty(productCode))
            {
                txtproname.Text = "";
                txtprice.Text = "";
                return;
            }
            string query = "SELECT ProName, SUP FROM tbProducts WHERE ProCode = @ProCode";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProCode", productCode);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtproname.Text = reader["ProName"].ToString();
                        txtprice.Text = reader["SUP"].ToString();
                    }
                    else
                    {
                        txtproname.Text = "";
                        txtprice.Text = "";
                    }
                }
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(txtprocode.Text) ||
                string.IsNullOrWhiteSpace(txtproname.Text) ||
                string.IsNullOrWhiteSpace(txtqty.Text) ||
                string.IsNullOrWhiteSpace(txtprice.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (!int.TryParse(txtqty.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }
            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }
            if (!decimal.TryParse(txtprice.Text, out decimal price))
            {
                MessageBox.Show("Invalid price.");
                return;
            }
            string proCode = txtprocode.Text.Trim();
            string proName = txtproname.Text.Trim();
            decimal amount = qty * price;
            bool itemFound = false;

            // Check if product code already exists in ListView
            foreach (ListViewItem item in listView.Items)
            {
                if (item.SubItems[0].Text == proCode)
                {
                    if (!int.TryParse(item.SubItems[2].Text, out int oldQty))
                    {
                        oldQty = 0;
                    }
                    int newQty = oldQty + qty;
                    decimal newAmount = newQty * price;
                    item.SubItems[2].Text = newQty.ToString(); // Qty
                    item.SubItems[4].Text = "$" + newAmount.ToString("N2"); // Amount

                    // Update Total: remove old amount, add new
                    decimal oldAmount = oldQty * price;
                    Total = Total - oldAmount + newAmount;
                    itemFound = true;
                    break;
                }
            }

            // If product not found, add as new row
            if (!itemFound)
            {
                string[] row = new string[]
                {
                    proCode,
                    proName,
                    qty.ToString(),
                    "$" + price.ToString("N2"),
                    "$" + amount.ToString("N2")
                };
                ListViewItem newItem = new ListViewItem(row);
                listView.Items.Add(newItem);
                Total += amount;
            }

            // Show updated total
            txttotal.Text = "$" + Total.ToString("N2");

            // Clear inputs
            txtprocode.Clear();
            txtproname.Clear();
            txtqty.Clear();
            txtprice.Clear();
        }

        private void btnremove_Click_1(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove the selected item?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                foreach (ListViewItem selectedItem in listView.SelectedItems)
                {
                    string amountText = selectedItem.SubItems[4].Text.Replace("$", "").Trim();
                    if (decimal.TryParse(amountText, out decimal itemAmount))
                    {
                        Total -= itemAmount;
                    }
                    listView.Items.Remove(selectedItem);
                }
                txttotal.Text = "$" + Total.ToString("N2");
                MessageBox.Show("Item removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnsave_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check stock quantity in tbProducts before saving
                    foreach (ListViewItem item in listView.Items)
                    {
                        string proCode = item.SubItems[0].Text;
                        int requestedQty = int.Parse(item.SubItems[2].Text);

                        using (SqlCommand checkStockCmd = new SqlCommand(
                            "SELECT Qty FROM tbProducts WHERE ProCode = @ProCode", conn))
                        {
                            checkStockCmd.Parameters.AddWithValue("@ProCode", proCode);
                            object result = checkStockCmd.ExecuteScalar();

                            if (result == null)
                            {
                                MessageBox.Show($"Product code '{proCode}' not found in stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            int stockQty = Convert.ToInt32(result);

                            if (stockQty == 0)
                            {
                                MessageBox.Show($"Product '{item.SubItems[1].Text}' is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                listView.Items.Clear();
                                Total = 0;
                                txttotal.Text = "$0.00";
                                return;
                            }

                            if (requestedQty > stockQty)
                            {
                                MessageBox.Show($"Not enough stock for product '{item.SubItems[1].Text}'. Available: {stockQty}, Requested: {requestedQty}.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                listView.Items.Clear();
                                Total = 0;
                                txttotal.Text = "$0.00";
                                return;
                            }
                        }
                    }

                    // ✅ SAFE decimal parsing for total
                    string totalText = txttotal.Text.Replace("$", "").Trim();
                    if (!decimal.TryParse(totalText, out decimal totalAmount))
                    {
                        MessageBox.Show("Total amount is not valid or empty.", "Invalid Total", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        // Create temporary table
                        using (SqlCommand createTempTable = new SqlCommand(@"
                    CREATE TABLE #InvoiceDetails (
                        ProCode NVARCHAR(50),
                        ProName NVARCHAR(100),
                        Qty INT
                    )", conn, transaction))
                        {
                            createTempTable.ExecuteNonQuery();
                        }

                        // Insert ListView items into temp table
                        foreach (ListViewItem item in listView.Items)
                        {
                            using (SqlCommand insertTemp = new SqlCommand(@"
                        INSERT INTO #InvoiceDetails (ProCode, ProName, Qty)
                        VALUES (@code, @name, @qty)", conn, transaction))
                            {
                                insertTemp.Parameters.AddWithValue("@code", item.SubItems[0].Text);
                                insertTemp.Parameters.AddWithValue("@name", item.SubItems[1].Text);
                                insertTemp.Parameters.AddWithValue("@qty", int.Parse(item.SubItems[2].Text));
                                insertTemp.ExecuteNonQuery();
                            }
                        }

                        // Call stored procedure to save invoice and details
                        using (SqlCommand com = new SqlCommand("spSetInvoiceDetail", conn, transaction))
                        {
                            com.CommandType = CommandType.StoredProcedure;
                            com.Parameters.AddWithValue("@invdate", dateTimePicker1.Value);
                            com.Parameters.AddWithValue("@cusid", comboBox1.Text);
                            com.Parameters.AddWithValue("@cusname", textBox1.Text);
                            com.Parameters.AddWithValue("@stname", textBox2.Text);
                            com.Parameters.AddWithValue("@stid", comboBox2.Text);
                            com.Parameters.AddWithValue("@t", totalAmount); // ✅ use safely parsed decimal
                            com.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                    MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord form1 = new Dashbord();
            form1.Show(); // ✅ Correct
        }
    }
}

