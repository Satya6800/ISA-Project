using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ISA
{
    public partial class FrmSupplier : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";


        public FrmSupplier()
        {
            InitializeComponent();
            button3.Click += button3_Click; // Edit
        }

        private void FrmSupplier_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var adapter = new SqlDataAdapter("SELECT * FROM tbSupplier", conn);
            var dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // ADD
        private void button2_Click(object sender, EventArgs e)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using var cmd = new SqlCommand("spAddSupplier", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@address", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@contact", textBox4.Text.Trim());

            if (cmd.ExecuteNonQuery() > 0)
            {
                MessageBox.Show("Supplier added.");
                LoadSuppliers();
                ClearInputs();
            }
        }

        // SEARCH
        private void button1_Click(object sender, EventArgs e)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using var cmd = new SqlCommand("spGetSupplierById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text.Trim()));

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // EDIT (load to textboxes)
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            textBox1.Text = dataGridView1.CurrentRow.Cells["SupplierID"].Value?.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["SupplierName"].Value?.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells["SupplierAddress"].Value?.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells["SupplierContact"].Value?.ToString();
        }

        // UPDATE
        private void button4_Click(object sender, EventArgs e)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using var cmd = new SqlCommand("spUpdateSupplier", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text.Trim()));
            cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
            cmd.Parameters.AddWithValue("@address", textBox3.Text.Trim());
            cmd.Parameters.AddWithValue("@contact", textBox4.Text.Trim());

            if (cmd.ExecuteNonQuery() > 0)
            {
                MessageBox.Show("Supplier updated.");
                LoadSuppliers();
                ClearInputs();
            }
        }

        // DELETE
        private void button5_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter Supplier ID to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure?", "Delete Supplier", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using var cmd = new SqlCommand("spDeleteSupplier", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text.Trim()));

            if (cmd.ExecuteNonQuery() > 0)
            {
                MessageBox.Show("Deleted successfully.");
                LoadSuppliers();
                ClearInputs();
            }
        }

        private void ClearInputs()
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord form1 = new Dashbord();
            form1.Show(); // ✅ Correct
        }
    }
}
