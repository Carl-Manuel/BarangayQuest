using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form12 : Form
    {
        private readonly string connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";
        private readonly int passedAdminUserId;

        private Label? lblHeroName;
        private Label? lblAdminId;

        private TextBox? txtCurrentPassword;
        private TextBox? txtNewPassword;
        private TextBox? txtVerifyPassword;

        private int currentAdminUserId;
        private string currentAdminUsername = "";
        private string storedPasswordHash = "";
        private bool isSaving = false;

        public Form12() : this(0)
        {
        }

        public Form12(int adminUserId)
        {
            InitializeComponent();
            passedAdminUserId = adminUserId;
            BindSecurityControls();
            this.Load += async (s, e) => await LoadAdminSecurityContextAsync();
        }

        private void BindSecurityControls()
        {
            var allControls = GetAllControls(this).ToList();
            var allLabels = allControls.OfType<Label>().ToList();

            lblHeroName = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("NAME", StringComparison.OrdinalIgnoreCase));

            lblAdminId = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("ADMIN ID", StringComparison.OrdinalIgnoreCase));

            var existingTextBoxes = allControls.OfType<TextBox>().ToList();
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

            var btnUpdate = allControls.FirstOrDefault(c =>
                !(c is Form) &&
                c.Name != "btnSavePassword" &&
                (c.Name.Contains("update", StringComparison.OrdinalIgnoreCase) ||
                 c.Text.Trim().Equals("UPDATE", StringComparison.OrdinalIgnoreCase)));

            if (btnUpdate != null)
            {
                btnUpdate.Cursor = Cursors.Hand;
                btnUpdate.Click += async (s, e) => await UpdateAdminPasswordAsync();
            }

            var sidebarIcons = allControls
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
            currentAdminUserId = 0;
            currentAdminUsername = "";
            storedPasswordHash = "";

            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                // 1. Highest priority: exact UserID passed directly from Form11
                if (passedAdminUserId > 0)
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT UserID, BarangayIDNumber, Username, FullName, Password
                        FROM Users
                        WHERE UserID = @uid AND Role = 'SuperAdmin'
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@uid", passedAdminUserId);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedAdmin(reader);
                        return;
                    }
                }

                // 2. Read the username from the most recent Form11 (even if Form11 called this.Hide())
                string latestForm11Username = ExtractUsernameFromLatestForm11();
                if (!string.IsNullOrEmpty(latestForm11Username))
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT UserID, BarangayIDNumber, Username, FullName, Password
                        FROM Users
                        WHERE Username = @uname AND Role = 'SuperAdmin'
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@uname", latestForm11Username);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedAdmin(reader);
                        return;
                    }
                }

                // 3. Check active session IDs strictly for Role = 'SuperAdmin'
                var candidateIds = new List<int>();
                if (DispatcherSession.UserID > 0) candidateIds.Add(DispatcherSession.UserID);
                if (UserSession.UserID > 0 && !candidateIds.Contains(UserSession.UserID))
                    candidateIds.Add(UserSession.UserID);

                foreach (int uid in candidateIds)
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT UserID, BarangayIDNumber, Username, FullName, Password
                        FROM Users
                        WHERE UserID = @uid AND Role = 'SuperAdmin'
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@uid", uid);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedAdmin(reader);
                        return;
                    }
                }

                // 4. Check session Username / FullName strictly for Role = 'SuperAdmin'
                string sessionUsername = GetSessionProperty("Username");
                string sessionName = !string.IsNullOrWhiteSpace(DispatcherSession.FullName)
                    ? DispatcherSession.FullName.Trim()
                    : (UserSession.FullName?.Trim() ?? "");

                if (!string.IsNullOrEmpty(sessionUsername) || !string.IsNullOrEmpty(sessionName))
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT UserID, BarangayIDNumber, Username, FullName, Password
                        FROM Users
                        WHERE Role = 'SuperAdmin'
                          AND ((@uname <> '' AND Username = @uname)
                               OR (@fname <> '' AND (FullName = @fname OR Username = @fname)))
                        ORDER BY UserID DESC
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@uname", sessionUsername);
                    cmd.Parameters.AddWithValue("@fname", sessionName);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedAdmin(reader);
                        return;
                    }
                }

                // 5. Fallback: strictly SuperAdmin only
                using (var cmd = new MySqlCommand(@"
                    SELECT UserID, BarangayIDNumber, Username, FullName, Password
                    FROM Users
                    WHERE Role = 'SuperAdmin'
                    ORDER BY UserID DESC
                    LIMIT 1;", conn))
                {
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedAdmin(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Super Admin credentials: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ExtractUsernameFromLatestForm11()
        {
            // Application.OpenForms includes hidden forms (like Form11 after this.Hide())
            var latestForm11 = Application.OpenForms.OfType<Form11>().LastOrDefault();
            if (latestForm11 == null) return "";

            foreach (var lbl in GetAllControls(latestForm11).OfType<Label>())
            {
                var match = Regex.Match(lbl.Text, @"\(@([^)]+)\)");
                if (match.Success)
                    return match.Groups[1].Value.Trim();
            }

            return "";
        }

        private void ApplyLoadedAdmin(MySqlDataReader reader)
        {
            currentAdminUserId = Convert.ToInt32(reader["UserID"]);
            currentAdminUsername = reader["Username"]?.ToString() ?? "superadmin";
            storedPasswordHash = reader["Password"]?.ToString() ?? "";

            string barangayId = reader["BarangayIDNumber"]?.ToString() ?? "ADMIN-001";
            string fullName = reader["FullName"]?.ToString() ?? "Super Admin";

            UserSession.UserID = currentAdminUserId;
            UserSession.FullName = fullName;
            DispatcherSession.UserID = currentAdminUserId;
            DispatcherSession.FullName = fullName;

            if (lblHeroName != null)
                lblHeroName.Text = fullName.ToUpperInvariant();

            if (lblAdminId != null)
                lblAdminId.Text = $"ADMIN ID: {barangayId}  (@{currentAdminUsername})";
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

                string sql = "UPDATE Users SET Password = @pass WHERE UserID = @uid AND Role = 'SuperAdmin';";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pass", formattedNewPassword);
                cmd.Parameters.AddWithValue("@uid", currentAdminUserId);
                int rowsAffected = await cmd.ExecuteNonQueryAsync();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("Password update did not affect any Super Admin row. Please check your session.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                storedPasswordHash = formattedNewPassword;
                txtCurrentPassword?.Clear();
                txtNewPassword?.Clear();
                txtVerifyPassword?.Clear();

                MessageBox.Show(
                    $"Password updated successfully for Super Admin '@{currentAdminUsername}'!\n\nUse your new password the next time you log in.",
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

            bool isSha256Hex = existingStoredFormat.Length == 64 &&
                               existingStoredFormat.All(c => Uri.IsHexDigit(c));

            if (isSha256Hex)
            {
                string hex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword)));
                bool wasLowercase = existingStoredFormat.Any(char.IsLower);
                return wasLowercase ? hex.ToLowerInvariant() : hex.ToUpperInvariant();
            }

            return plainPassword;
        }

        private static string GetSessionProperty(string propertyName)
        {
            foreach (var sessionType in new[] { typeof(DispatcherSession), typeof(UserSession) })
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

        private void backbutton_Click(object? sender, EventArgs e)
        {
            var existingForm11 = Application.OpenForms.OfType<Form11>().LastOrDefault();
            if (existingForm11 != null)
            {
                existingForm11.Show();
                this.Hide();
                return;
            }

            NavigateTo(new Form11());
        }

        private async void btnSavePassword_Click(object? sender, EventArgs e)
        {
            await UpdateAdminPasswordAsync();
        }

        private void adminid_Click(object? sender, EventArgs e)
        {
        }

        private void admindashboard_Click(object? sender, EventArgs e)
        {
            NavigateTo(new X());
        }

        private void inventorymanagement_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form15());
        }

        private void usermanagement_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form14());
        }

        private void questmapdispatcher_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form24());
        }

        private void codeverifier_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form29());
        }

        private void Form12_Load(object? sender, EventArgs e)
        {
        }
    }
}