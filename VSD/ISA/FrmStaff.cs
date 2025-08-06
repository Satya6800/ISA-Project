using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ISA
{
    public partial class FrmStaff : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";


        public FrmStaff()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadStaffs();
        }

        private void LoadStaffs()
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();
                using var cmd = new SqlCommand("sp_GetAllStaffs", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading staff: " + ex.Message);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                string gender = radioButton1.Checked ? "Male" : "Female";

                if (!decimal.TryParse(textBox4.Text.Trim(), out decimal salary))
                {
                    MessageBox.Show("Invalid salary format. Please enter a valid number.");
                    return;
                }

                using var cmd = new SqlCommand("sp_AddStaff", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@StaffName", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@StaffGender", gender);
                cmd.Parameters.AddWithValue("@DOF", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Position", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@StopWork", checkBox1.Checked);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Staff added.");
                    LoadStaffs();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Insert failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding staff: " + ex.Message);
            }
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_GetStaffByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", textBox1.Text.Trim());

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    textBox2.Text = row["StaffName"].ToString();
                    string gender = row["StaffGender"].ToString();
                    radioButton1.Checked = gender == "Male";
                    radioButton2.Checked = gender == "Female";
                    dateTimePicker1.Value = Convert.ToDateTime(row["DOF"]);
                    textBox3.Text = row["Position"].ToString();
                    textBox4.Text = row["Salary"].ToString();
                    checkBox1.Checked = Convert.ToBoolean(row["StopWork"]);
                }
                else
                {
                    MessageBox.Show("No staff found.");
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
                ClearInputs();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow;
            if (row == null) return;

            textBox1.Text = row.Cells["StaffID"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["StaffName"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["Position"].Value?.ToString() ?? "";
            textBox4.Text = row.Cells["Salary"].Value?.ToString() ?? "";
            string gender = row.Cells["StaffGender"].Value?.ToString();
            radioButton1.Checked = gender == "Male";
            radioButton2.Checked = gender == "Female";
            dateTimePicker1.Value = DateTime.TryParse(row.Cells["DOF"].Value?.ToString(), out var dob) ? dob : DateTime.Today;
            checkBox1.Checked = bool.TryParse(row.Cells["StopWork"].Value?.ToString(), out var stop) && stop;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                if (!decimal.TryParse(textBox4.Text.Trim(), out decimal salary))
                {
                    MessageBox.Show("Invalid salary format. Please enter a valid number.");
                    return;
                }

                using var cmd = new SqlCommand("sp_UpdateStaff", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@StaffName", textBox2.Text.Trim());
                string gender = radioButton1.Checked ? "Male" : "Female";
                cmd.Parameters.AddWithValue("@StaffGender", gender);
                cmd.Parameters.AddWithValue("@DOF", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Position", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@StopWork", checkBox1.Checked);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Staff updated.");
                    LoadStaffs();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating staff: " + ex.Message);
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string idText = textBox1.Text.Trim();
                if (string.IsNullOrWhiteSpace(idText))
                {
                    MessageBox.Show("Please enter a Staff ID to delete.");
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this staff?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand("sp_DeleteStaff", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", idText);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Staff deleted successfully.");
                    LoadStaffs();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Delete failed.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Cannot delete this staff because it is referenced in other records.");
                else
                    MessageBox.Show("SQL Error deleting staff: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting staff: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
            checkBox1.Checked = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Reserved for future action (e.g., refresh, export, etc.)
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord form1 = new Dashbord();
            form1.Show(); // ✅ Correct

        }
    }
}
