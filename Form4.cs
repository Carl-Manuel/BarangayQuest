using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;
using System.Security.Cryptography;

namespace BarangayQuest
{
    public partial class Form4 : Form
    {
        private readonly string connectionString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";

        public Form4()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 Form2 = new Form2();
            Form2.FormClosed += (s, args) => Application.Exit();
            Form2.Show();
            this.Hide();
        }

        private void btnRegisterNewAcc_Click(object sender, EventArgs e)
        {
            Form3 Form3 = new Form3();
            Form3.FormClosed += (s, args) => Application.Exit();
            Form3.Show();
            this.Hide();
        }

        private async void btnAccessDashboard_Click(object sender, EventArgs e)
        {
            await LoginCitizenWorkerAsync();
        }

        private async Task LoginCitizenWorkerAsync()
        {
            string identifier = txtLoginId.Text.Trim();
            string rawPassword = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(rawPassword))
            {
                MessageBox.Show("Please enter your Username / Worker ID and Password.", "Missing Credentials", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnAccessDashboard.Enabled = false;

            try
            {
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                await EnsureSuspensionColumnsAsync(conn);

                string sql = @"
                    SELECT
                        u.UserID,
                        u.FullName,
                        u.Username,
                        u.BarangayIDNumber,
                        u.Points,
                        u.Password,
                        COALESCE(u.IsSuspended, 0) AS IsSuspended,
                        COALESCE(u.SuspensionReason, '') AS SuspensionReason,
                        COALESCE(cw.WorkerID, 0) AS WorkerID,
                        COALESCE(cw.AccountStatus, 'Active') AS AccountStatus
                    FROM Users u
                    LEFT JOIN Citizen_Worker cw ON u.UserID = cw.UserID
                    WHERE u.Role = 'CitizenWorker'
                      AND (u.Username = @id OR u.BarangayIDNumber = @id OR CAST(cw.WorkerID AS CHAR) = @id)
                    ORDER BY cw.WorkerID DESC
                    LIMIT 1;";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", identifier);

                using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    MessageBox.Show("Invalid Username/Worker ID or Password.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                string storedPassword = reader["Password"]?.ToString() ?? "";
                string hashedInput = HashPasscode(rawPassword);

                bool isValidPassword =
                    string.Equals(storedPassword, hashedInput, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(storedPassword, rawPassword, StringComparison.Ordinal);

                if (!isValidPassword)
                {
                    MessageBox.Show("Invalid Username/Worker ID or Password.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                bool isSuspendedFlag = Convert.ToInt32(reader["IsSuspended"]) == 1;
                string status = (reader["AccountStatus"]?.ToString() ?? "Active").Trim();
                string suspensionReason = reader["SuspensionReason"]?.ToString()?.Trim() ?? "";

                if (isSuspendedFlag || status.Equals("Suspended", StringComparison.OrdinalIgnoreCase))
                {
                    string reasonText = string.IsNullOrWhiteSpace(suspensionReason)
                        ? ""
                        : $"\n\nReason: {suspensionReason}";

                    MessageBox.Show(
                        $"Your account has been suspended by the Barangay Administrator.{reasonText}\n\nPlease contact your Barangay Dispatcher for assistance.",
                        "Account Suspended",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    txtPassword.Clear();
                    return;
                }

                if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"Your account status is currently '{status}'. Please contact your Barangay Dispatcher.",
                        "Account Inactive",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    return;
                }

                // Store the user details
                UserSession.UserID = reader.GetInt32("UserID");
                UserSession.WorkerID = reader.GetInt32("WorkerID");
                UserSession.FullName = reader.GetString("FullName");
                UserSession.Username = reader.GetString("Username");
                UserSession.BarangayIDNumber = reader.GetString("BarangayIDNumber");
                UserSession.Points = reader.GetInt32("Points");

                MessageBox.Show($"Welcome back, {UserSession.FullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var dashboard = new Form5();
                dashboard.FormClosed += (s, args) => Application.Exit();
                this.Hide();
                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAccessDashboard.Enabled = true;
            }
        }

        private static async Task EnsureSuspensionColumnsAsync(MySqlConnection conn)
        {
            string checkColSql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND TABLE_NAME = 'Users'
                  AND COLUMN_NAME = 'IsSuspended';";
            using var checkCmd = new MySqlCommand(checkColSql, conn);
            long exists = Convert.ToInt64(await checkCmd.ExecuteScalarAsync());
            if (exists == 0)
            {
                using var alterCmd = new MySqlCommand(
                    "ALTER TABLE Users ADD COLUMN IsSuspended TINYINT(1) NOT NULL DEFAULT 0, ADD COLUMN SuspensionReason TEXT NULL;", conn);
                await alterCmd.ExecuteNonQueryAsync();
            }
        }

        private static string HashPasscode(string rawPasscode)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawPasscode));
            return Convert.ToHexString(bytes);
        }

        private void Form4_Load(object sender, EventArgs e)
        {
        }
    }
}