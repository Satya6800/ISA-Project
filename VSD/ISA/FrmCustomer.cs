using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ISA
{
    public partial class FrmCustomer : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        public FrmCustomer()
        {
            InitializeComponent();
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomer();
            textBox1.Enabled = false; // ID is auto-generated
        }

        private void LoadCustomer()
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();
                using var adapter = new SqlDataAdapter("SELECT * FROM tbCustomer", conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        // Search
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("spGetCustomerById", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox2.Text = reader["CusName"].ToString();
                    textBox3.Text = reader["CusContact"].ToString();
                }
                else
                {
                    MessageBox.Show("Customer not found.");
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        // Add
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Name and Contact.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("spAddCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", textBox3.Text.Trim());

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Customer added.");
                    LoadCustomer();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Add failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add error: " + ex.Message);
            }
        }

        // Edit (select from table)
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            textBox1.Text = dataGridView1.CurrentRow.Cells["CusID"].Value?.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["CusName"].Value?.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells["CusContact"].Value?.ToString();
        }

        // Update
        private void button4_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("spUpdateCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", textBox3.Text.Trim());

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Customer updated.");
                    LoadCustomer();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        // Delete
        private void button5_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter Customer ID.");
                return;
            }

            var confirm = MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("spDeleteCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Customer deleted.");
                    LoadCustomer();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Delete failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadCustomer();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord form1 = new Dashbord();
            form1.Show(); // ✅ Correct
        }
    }
}
