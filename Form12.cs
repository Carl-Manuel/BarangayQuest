using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form12 : Form
    {
        private readonly string connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";

        private Label? lblHeroName;
        private Label? lblAdminId;

        private TextBox? txtCurrentPassword;
        private TextBox? txtNewPassword;
        private TextBox? txtVerifyPassword;

        private int currentAdminUserId;
        private string currentAdminUsername = "";
        private string storedPasswordHash = "";
        private bool isSaving = false;

        public Form12()
        {
            InitializeComponent();
            BindSecurityControls();
            this.Load += async (s, e) => await LoadAdminSecurityContextAsync();
        }

        private void BindSecurityControls()
        {
            var allLabels = GetAllControls(this).OfType<Label>().ToList();

            lblHeroName = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("NAME", StringComparison.OrdinalIgnoreCase));

            lblAdminId = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("ADMIN ID", StringComparison.OrdinalIgnoreCase));

            var existingTextBoxes = GetAllControls(this).OfType<TextBox>().ToList();
            if (existingTextBoxes.Count >= 3)
            {
                var orderedByX = existingTextBoxes
                    .OrderBy(t => t.PointToScreen(Point.Empty).X)
                    .ToList();

                txtCurrentPassword = orderedByX[0];

                var rightBoxes = orderedByX
                    .Skip(1)
                    .OrderBy(t => t.PointToScreen(Point.Empty).Y)
                    .ToList();

                txtNewPassword = rightBoxes[0];
                txtVerifyPassword = rightBoxes[1];
            }
            else
            {
                txtCurrentPassword = ResolveOrCreatePasswordBox(allLabels, "CURRENT PASSWORD");
                txtNewPassword = ResolveOrCreatePasswordBox(allLabels, "NEW PASSWORD");
                txtVerifyPassword = ResolveOrCreatePasswordBox(allLabels, "VERIFY NEW PASSWORD");
            }

            if (txtCurrentPassword != null) txtCurrentPassword.UseSystemPasswordChar = true;
            if (txtNewPassword != null) txtNewPassword.UseSystemPasswordChar = true;
            if (txtVerifyPassword != null) txtVerifyPassword.UseSystemPasswordChar = true;

            var sidebarIcons = GetAllControls(this)
                .OfType<PictureBox>()
                .Where(p => p.Left < 110 && p.Top > 120 && p.Width < 90)
                .OrderBy(p => p.Top)
                .ToList();

            if (sidebarIcons.Count >= 1)
            {
                sidebarIcons[0].Cursor = Cursors.Hand;
                sidebarIcons[0].Click += (s, e) => NavigateTo(new Form16());
            }

            if (sidebarIcons.Count >= 2)
            {
                sidebarIcons[1].Cursor = Cursors.Hand;
                sidebarIcons[1].Click += (s, e) => NavigateTo(new Form15());
            }

            if (sidebarIcons.Count >= 3)
            {
                sidebarIcons[2].Cursor = Cursors.Hand;
                sidebarIcons[2].Click += (s, e) => NavigateTo(new Form14());
            }
        }

        private TextBox? ResolveOrCreatePasswordBox(List<Label> labels, string captionText)
        {
            var lbl = labels.FirstOrDefault(l => l.Text.Trim().Equals(captionText, StringComparison.OrdinalIgnoreCase));
            if (lbl == null || lbl.Parent == null) return null;

            var existing = lbl.Parent.Controls.OfType<TextBox>().FirstOrDefault();
            if (existing != null)
            {
                existing.UseSystemPasswordChar = true;
                return existing;
            }

            Control container = lbl.Parent;
            int inputTop = lbl.Bottom + 6;
            int inputWidth = Math.Max(160, container.ClientSize.Width - (lbl.Left * 2));

            var txt = new TextBox
            {
                Left = lbl.Left,
                Top = inputTop,
                Width = inputWidth,
                BackColor = container == this ? Color.FromArgb(68, 14, 14) : container.BackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                UseSystemPasswordChar = true
            };

            container.Controls.Add(txt);
            txt.BringToFront();

            if (container != this)
            {
                container.Cursor = Cursors.IBeam;
                container.Click += (s, e) => txt.Focus();
            }

            return txt;
        }

        private async Task LoadAdminSecurityContextAsync()
        {
            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                int activeUserId = UserSession.UserID > 0 ? UserSession.UserID : DispatcherSession.UserID;
                string sessionUsername = GetSessionProperty("Username");
                string sessionName = !string.IsNullOrWhiteSpace(UserSession.FullName)
                    ? UserSession.FullName.Trim()
                    : (DispatcherSession.FullName?.Trim() ?? "");

                string sql;
                if (activeUserId > 0)
                {
                    sql = @"SELECT UserID, BarangayIDNumber, Username, FullName, Password
                            FROM Users
                            WHERE UserID = @uid
                            LIMIT 1;";
                }
                else if (!string.IsNullOrEmpty(sessionUsername))
                {
                    sql = @"SELECT UserID, BarangayIDNumber, Username, FullName, Password
                            FROM Users
                            WHERE Username = @uname
                            LIMIT 1;";
                }
                else if (!string.IsNullOrEmpty(sessionName))
                {
                    sql = @"SELECT UserID, BarangayIDNumber, Username, FullName, Password
                            FROM Users
                            WHERE FullName = @fullName OR Username = @fullName
                            ORDER BY (Role = 'SuperAdmin') DESC, UserID DESC
                            LIMIT 1;";
                }
                else
                {
                    sql = @"SELECT UserID, BarangayIDNumber, Username, FullName, Password
                            FROM Users
                            WHERE Role = 'SuperAdmin'
                            ORDER BY UserID DESC
                            LIMIT 1;";
                }

                using var cmd = new MySqlCommand(sql, conn);
                if (activeUserId > 0)
                    cmd.Parameters.AddWithValue("@uid", activeUserId);
                else if (!string.IsNullOrEmpty(sessionUsername))
                    cmd.Parameters.AddWithValue("@uname", sessionUsername);
                else if (!string.IsNullOrEmpty(sessionName))
                    cmd.Parameters.AddWithValue("@fullName", sessionName);

                using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return;

                currentAdminUserId = Convert.ToInt32(reader["UserID"]);
                currentAdminUsername = reader["Username"]?.ToString() ?? "superadmin";
                storedPasswordHash = reader["Password"]?.ToString() ?? "";

                UserSession.UserID = currentAdminUserId;

                string barangayId = reader["BarangayIDNumber"]?.ToString() ?? "ADMIN-001";
                string fullName = reader["FullName"]?.ToString() ?? "Super Admin";

                if (lblHeroName != null)
                    lblHeroName.Text = fullName.ToUpperInvariant();

                if (lblAdminId != null)
                    lblAdminId.Text = $"ADMIN ID: {barangayId}  (@{currentAdminUsername})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Super Admin credentials: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateAdminPasswordAsync()
        {
            if (isSaving) return;

            if (currentAdminUserId == 0)
            {
                await LoadAdminSecurityContextAsync();
                if (currentAdminUserId == 0)
                {
                    MessageBox.Show("No active Super Admin account found.", "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string currentPass = txtCurrentPassword?.Text ?? "";
            string newPass = txtNewPassword?.Text ?? "";
            string verifyPass = txtVerifyPassword?.Text ?? "";

            if (string.IsNullOrWhiteSpace(currentPass) || string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(verifyPass))
            {
                MessageBox.Show("Please fill in Current Password, New Password, and Verify New Password.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass.Length < 4)
            {
                MessageBox.Show("New Password must be at least 4 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword?.Focus();
                return;
            }

            if (!string.Equals(newPass, verifyPass, StringComparison.Ordinal))
            {
                MessageBox.Show("New Password and Verify New Password do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVerifyPassword?.Clear();
                txtVerifyPassword?.Focus();
                return;
            }

            if (!VerifyCurrentPassword(currentPass, storedPasswordHash))
            {
                MessageBox.Show("The Current Password you entered is incorrect.", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCurrentPassword?.Clear();
                txtCurrentPassword?.Focus();
                return;
            }

            isSaving = true;

            try
            {
                string formattedNewPassword = FormatPasswordMatchingStorage(newPass, storedPasswordHash);

                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                string sql = "UPDATE Users SET Password = @pass WHERE UserID = @uid;";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pass", formattedNewPassword);
                cmd.Parameters.AddWithValue("@uid", currentAdminUserId);
                int rowsAffected = await cmd.ExecuteNonQueryAsync();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("Password update did not affect any database row. Please check your session.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                storedPasswordHash = formattedNewPassword;
                txtCurrentPassword?.Clear();
                txtNewPassword?.Clear();
                txtVerifyPassword?.Clear();

                MessageBox.Show(
                    $"Password updated successfully for account '@{currentAdminUsername}' (UserID: {currentAdminUserId})!\n\nUse your new password the next time you log in.",
                    "Security Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update password: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isSaving = false;
            }
        }

        private static bool VerifyCurrentPassword(string plainPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;

            var helperType = typeof(Form12).Assembly.GetTypes()
                .FirstOrDefault(t => t.Name.Equals("PasswordHelper", StringComparison.Ordinal));
            if (helperType != null)
            {
                var verifyMethod = helperType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m =>
                        m.ReturnType == typeof(bool) &&
                        m.GetParameters().Length == 2 &&
                        m.GetParameters()[0].ParameterType == typeof(string) &&
                        m.GetParameters()[1].ParameterType == typeof(string));

                if (verifyMethod != null && verifyMethod.Invoke(null, new object[] { plainPassword, storedHash }) is bool ok && ok)
                    return true;
            }

            string sha256Upper = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword)));
            return string.Equals(storedHash, sha256Upper, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(storedHash, plainPassword, StringComparison.Ordinal);
        }

        private static string FormatPasswordMatchingStorage(string plainPassword, string existingStoredFormat)
        {
            // 1. Prefer the project's PasswordHelper if defined
            var helperType = typeof(Form12).Assembly.GetTypes()
                .FirstOrDefault(t => t.Name.Equals("PasswordHelper", StringComparison.Ordinal));
            if (helperType != null)
            {
                var hashMethod = helperType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m =>
                        m.ReturnType == typeof(string) &&
                        m.GetParameters().Length == 1 &&
                        m.GetParameters()[0].ParameterType == typeof(string));

                if (hashMethod != null && hashMethod.Invoke(null, new object[] { plainPassword }) is string hashed && !string.IsNullOrWhiteSpace(hashed))
                    return hashed;
            }

            // 2. Preserve the exact format already stored in Users.Password (64-char hex vs plain text)
            bool isSha256Hex = existingStoredFormat.Length == 64 &&
                               existingStoredFormat.All(c => Uri.IsHexDigit(c));

            if (isSha256Hex)
            {
                string hex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword)));
                bool wasLowercase = existingStoredFormat.Any(char.IsLower);
                return wasLowercase ? hex.ToLowerInvariant() : hex.ToUpperInvariant();
            }

            // If the account was stored as plain text (e.g. 'dispatch123' or '1234'), save plain text so login matches
            return plainPassword;
        }

        private static string GetSessionProperty(string propertyName)
        {
            foreach (var sessionType in new[] { typeof(UserSession), typeof(DispatcherSession) })
            {
                var prop = sessionType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
                if (prop?.GetValue(null) is string val && !string.IsNullOrWhiteSpace(val))
                    return val.Trim();
            }
            return "";
        }

        private void NavigateTo(Form targetForm)
        {
            targetForm.FormClosed += (s, e) => Application.Exit();
            targetForm.Show();
            this.Hide();
        }

        private static IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form11());
        }

        private async void btnSavePassword_Click(object sender, EventArgs e)
        {
            await UpdateAdminPasswordAsync();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void admindashboard_Click(object sender, EventArgs e)
        {
            X X = new X();
            X.FormClosed += (s, args) => this.Close();
            X.Show();
            this.Hide();
        }

        private void inventorymanagement_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.FormClosed += (s, args) => this.Close();
            form15.Show();
            this.Hide();
        }

        private void usermanagement_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.FormClosed += (s, args) => this.Close();
            form14.Show();
            this.Hide();
        }

        private void questmapdispatcher_Click(object sender, EventArgs e)
        {
            Form24 form24 = new Form24();
            form24.FormClosed += (s, args) => this.Close();
            form24.Show();
            this.Hide();
        }

        private void codeverifier_Click(object sender, EventArgs e)
        {
            Form29 form29 = new Form29();
            form29.FormClosed += (s, args) => this.Close();
            form29.Show();
            this.Hide();
        }

        private void adminid_Click(object sender, EventArgs e)
        {

        }
    }
}