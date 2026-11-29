using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form27 : Form
    {
        private readonly string _connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";
        private readonly FormResizer _resizer;

        private sealed class ToolCardBinding
        {
            public int SlotIndex { get; set; }
            public string ItemKey { get; set; } = "";
            public string DisplayName { get; set; } = "";
            public string DefaultCategory { get; set; } = "HandTool";
            public int ToolID { get; set; }
            public string AssetTagID { get; set; } = "";
            public string ConditionStatus { get; set; } = "Good"; // 'Good' = Available, 'Damaged' = Unavailable
            public int? AssignedQuestID { get; set; }
            public string AssignedQuestTitle { get; set; } = "";

            public Label TitleLabel { get; set; } = null!;
            public Label? AvailabilityLabel { get; set; }
            public Control? CardBackground { get; set; }
            public Color OriginalTitleColor { get; set; }
            public Color OriginalTitleBackColor { get; set; }
        }

        private readonly List<ToolCardBinding> toolCards = new();
        private ToolCardBinding? selectedTool;

        private Control? btnUpdate;
        private bool _isSaving = false;

        private static readonly (string Key, string Name, string Category)[] DefaultTools =
        {
            ("BROOMSTICK AND DUSTPAN", "BROOMSTICK AND DUSTPAN", "HandTool"),
            ("UMBRELLA / RAINCOAT", "UMBRELLA / RAINCOAT", "HandTool"),
            ("HAMMER, PLIERS AND SCREWDRIVERS SET", "HAMMER, PLIERS AND SCREWDRIVERS SET", "HandTool"),
            ("SHOVEL / RAKE", "SHOVEL / RAKE", "HandTool"),
            ("REFLECTORIZED VEST", "REFLECTORIZED VEST", "HandTool"),
            ("BOLO / GRASS CUTTER AND PRUNING SHEARS", "BOLO / GRASS CUTTER AND PRUNING SHEARS", "HandTool"),
            ("WHEELBARROW", "WHEELBARROW", "HeavyEquipment"),
            ("WHISTLE", "WHISTLE", "HandTool"),
            ("PAINTBRUSH, ROLLER AND BUCKET", "PAINTBRUSH, ROLLER AND BUCKET", "HandTool")
        };

        public Form27()
        {
            InitializeComponent();
            BindInventoryControls();
            _resizer = new FormResizer(this);
        }

        private async void Form27_Load(object sender, EventArgs e)
        {
            await InitializeAndLoadInventoryAsync();
        }

        private void BindInventoryControls()
        {
            var allControls = GetAllControls(this).ToList();
            var allLabels = allControls.OfType<Label>().ToList();
            var allPictureBoxes = allControls.OfType<PictureBox>().ToList();

            for (int i = 0; i < DefaultTools.Length; i++)
            {
                var item = DefaultTools[i];
                var titleLbl = allLabels.FirstOrDefault(l => NormalizeKey(l.Text) == item.Key);
                if (titleLbl == null) continue;

                Point titlePos = titleLbl.PointToScreen(Point.Empty);

                var availLbl = allLabels
                    .Where(l => l != titleLbl && l.Text.Trim().StartsWith("AVAILABILITY", StringComparison.OrdinalIgnoreCase))
                    .Select(l => new { Label = l, Pos = l.PointToScreen(Point.Empty) })
                    .Where(x => x.Pos.Y > titlePos.Y && x.Pos.Y - titlePos.Y < 110 && x.Pos.X >= titlePos.X - 60 && x.Pos.X - titlePos.X < 260)
                    .OrderBy(x => x.Pos.Y - titlePos.Y)
                    .Select(x => x.Label)
                    .FirstOrDefault();

                Control? bgControl = null;
                if (titleLbl.Parent is Panel pnl && pnl.Width < 380 && pnl.Height < 170)
                {
                    bgControl = pnl;
                }
                else
                {
                    Rectangle titleRect = new Rectangle(titlePos, titleLbl.Size);
                    bgControl = allPictureBoxes
                        .Where(pb => pb.Width >= 140 && pb.Width <= 380 && pb.Height >= 55 && pb.Height <= 160)
                        .FirstOrDefault(pb =>
                        {
                            Rectangle pbRect = new Rectangle(pb.PointToScreen(Point.Empty), pb.Size);
                            return pbRect.IntersectsWith(titleRect);
                        });
                }

                var binding = new ToolCardBinding
                {
                    SlotIndex = i,
                    ItemKey = item.Key,
                    DisplayName = item.Name,
                    DefaultCategory = item.Category,
                    TitleLabel = titleLbl,
                    AvailabilityLabel = availLbl,
                    CardBackground = bgControl,
                    OriginalTitleColor = titleLbl.ForeColor,
                    OriginalTitleBackColor = titleLbl.BackColor
                };

                toolCards.Add(binding);

                AttachSelectionHandler(titleLbl, binding);
                if (availLbl != null) AttachSelectionHandler(availLbl, binding);
                if (bgControl != null) AttachSelectionHandler(bgControl, binding);
            }

            var editCtrl = allControls.FirstOrDefault(c =>
                c.Name.Equals("editinventory", StringComparison.OrdinalIgnoreCase));
            if (editCtrl != null)
            {
                editCtrl.Cursor = Cursors.Hand;
            }

            btnUpdate = allControls.FirstOrDefault(c =>
                c.Name.Equals("update", StringComparison.OrdinalIgnoreCase));
            if (btnUpdate != null)
            {
                btnUpdate.Cursor = Cursors.Hand;
            }
        }

        private void AttachSelectionHandler(Control ctrl, ToolCardBinding binding)
        {
            ctrl.Cursor = Cursors.Hand;
            ctrl.Click += (s, e) => SelectToolCard(binding);
            ctrl.DoubleClick += async (s, e) =>
            {
                SelectToolCard(binding);
                await OpenEditToolDialogAsync();
            };
        }

        private void SelectToolCard(ToolCardBinding target)
        {
            selectedTool = target;

            foreach (var card in toolCards)
            {
                bool isSelected = card == target;
                card.TitleLabel.ForeColor = isSelected ? Color.White : card.OriginalTitleColor;
                card.TitleLabel.BackColor = isSelected
                    ? Color.FromArgb(145, 55, 12)
                    : card.OriginalTitleBackColor;
            }
        }

        private static bool IsToolAvailable(string conditionStatus)
        {
            return conditionStatus.Equals("Good", StringComparison.OrdinalIgnoreCase) ||
                   conditionStatus.Equals("Available", StringComparison.OrdinalIgnoreCase);
        }

        private async Task InitializeAndLoadInventoryAsync()
        {
            try
            {
                using var conn = new MySqlConnection(_connString);
                await conn.OpenAsync();

                using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM Tool_Items;", conn);
                long existingCount = Convert.ToInt64(await countCmd.ExecuteScalarAsync());
                if (existingCount == 0)
                {
                    for (int i = 0; i < DefaultTools.Length; i++)
                    {
                        var item = DefaultTools[i];
                        string tag = $"BQ-TOOL-{(i + 1):D3}";

                        using var seedCmd = new MySqlCommand(
                            @"INSERT IGNORE INTO Tool_Items (AssetTagID, ToolName, Category, ConditionStatus, AssignedQuestID)
                              VALUES (@tag, @name, @cat, 'Good', NULL);", conn);
                        seedCmd.Parameters.AddWithValue("@tag", tag);
                        seedCmd.Parameters.AddWithValue("@name", item.Name);
                        seedCmd.Parameters.AddWithValue("@cat", item.Category);
                        await seedCmd.ExecuteNonQueryAsync();
                    }
                }

                await LoadInventoryFromDatabaseAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize tool inventory: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadInventoryFromDatabaseAsync()
        {
            try
            {
                using var conn = new MySqlConnection(_connString);
                await conn.OpenAsync();

                string sql = @"
                    SELECT 
                        t.ToolID,
                        COALESCE(t.AssetTagID, CONCAT('BQ-TOOL-', LPAD(t.ToolID, 3, '0'))) AS AssetTagID,
                        t.ToolName,
                        COALESCE(t.ConditionStatus, 'Good') AS ConditionStatus,
                        t.AssignedQuestID,
                        COALESCE(q.Title, '') AS QuestTitle
                    FROM Tool_Items t
                    LEFT JOIN Quests q ON t.AssignedQuestID = q.QuestID
                    ORDER BY t.ToolID ASC;";

                var dbRows = new List<(int ToolID, string Tag, string Name, string Status, int? QuestId, string QuestTitle)>();

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        dbRows.Add((
                            Convert.ToInt32(reader["ToolID"]),
                            reader["AssetTagID"]?.ToString() ?? "",
                            reader["ToolName"]?.ToString() ?? "",
                            reader["ConditionStatus"]?.ToString() ?? "Good",
                            reader["AssignedQuestID"] == DBNull.Value ? null : Convert.ToInt32(reader["AssignedQuestID"]),
                            reader["QuestTitle"]?.ToString() ?? ""
                        ));
                    }
                }

                for (int i = 0; i < toolCards.Count; i++)
                {
                    var card = toolCards[i];

                    // Match by already-bound ToolID first (preserves renamed items), then by name, then by slot order
                    var match = card.ToolID > 0
                        ? dbRows.FirstOrDefault(r => r.ToolID == card.ToolID)
                        : dbRows.FirstOrDefault(r => NormalizeKey(r.Name) == card.ItemKey);

                    if (match.ToolID == 0 && i < dbRows.Count)
                    {
                        match = dbRows[i];
                    }

                    if (match.ToolID > 0)
                    {
                        card.ToolID = match.ToolID;
                        card.AssetTagID = match.Tag;
                        card.DisplayName = match.Name;
                        card.ItemKey = NormalizeKey(match.Name);
                        card.ConditionStatus = match.Status;
                        card.AssignedQuestID = match.QuestId;
                        card.AssignedQuestTitle = match.QuestTitle;
                    }

                    RefreshCardLabels(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tool inventory: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RefreshCardLabels(ToolCardBinding card)
        {
            if (card.TitleLabel != null)
            {
                card.TitleLabel.Text = WrapTicketTitle(card.DisplayName.ToUpperInvariant());
            }

            if (card.AvailabilityLabel == null) return;

            if (card.AssignedQuestID.HasValue)
            {
                card.AvailabilityLabel.Text = $"IN USE (Q#{card.AssignedQuestID})";
                card.AvailabilityLabel.ForeColor = Color.DarkGoldenrod;
            }
            else if (IsToolAvailable(card.ConditionStatus))
            {
                card.AvailabilityLabel.Text = "AVAILABLE";
                card.AvailabilityLabel.ForeColor = Color.DarkGreen;
            }
            else
            {
                card.AvailabilityLabel.Text = "UNAVAILABLE";
                card.AvailabilityLabel.ForeColor = Color.Firebrick;
            }
        }

        private static string WrapTicketTitle(string title)
        {
            if (title.Length <= 22 || !title.Contains(' '))
                return title;

            int mid = title.Length / 2;
            int splitIndex = -1;
            int bestDist = int.MaxValue;

            for (int i = 0; i < title.Length; i++)
            {
                if (title[i] == ' ')
                {
                    int dist = Math.Abs(i - mid);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        splitIndex = i;
                    }
                }
            }

            return splitIndex > 0
                ? title.Substring(0, splitIndex) + Environment.NewLine + title.Substring(splitIndex + 1)
                : title;
        }

        private async Task OpenEditToolDialogAsync()
        {
            if (selectedTool == null)
            {
                MessageBox.Show("Click on a tool ticket first before clicking EDIT INVENTORY.", "No Tool Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedTool.AssignedQuestID.HasValue)
            {
                MessageBox.Show(
                    $"'{selectedTool.DisplayName}' is currently assigned to active Quest #{selectedTool.AssignedQuestID} ({selectedTool.AssignedQuestTitle}).\n\nComplete or cancel that quest before editing this tool.",
                    "Tool In Use",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var dlg = new Form
            {
                Text = $"Edit Tool — {selectedTool.DisplayName}",
                Size = new Size(430, 230),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(45, 25, 12),
                ForeColor = Color.White
            };

            var lblToolTitle = new Label
            {
                Text = "Tool Item:",
                Left = 20,
                Top = 26,
                Width = 110,
                ForeColor = Color.Gold
            };

            var txtToolName = new TextBox
            {
                Text = selectedTool.DisplayName,
                Left = 135,
                Top = 22,
                Width = 255,
                MaxLength = 100,
                BackColor = Color.FromArgb(30, 16, 8),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font(this.Font, FontStyle.Bold)
            };

            var lblStatusTitle = new Label
            {
                Text = "Availability:",
                Left = 20,
                Top = 74,
                Width = 110,
                ForeColor = Color.Gold
            };

            var cmbStatus = new ComboBox
            {
                Left = 135,
                Top = 70,
                Width = 255,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(30, 16, 8),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(this.Font, FontStyle.Bold)
            };
            cmbStatus.Items.AddRange(new object[] { "AVAILABLE", "UNAVAILABLE" });
            cmbStatus.SelectedIndex = IsToolAvailable(selectedTool.ConditionStatus) ? 0 : 1;

            var btnSave = new Button
            {
                Text = "SAVE TOOL",
                Left = 135,
                Top = 125,
                Width = 150,
                Height = 36,
                BackColor = Color.ForestGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            var btnCancel = new Button
            {
                Text = "CANCEL",
                Left = 295,
                Top = 125,
                Width = 95,
                Height = 36,
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnCancel.Click += (s, e) => dlg.DialogResult = DialogResult.Cancel;
            btnSave.Click += async (s, e) =>
            {
                string updatedName = txtToolName.Text.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(updatedName))
                {
                    MessageBox.Show("Please enter a tool item name.", "Invalid Tool Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtToolName.Focus();
                    return;
                }

                string dbCondition = cmbStatus.SelectedIndex == 0 ? "Good" : "Damaged";

                try
                {
                    using var conn = new MySqlConnection(_connString);
                    await conn.OpenAsync();

                    if (selectedTool.ToolID > 0)
                    {
                        using var cmd = new MySqlCommand(
                            "UPDATE Tool_Items SET ToolName = @name, ConditionStatus = @status WHERE ToolID = @tid;", conn);
                        cmd.Parameters.AddWithValue("@name", updatedName);
                        cmd.Parameters.AddWithValue("@status", dbCondition);
                        cmd.Parameters.AddWithValue("@tid", selectedTool.ToolID);
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        string uniqueTag = $"BQ-TOOL-{(selectedTool.SlotIndex + 1):D3}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
                        using var insCmd = new MySqlCommand(
                            @"INSERT IGNORE INTO Tool_Items (AssetTagID, ToolName, Category, ConditionStatus, AssignedQuestID)
                              VALUES (@tag, @name, @cat, @status, NULL);
                              SELECT LAST_INSERT_ID();", conn);
                        insCmd.Parameters.AddWithValue("@tag", uniqueTag);
                        insCmd.Parameters.AddWithValue("@name", updatedName);
                        insCmd.Parameters.AddWithValue("@cat", selectedTool.DefaultCategory);
                        insCmd.Parameters.AddWithValue("@status", dbCondition);
                        selectedTool.ToolID = Convert.ToInt32(await insCmd.ExecuteScalarAsync());
                    }

                    selectedTool.DisplayName = updatedName;
                    selectedTool.ItemKey = NormalizeKey(updatedName);
                    selectedTool.ConditionStatus = dbCondition;
                    RefreshCardLabels(selectedTool);

                    dlg.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating tool: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.Controls.AddRange(new Control[] { lblToolTitle, txtToolName, lblStatusTitle, cmbStatus, btnSave, btnCancel });
            dlg.ShowDialog(this);
        }

        private void NavigateTo(Form targetForm)
        {
            targetForm.FormClosed += (s, e) => this.Close();
            targetForm.Show();
            this.Hide();
        }

        private static string NormalizeKey(string text)
        {
            return string.Join(" ", text
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                .ToUpperInvariant();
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

        // =========================================================================
        // DESIGNER EVENT HANDLERS
        // =========================================================================

        private async void editinventory_Click(object sender, EventArgs e)
        {
            await OpenEditToolDialogAsync();
        }

        private async void update_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;
            _isSaving = true;
            if (btnUpdate != null) btnUpdate.Enabled = false;

            try
            {
                await LoadInventoryFromDatabaseAsync();
                MessageBox.Show("Tool inventory has been updated and synced.", "Inventory Synced", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (btnUpdate != null) btnUpdate.Enabled = true;
                _isSaving = false;
            }
        }

        private void goodsinventory_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form15());
        }

        private void button45_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form16());
        }

        private void button44_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form15());
        }

        private void button43_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form14());
        }

        private void button42_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form24());
        }

        private void codeverifier_Click(object sender, EventArgs e)
        {
            NavigateTo(new Form29());
        }
    }
}