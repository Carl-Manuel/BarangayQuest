using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form14 : Form
    {
        private readonly string connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";
        private readonly FormResizer _resizer;

        private DataGridView? dgvUsers;
        private DataGridView? dgvDispatchers;
        private Control? btnBack;
        private Control? btnNext;
        private Control? btnSuspend;
        private Control? btnModify;
        private Control? btnUpdate;

        private int currentPage = 0;
        private const int PageSize = 10;
        private int totalUsersCount = 0;

        public Form14()
        {
            InitializeComponent();
            BindUserManagementControls();
            _resizer = new FormResizer(this);

            this.Load += async (s, e) => await RefreshAllTablesAsync();
        }

        private void BindUserManagementControls()
        {
            var allControls = GetAllControls(this).ToList();

            // Locate the two DataGridViews (Left = Registered Users, Right = Registered Dispatchers)
            var grids = allControls
                .OfType<DataGridView>()
                .OrderBy(g => g.PointToScreen(Point.Empty).X)
                .ToList();

            if (grids.Count >= 1)
            {
                dgvUsers = grids[0];
                ConfigureGridDefaults(dgvUsers);
                if (dgvUsers.Columns.Count == 3)
                {
                    dgvUsers.Columns.Add("colStatus", "STATUS");
                }
                dgvUsers.SelectionChanged += (s, e) =>
                {
                    if (dgvUsers.SelectedRows.Count > 0 && dgvDispatchers != null)
                        dgvDispatchers.ClearSelection();
                };
            }

            if (grids.Count >= 2)
            {
                dgvDispatchers = grids[1];
                ConfigureGridDefaults(dgvDispatchers);
                if (dgvDispatchers.Columns.Count >= 3)
                {
                    dgvDispatchers.Columns[1].HeaderText = "DEPARTMENT ROLE";
                    dgvDispatchers.Columns[2].HeaderText = "ASSIGNED ZONE";
                }
                dgvDispatchers.SelectionChanged += (s, e) =>
                {
                    if (dgvDispatchers.SelectedRows.Count > 0 && dgvUsers != null)
                        dgvUsers.ClearSelection();
                };
            }

            // Bind the Designer-wired graphic buttons directly
            btnBack = this.backbutton3;
            btnNext = this.next;
            btnSuspend = this.suspendacc;
            btnUpdate = this.updatebutt;

            if (btnBack != null) btnBack.Cursor = Cursors.Hand;
            if (btnNext != null) btnNext.Cursor = Cursors.Hand;
            if (btnSuspend != null) btnSuspend.Cursor = Cursors.Hand;
            if (btnUpdate != null) btnUpdate.Cursor = Cursors.Hand;

            // Locate MODIFY USER PROFILE (by Name, Text, or directly to the right of 'suspendacc')
            btnModify = allControls.FirstOrDefault(c =>
                c != btnSuspend && c != btnUpdate && c != btnBack && c != btnNext &&
                (c.Name.Contains("modify", StringComparison.OrdinalIgnoreCase) ||
                 c.Text.Trim().Equals("MODIFY USER PROFILE", StringComparison.OrdinalIgnoreCase)));

            if (btnModify == null && btnSuspend != null)
            {
                Point suspendPos = btnSuspend.PointToScreen(Point.Empty);
                btnModify = allControls
                    .Where(c => c != btnSuspend && c != btnUpdate && (c is PictureBox || c is Button || c is Panel))
                    .Where(c => c.Width >= 110 && c.Width <= 320 && c.Height >= 25 && c.Height <= 85)
                    .Select(c => new { Ctrl = c, Pos = c.PointToScreen(Point.Empty) })
                    .Where(x => Math.Abs(x.Pos.Y - suspendPos.Y) < 35 && x.Pos.X > suspendPos.X)
                    .OrderBy(x => x.Pos.X)
                    .Select(x => x.Ctrl)
                    .FirstOrDefault();
            }

            if (btnModify != null)
            {
                btnModify.Cursor = Cursors.Hand;
                if (btnModify != this.label3)
                {
                    btnModify.Click += (s, e) => OpenForm26WithSelection();
                }
            }

            // Wire the left sidebar icons (1st = Admin Dashboard, 2nd = Inventory Management)
            var sidebarIcons = allControls
                .OfType<PictureBox>()
                .Where(p => p.Left < 100 && p.Top > 120 && p.Width < 90)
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
        }

        private void OpenForm26WithSelection()
        {
            int? selectedId = GetSelectedUserId(out _);
            Form26 nextForm = selectedId.HasValue ? new Form26(selectedId.Value) : new Form26();
            nextForm.FormClosed += (s, args) => Application.Exit();
            nextForm.Show();
            this.Hide();
        }

        private static void ConfigureGridDefaults(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
        }

        private async Task RefreshAllTablesAsync()
        {
            await LoadRegisteredUsersAsync();
            await LoadRegisteredDispatchersAsync();
        }

        private async Task LoadRegisteredUsersAsync()
        {
            if (dgvUsers == null) return;

            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                using (var countCmd = new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Role <> 'LGUDispatcher';", conn))
                {
                    totalUsersCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
                }

                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns[0].HeaderText = $"USERS ({totalUsersCount})";
                }

                string sql = @"
                    SELECT 
                        u.UserID,
                        u.FullName,
                        u.Username,
                        u.Role,
                        COALESCE(cw.AccountStatus, 'Active') AS AccountStatus,
                        (
                            SELECT COUNT(*)
                            FROM Quest_Memberships qm
                            INNER JOIN Quests q ON qm.QuestID = q.QuestID
                            WHERE qm.WorkerID = cw.WorkerID
                              AND qm.Status = 'Joined'
                              AND q.Status IN ('Upcoming', 'Active')
                        ) AS ActiveQuests
                    FROM Users u
                    LEFT JOIN Citizen_Worker cw ON u.UserID = cw.UserID
                    WHERE u.Role <> 'LGUDispatcher'
                    ORDER BY u.UserID DESC
                    LIMIT @limit OFFSET @offset;";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", PageSize);
                cmd.Parameters.AddWithValue("@offset", currentPage * PageSize);

                dgvUsers.Rows.Clear();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    int userId = Convert.ToInt32(reader["UserID"]);
                    string displayUser = $"{reader["FullName"]} (@{reader["Username"]})";
                    int activeQuests = Convert.ToInt32(reader["ActiveQuests"]);
                    string role = reader["Role"]?.ToString() ?? "";
                    string status = reader["AccountStatus"]?.ToString() ?? "Active";

                    int rowIndex = dgvUsers.Rows.Add(displayUser, activeQuests, role, status);
                    var row = dgvUsers.Rows[rowIndex];
                    row.Tag = userId;

                    if (status.Equals("Suspended", StringComparison.OrdinalIgnoreCase))
                    {
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                }

                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading registered users: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadRegisteredDispatchersAsync()
        {
            if (dgvDispatchers == null) return;

            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                string sql = @"
                    SELECT 
                        u.UserID,
                        u.FullName,
                        u.Username,
                        COALESCE(d.DepartmentRole, 'Unassigned') AS DepartmentRole,
                        COALESCE(d.AssignedZone, u.Zone) AS AssignedZone
                    FROM Users u
                    LEFT JOIN LGU_Dispatcher d ON u.UserID = d.UserID
                    WHERE u.Role = 'LGUDispatcher'
                    ORDER BY u.UserID DESC;";

                using var cmd = new MySqlCommand(sql, conn);
                dgvDispatchers.Rows.Clear();

                int count = 0;
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    count++;
                    int userId = Convert.ToInt32(reader["UserID"]);
                    string displayDispatcher = $"{reader["FullName"]} (@{reader["Username"]})";
                    string deptRole = reader["DepartmentRole"]?.ToString() ?? "";
                    string zone = reader["AssignedZone"]?.ToString() ?? "";

                    int rowIndex = dgvDispatchers.Rows.Add(displayDispatcher, deptRole, zone);
                    dgvDispatchers.Rows[rowIndex].Tag = userId;
                }

                if (dgvDispatchers.Columns.Count > 0)
                {
                    dgvDispatchers.Columns[0].HeaderText = $"DISPATCHERS ({count})";
                }

                dgvDispatchers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dispatchers: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedUserId(out bool isDispatcherGrid)
        {
            isDispatcherGrid = false;

            if (dgvUsers != null && dgvUsers.SelectedRows.Count > 0 && dgvUsers.SelectedRows[0].Tag is int uid)
            {
                return uid;
            }

            if (dgvDispatchers != null && dgvDispatchers.SelectedRows.Count > 0 && dgvDispatchers.SelectedRows[0].Tag is int did)
            {
                isDispatcherGrid = true;
                return did;
            }

            return null;
        }

        private void NavigateTo(Form targetForm)
        {
            targetForm.FormClosed += (s, e) => this.Close();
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

        // Designer-bound click handlers for the graphic buttons
        private async void suspendacc_Click(object sender, EventArgs e)
        {
            var suspendForm = new Form25();
            suspendForm.Show();
            this.Hide();
        }

        private async void updatebutt_Click(object sender, EventArgs e)
        {
            if (updatebutt != null) updatebutt.Enabled = false;
            try
            {
                await RefreshAllTablesAsync();
                MessageBox.Show("User and Dispatcher records have been updated.", "Synced", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (updatebutt != null) updatebutt.Enabled = true;
            }
        }

        private async void backbutton3_Click(object sender, EventArgs e)
        {
            X X = new X();
            X.FormClosed += (s, args) => this.Close();
            X.Show();
            this.Hide();
        }

        private async void next_Click(object sender, EventArgs e)
        {
            if ((currentPage + 1) * PageSize < totalUsersCount)
            {
                currentPage++;
                await LoadRegisteredUsersAsync();
            }
            else
            {
                MessageBox.Show("You are already on the last page of registered users.", "End of List", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            OpenForm26WithSelection();
        }

        private void admindashboard3_Click(object sender, EventArgs e)
        {
            X X = new X();
            X.FormClosed += (s, args) => this.Close();
            X.Show();
            this.Hide();
        }

        private void adminprofile_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.FormClosed += (s, args) => this.Close();
            form11.Show();
            this.Hide();
        }

        private void inventorymanagement3_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.FormClosed += (s, args) => this.Close();
            form15.Show();
            this.Hide();
        }

        private void questmapdispatcher3_Click(object sender, EventArgs e)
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

        private void modifyuserprofile1_Click(object sender, EventArgs e)
        {

        }

        private void Form14_Load(object sender, EventArgs e)
        {

        }
    }
}