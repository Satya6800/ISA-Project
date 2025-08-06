using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ISA
{
    public partial class FrmProduct : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        public FrmProduct()
        {
            InitializeComponent();
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            LoadProduct();

            txtqty.ReadOnly = false;
            txtupis.ReadOnly = false;
            txtsup.ReadOnly = true;

            txtqty.BackColor = SystemColors.Control;
            txtupis.BackColor = SystemColors.Control;
            txtsup.BackColor = SystemColors.Control;

            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
        }

        private void LoadProduct()
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var adapter = new SqlDataAdapter("EXEC sp_GetAllProducts", conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_GetProductByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", textBox1.Text.Trim());

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox2.Text = reader["ProName"]?.ToString();
                    txtqty.Text = reader["Qty"]?.ToString();
                    txtupis.Text = reader["UPIS"]?.ToString();
                    txtsup.Text = reader["SUP"]?.ToString();
                }
                else
                {
                    MessageBox.Show("Product not found.");
                    ClearInputs();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching product: " + ex.Message);
            }
        }

        private bool ProductExists(string id)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM tbProducts WHERE ProCode = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string id = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(txtqty.Text) ||
                string.IsNullOrWhiteSpace(txtupis.Text))
            {
                MessageBox.Show("Please fill in all fields (except SUP).");
                return;
            }

            if (!int.TryParse(txtqty.Text.Trim(), out int qty) ||
                !decimal.TryParse(txtupis.Text.Trim(), out decimal upis))
            {
                MessageBox.Show("Please enter valid numbers for Qty and UPIS.");
                return;
            }

            if (ProductExists(id))
            {
                MessageBox.Show($"Product with ID '{id}' already exists. Please use Update instead.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_AddProduct", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@upis", upis);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Product added.");

                LoadProduct();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }


        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow) return;

            textBox1.Text = dataGridView1.CurrentRow.Cells["ProCode"].Value?.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["ProName"].Value?.ToString();
            txtqty.Text = dataGridView1.CurrentRow.Cells["Qty"].Value?.ToString();
            txtupis.Text = dataGridView1.CurrentRow.Cells["UPIS"].Value?.ToString();
            txtsup.Text = dataGridView1.CurrentRow.Cells["SUP"].Value?.ToString();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(txtqty.Text) ||
                string.IsNullOrWhiteSpace(txtupis.Text))
            {
                MessageBox.Show("Please fill in all fields (except SUP).");
                return;
            }

            if (!int.TryParse(txtqty.Text.Trim(), out int qty) ||
                !decimal.TryParse(txtupis.Text.Trim(), out decimal upis))
            {
                MessageBox.Show("Please enter valid numbers for Qty and UPIS.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("EXEC sp_UpdateProduct @id, @name, @qty, @upis", conn);
                cmd.Parameters.AddWithValue("@id", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@upis", upis);

                cmd.ExecuteNonQuery(); // No need to check the return value
                MessageBox.Show("Product updated.");
                LoadProduct();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            try
            {
                string idText = textBox1.Text.Trim();
                if (string.IsNullOrWhiteSpace(idText))
                {
                    MessageBox.Show("Please enter a Product ID to delete.");
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this product?",
                                              "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                    return;

                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("EXEC sp_DeleteProduct @id", conn);
                cmd.Parameters.AddWithValue("@id", idText);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product deleted successfully.");
                    LoadProduct();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("No product found with that ID. Delete failed.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Cannot delete this product because it is referenced in other records.");
                else
                    MessageBox.Show("SQL Error deleting product: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message);
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            ClearInputs();
            LoadProduct();
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            txtqty.Clear();
            txtupis.Clear();
            txtsup.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["ProCode"].Value?.ToString();
                textBox2.Text = row.Cells["ProName"].Value?.ToString();
                txtqty.Text = row.Cells["Qty"].Value?.ToString();
                txtupis.Text = row.Cells["UPIS"].Value?.ToString();
                txtsup.Text = row.Cells["SUP"].Value?.ToString();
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
