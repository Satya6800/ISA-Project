using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ISA
{
    public partial class FrmPayment : Form
    {
        private readonly string connectionString = @"Server=SATYAOFFICIAL\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        public FrmPayment()
        {
            InitializeComponent();
            LoadStaffIDs();
            LoadOrderCodes();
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
                        cbostaffid.Items.Clear();
                        while (reader.Read())
                        {
                            cbostaffid.Items.Add(reader["StaffID"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load Staff IDs: " + ex.Message);
                }
            }
        }

        private void cbostaffid_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStaffID = cbostaffid.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedStaffID)) return;

            string query = "SELECT StaffName FROM tbStaff WHERE StaffID = @StaffID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StaffID", selectedStaffID);
                    txtstaffname.Text = cmd.ExecuteScalar()?.ToString() ?? "";
                }
            }
        }

        private void LoadOrderCodes()
        {
            string query = "SELECT DISTINCT InvoiceID FROM Invoicedetails"; // ✅ Correct column name

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cboordcode.Items.Clear();
                        while (reader.Read())
                        {
                            cboordcode.Items.Add(reader["InvoiceID"].ToString());

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load Order Codes: " + ex.Message);
                }
            }
        }

        private void cboordcode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboordcode.SelectedItem == null) return;

            string selectedInvCode = cboordcode.SelectedItem.ToString();

            string query = "SELECT Amount, Deposit FROM tbPayment WHERE InvCode = @InvCode";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvCode", selectedInvCode);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal amount = reader.GetDecimal(reader.GetOrdinal("Amount"));
                                decimal deposit = reader.GetDecimal(reader.GetOrdinal("Deposit"));

                                txttotal.Text = amount.ToString("F2");
                                txtdeposit.Clear(); // user will enter new deposit
                                txtremain.Text = (amount - deposit).ToString("F2");
                                txtdeposit.ReadOnly = false;
                            }
                            else
                            {
                                txttotal.Clear();
                                txtdeposit.Clear();
                                txtremain.Clear();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load payment info: " + ex.Message);
                }
            }
        }


        private void txtdeposit_TextChanged(object sender, EventArgs e)
        {
            if (txtdeposit.ReadOnly) return;

            if (decimal.TryParse(txttotal.Text, out decimal total) &&
                decimal.TryParse(txtdeposit.Text, out decimal payNow) &&
                cboordcode.SelectedItem != null)
            {
                decimal oldDeposit = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Deposit FROM tbPayment WHERE InvCode = @InvCode";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvCode", cboordcode.Text);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            oldDeposit = Convert.ToDecimal(result);
                    }
                }

                decimal remain = total - (oldDeposit + payNow);
                txtremain.Text = remain.ToString("F2");
            }
            else
            {
                txtremain.Clear();
            }
        }

        private void txtpaycode_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtpaycode.Text)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM tbPayment WHERE PayCode = @PayCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PayCode", txtpaycode.Text.Trim());
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("⚠️ Payment code already exists!");
                        txtpaycode.Focus();
                    }
                }
            }
        }

        private void btnpay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtpaycode.Text) ||
                cboordcode.SelectedItem == null ||
                cbostaffid.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtdeposit.Text))
            {
                MessageBox.Show("❗ Please fill all required fields.");
                return;
            }

            try
            {
                decimal total = decimal.Parse(txttotal.Text);
                decimal payNow = decimal.Parse(txtdeposit.Text);
                decimal oldDeposit = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string getOldDeposit = "SELECT Deposit FROM tbPayment WHERE InvCode = @InvCode";
                    using (SqlCommand cmd = new SqlCommand(getOldDeposit, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvCode", cboordcode.Text);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            oldDeposit = Convert.ToDecimal(result);
                    }

                    decimal newDeposit = oldDeposit + payNow;
                    if (newDeposit > total)
                    {
                        MessageBox.Show("❌ Payment exceeds total.");
                        return;
                    }

                    // Check if payment record already exists
                    string checkQuery = "SELECT COUNT(*) FROM tbPayment WHERE InvCode = @InvCode";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@InvCode", cboordcode.Text);
                        int exists = (int)checkCmd.ExecuteScalar();

                        if (exists > 0)
                        {
                            // UPDATE existing
                            string updateQuery = @"
                                UPDATE tbPayment SET 
                                    PayDate = @PayDate,
                                    StaffID = @StaffID,
                                    FullName = @FullName,
                                    Deposit = @Deposit
                                WHERE InvCode = @InvCode";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@PayDate", dateTimePicker.Value);
                                cmd.Parameters.AddWithValue("@StaffID", cbostaffid.Text);
                                cmd.Parameters.AddWithValue("@FullName", txtstaffname.Text);
                                cmd.Parameters.AddWithValue("@Deposit", newDeposit);
                                cmd.Parameters.AddWithValue("@InvCode", cboordcode.Text);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // INSERT new
                            string insertQuery = @"
                                INSERT INTO tbPayment (PayCode, PayDate, StaffID, FullName, InvCode, Deposit, Amount)
                                VALUES (@PayCode, @PayDate, @StaffID, @FullName, @InvCode, @Deposit, @Amount)";

                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@PayCode", txtpaycode.Text.Trim());
                                cmd.Parameters.AddWithValue("@PayDate", dateTimePicker.Value);
                                cmd.Parameters.AddWithValue("@StaffID", cbostaffid.Text);
                                cmd.Parameters.AddWithValue("@FullName", txtstaffname.Text);
                                cmd.Parameters.AddWithValue("@InvCode", cboordcode.Text);
                                cmd.Parameters.AddWithValue("@Deposit", newDeposit);
                                cmd.Parameters.AddWithValue("@Amount", total);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        decimal remain = total - newDeposit;
                        txtdeposit.Text = newDeposit.ToString("F2");
                        txtremain.Text = remain.ToString("F2");
                        txtdeposit.ReadOnly = true;

                        MessageBox.Show(remain == 0
                            ? "✅ Full payment completed!"
                            : $"✅ Partial payment saved. Remaining: {remain:C2}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }
        


        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dashbord dash = new Dashbord();
            dash.Show();
        }
    }
}
