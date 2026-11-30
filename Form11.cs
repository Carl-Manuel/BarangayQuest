using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form11 : Form
    {
        private readonly string connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";

        private Label? lblHeroName;
        private Label? lblAdminId;
        private Label? lblAdminNameVal;
        private Label? lblPhoneVal;

        private Button? btnManageSecurity;
        private Button? btnMakeAnnouncement;
        private Button? btnLogout;

        private int currentAdminUserId;
        private string currentBarangayId = "";
        private string currentUsername = "";
        private string currentFullName = "";
        private string currentPhone = "";

        public Form11()
        {
            InitializeComponent();
            BindAdminProfileControls();
            this.Load += async (s, e) => await LoadAdminProfileAsync();
        }

        private void BindAdminProfileControls()
        {
            var allLabels = GetAllControls(this).OfType<Label>().ToList();

            lblHeroName = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("NAME", StringComparison.OrdinalIgnoreCase));

            lblAdminId = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("ADMIN ID", StringComparison.OrdinalIgnoreCase));

            lblAdminNameVal = allLabels
                .FirstOrDefault(l => l.Text.Trim().Equals("ADMIN", StringComparison.OrdinalIgnoreCase));

            // Pick the lower of the two "PHONE NUMBER" labels so the header stays intact
            lblPhoneVal = allLabels
                .Where(l => l.Text.Trim().Equals("PHONE NUMBER", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(l => l.PointToScreen(Point.Empty).Y)
                .FirstOrDefault();

            var buttons = GetAllControls(this).OfType<Button>().ToList();
            btnManageSecurity = FindButton(buttons, "MANAGE ACCOUNT SECURITY");
            btnMakeAnnouncement = FindButton(buttons, "MAKE AN ANNOUNCEMENT");
            btnLogout = FindButton(buttons, "LOG OUT");

            if (btnManageSecurity != null)
            {
                btnManageSecurity.Cursor = Cursors.Hand;
                btnManageSecurity.Click -= manageaccsecurityadmin_Click;
                btnManageSecurity.Click += (s, e) => NavigateTo(new Form12(currentAdminUserId));
            }

            if (btnMakeAnnouncement != null)
            {
                btnMakeAnnouncement.Cursor = Cursors.Hand;
                btnMakeAnnouncement.Click -= makeannouncement_Click;
                btnMakeAnnouncement.Click += (s, e) => NavigateTo(new Form13());
            }

            if (btnLogout != null)
            {
                btnLogout.Cursor = Cursors.Hand;
                btnLogout.Click -= logout1_Click;
                btnLogout.Click += (s, e) => PerformLogout();
            }

            // Wire the left sidebar icons (1st = Dashboard, 2nd = Inventory, 3rd = User Management)
            var sidebarIcons = GetAllControls(this)
                .OfType<PictureBox>()
                .Where(p => p.Left < 110 && p.Top > 120 && p.Width < 90)
                .OrderBy(p => p.Top)
                .ToList();

            if (sidebarIcons.Count >= 1)
            {
                sidebarIcons[0].Cursor = Cursors.Hand;
                sidebarIcons[0].Click += (s, e) => NavigateTo(new X());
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

        private async Task LoadAdminProfileAsync()
        {
            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                int activeId = DispatcherSession.UserID > 0 ? DispatcherSession.UserID : UserSession.UserID;
                string sessionName = !string.IsNullOrWhiteSpace(DispatcherSession.FullName)
                    ? DispatcherSession.FullName.Trim()
                    : (UserSession.FullName?.Trim() ?? "");

                // 1. Try matching by active session UserID (strictly SuperAdmin)
                if (activeId > 0)
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT u.UserID, u.BarangayIDNumber, u.Username, u.FullName, u.Phone_Number
                        FROM Users u
                        WHERE u.Role = 'SuperAdmin' AND u.UserID = @uid
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@uid", activeId);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedProfile(reader);
                        return;
                    }
                }

                // 2. Try matching by active session FullName or Username (strictly SuperAdmin)
                if (!string.IsNullOrEmpty(sessionName))
                {
                    using var cmd = new MySqlCommand(@"
                        SELECT u.UserID, u.BarangayIDNumber, u.Username, u.FullName, u.Phone_Number
                        FROM Users u
                        WHERE u.Role = 'SuperAdmin' AND (u.FullName = @fullName OR u.Username = @fullName)
                        LIMIT 1;", conn);
                    cmd.Parameters.AddWithValue("@fullName", sessionName);

                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedProfile(reader);
                        return;
                    }
                }

                // 3. Fallback: load the latest SuperAdmin row so placeholder labels never stay on screen
                using (var cmd = new MySqlCommand(@"
                    SELECT u.UserID, u.BarangayIDNumber, u.Username, u.FullName, u.Phone_Number
                    FROM Users u
                    WHERE u.Role = 'SuperAdmin'
                    ORDER BY u.UserID DESC
                    LIMIT 1;", conn))
                {
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        ApplyLoadedProfile(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Super Admin profile: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyLoadedProfile(MySqlDataReader reader)
        {
            currentAdminUserId = Convert.ToInt32(reader["UserID"]);
            currentBarangayId = reader["BarangayIDNumber"]?.ToString() ?? "ADMIN-001";
            currentUsername = reader["Username"]?.ToString() ?? "superadmin";
            currentFullName = reader["FullName"]?.ToString() ?? "Super Admin";
            currentPhone = reader["Phone_Number"]?.ToString() ?? "N/A";

            UserSession.UserID = currentAdminUserId;
            UserSession.FullName = currentFullName;
            DispatcherSession.UserID = currentAdminUserId;
            DispatcherSession.FullName = currentFullName;

            RefreshProfileLabels();
        }

        private void RefreshProfileLabels()
        {
            if (lblHeroName != null)
                lblHeroName.Text = currentFullName.ToUpperInvariant();

            if (lblAdminId != null)
                lblAdminId.Text = $"ADMIN ID: {currentBarangayId}  (@{currentUsername})";

            if (lblAdminNameVal != null)
                lblAdminNameVal.Text = currentFullName;

            if (lblPhoneVal != null)
                lblPhoneVal.Text = string.IsNullOrWhiteSpace(currentPhone) ? "Not Set" : currentPhone;
        }

        private void PerformLogout()
        {
            var confirm = MessageBox.Show(
                "Are you sure you want to log out of the Super Admin portal?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            ClearActiveSessions();

            var roleSelection = new Form2();
            roleSelection.FormClosed += (s, e) => Application.Exit();
            roleSelection.Show();
            this.Hide();
        }

        private static void ClearActiveSessions()
        {
            UserSession.UserID = 0;
            UserSession.FullName = string.Empty;
            DispatcherSession.UserID = 0;
            DispatcherSession.FullName = string.Empty;
        }

        private void NavigateTo(Form targetForm)
        {
            targetForm.FormClosed += (s, e) => Application.Exit();
            targetForm.Show();
            this.Hide();
        }

        private static string HashPassword(string rawPassword)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawPassword));
            return Convert.ToHexString(bytes);
        }

        private static Button? FindButton(IEnumerable<Button> buttons, string text)
        {
            return buttons.FirstOrDefault(b => b.Text.Trim().Equals(text, StringComparison.OrdinalIgnoreCase));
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

        private void makeannouncement_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form13());
        }

        private void logout1_Click(object? sender, EventArgs e)
        {
            PerformLogout();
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

        private void manageaccsecurityadmin_Click(object? sender, EventArgs e)
        {
            NavigateTo(new Form12(currentAdminUserId));
        }

        private void Form11_Load(object? sender, EventArgs e)
        {
        }
    }
}