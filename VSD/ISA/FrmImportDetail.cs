using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Numerics;
using System.Windows.Forms;
using static ISA.Helper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ISA
{
    public partial class FrmImportDetail : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        //M3 d = new M3();
        SqlDataAdapter dap;
        SqlCommand com;
        Decimal Total = 0;
        public FrmImportDetail()
        {
            InitializeComponent();
            this.Load += Form5_Load;
            SetupListView();

            combox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            txtprocode.TextChanged += txtprocode_TextChanged;

        }
        private void FrmImportDetail_Load(object sender, EventArgs e)
        {
            SetupListView();
        }


        private void Form5_Load(object sender, EventArgs e)
        {
            LoadStaffIDs();
            LoadSuppliers();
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
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            combox1.Items.Clear();
                            while (reader.Read())
                            {
                                combox1.Items.Add(reader["StaffID"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load StaffID: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStaffID = combox1.SelectedItem.ToString();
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

                        if (result != null)
                        {
                            txtName.Text = result.ToString();
                        }
                        else
                        {
                            txtName.Text = "Not found";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Staff Name: " + ex.Message);
                }
            }
        }

        private void LoadSuppliers()
        {
            string query = "SELECT SupplierID, SupplierName FROM tbSupplier";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            comboBox2.Items.Clear();
                            while (reader.Read())
                            {
                                string supplierName = reader["SupplierName"].ToString();
                                string supplierID = reader["SupplierID"].ToString();

                                comboBox2.Items.Add(new ComboBoxItem(supplierName, supplierID));
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load suppliers: " + ex.Message);
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem is ComboBoxItem selectedItem)
            {
                txtSupid.Text = selectedItem.Value;
            }
        }
        private void txtprocode_TextChanged(object sender, EventArgs e)
        {
            string productCode = txtprocode.Text.Trim();

            if (string.IsNullOrEmpty(productCode))
            {
                txtproname.Text = "";
                return;
            }

            string query = "SELECT ProName FROM tbProducts WHERE ProCode = @ProductCode";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", productCode);
                conn.Open();
                object result = cmd.ExecuteScalar();
                txtproname.Text = result != null ? result.ToString() : "";
            }
        }
        public class ComboBoxItem
        {
            public string Text { get; set; }
            public string Value { get; set; }

            public ComboBoxItem(string text, string value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text; // This is what will be shown in the ComboBox
            }
        }

        private string currentImpID = "";
        private void SetupListView()
        {
            listview.View = View.Details;
            listview.FullRowSelect = true;

            listview.Columns.Add("ProductCode", 100);
            listview.Columns.Add("ProductName", 100);
            listview.Columns.Add("Qty", 50);
            listview.Columns.Add("Price", 80);
            listview.Columns.Add("Amount", 80);
        }
        private void btnAdd_Click(object sender, EventArgs e)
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

            // Parse values
            if (!int.TryParse(txtqty.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity.");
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
            foreach (ListViewItem item in listview.Items)
            {
                if (item.SubItems[0].Text == proCode)
                {
                    int oldQty = int.Parse(item.SubItems[2].Text);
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
                listview.Items.Add(newItem);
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

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (listview.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove the selected item?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                foreach (ListViewItem selectedItem in listview.SelectedItems)
                {
                    string amountText = selectedItem.SubItems[4].Text.Replace("$", "").Trim();
                    if (decimal.TryParse(amountText, out decimal itemAmount))
                    { Total -= itemAmount; }
                    listview.Items.Remove(selectedItem);
                }
                txttotal.Text = "$" + Total.ToString("N2");
                MessageBox.Show("Item removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        // Create temp table
                        using (SqlCommand createTempTable = new SqlCommand(@"
                    CREATE TABLE #ImportDetails (
                        ProCode NVARCHAR(50),
                        ProName NVARCHAR(100),
                        Qty INT,
                        Price DECIMAL(18, 2),
                        Amount DECIMAL(18, 2)
                    )", conn, transaction))
                        {
                            createTempTable.ExecuteNonQuery();
                        }

                        // Insert rows into temp table
                        foreach (ListViewItem item in listview.Items)
                        {
                            using (SqlCommand insertTemp = new SqlCommand(@"
                        INSERT INTO #ImportDetails (ProCode, ProName, Qty, Price, Amount)
                        VALUES (@code, @name, @qty, @price, @amount)", conn, transaction))
                            {
                                insertTemp.Parameters.AddWithValue("@code", item.SubItems[0].Text);
                                insertTemp.Parameters.AddWithValue("@name", item.SubItems[1].Text);
                                insertTemp.Parameters.AddWithValue("@qty", int.Parse(item.SubItems[2].Text));
                                insertTemp.Parameters.AddWithValue("@price", decimal.Parse(item.SubItems[3].Text.Replace("$", "").Trim()));
                                insertTemp.Parameters.AddWithValue("@amount", decimal.Parse(item.SubItems[4].Text.Replace("$", "").Trim()));

                                insertTemp.ExecuteNonQuery();
                            }
                        }

                        // Parse total
                        if (!decimal.TryParse(txttotal.Text.Replace("$", "").Trim(), out decimal totalValue))
                        {
                            MessageBox.Show("Invalid total amount.");
                            transaction.Rollback();
                            return;
                        }

                        // Call stored procedure on the same connection and transaction
                        using (SqlCommand cmd = new SqlCommand("spSetImportDetail", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@imd", dateTimePicker1.Value);
                            cmd.Parameters.AddWithValue("@stid", combox1.Text);
                            cmd.Parameters.AddWithValue("@fn", txtName.Text);
                            cmd.Parameters.AddWithValue("@suid", txtSupid.Text);
                            cmd.Parameters.AddWithValue("@sup", comboBox2.Text);
                            cmd.Parameters.AddWithValue("@t", totalValue);

                            cmd.ExecuteNonQuery();
                        }

                        // Commit transaction
                        transaction.Commit();
                        MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord form1 = new Dashbord();
            form1.Show(); // ✅ Correct
        }
    }

}





    