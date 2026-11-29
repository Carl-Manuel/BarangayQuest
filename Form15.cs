using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form15 : Form
    {
        private readonly string connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";
        private readonly FormResizer _resizer;

        private sealed class CouponCardBinding
        {
            public int SlotIndex { get; set; }
            public string ItemKey { get; set; } = "";
            public string DisplayName { get; set; } = "";
            public int ItemId { get; set; }
            public int CostPoints { get; set; }
            public int Stock { get; set; }
            public Label TitleLabel { get; set; } = null!;
            public Label? PointsLabel { get; set; }
            public Label? AvailabilityLabel { get; set; }
            public Control? CardBackground { get; set; }
            public Color OriginalTitleColor { get; set; }
            public Color OriginalTitleBackColor { get; set; }
        }

        private readonly List<CouponCardBinding> couponCards = new();
        private CouponCardBinding? selectedCoupon;

        private Control? btnEditCoupon;
        private Control? btnUpdate;

        // Ordered identically to Form28's CatalogDefinitions so ItemIDs align 1-to-1
        private static readonly (string Key, string Name, int DefaultPoints, int DefaultStock)[] DefaultCoupons =
        {
            ("5KG SACK OF RICE", "5kg Sack of Rice", 400, 30),
            ("1 TRAY OF EGGS", "1 Tray of Eggs", 300, 15),
            ("COOKING ESSENTIALS PACK", "Cooking Essentials Pack", 350, 18),
            ("INSTANT NOODLES AND SARDINES PACK", "Instant Noodles & Sardines Pack", 180, 40),
            ("P250 CASH ASSISTANCE", "₱250 Cash Assistance", 500, 10),
            ("P500 CASH ASSISTANCE", "₱500 Cash Assistance", 1000, 8),
            ("P1000 CASH ASSISTANCE", "₱1000 Cash Assistance", 2000, 5),
            ("FAMILY HYGIENE KIT", "Family Hygiene Kit", 250, 20),
            ("LAUNDRY N CLEANING PACK", "Laundry & Cleaning Pack", 200, 25),
            ("5-GALLON PURIFIED WATER REFILL STUB", "5-Gallon Purified Water Refill Stub", 100, 50)
        };

        public Form15()
        {
            InitializeComponent();
            BindInventoryControls();
            _resizer = new FormResizer(this);

            this.Load += async (s, e) => await InitializeAndLoadInventoryAsync();
        }

        private void BindInventoryControls()
        {
            var allControls = GetAllControls(this).ToList();
            var allLabels = allControls.OfType<Label>().ToList();
            var allPictureBoxes = allControls.OfType<PictureBox>().ToList();

            for (int i = 0; i < DefaultCoupons.Length; i++)
            {
                var item = DefaultCoupons[i];
                var titleLbl = allLabels.FirstOrDefault(l => NormalizeKey(l.Text) == item.Key);
                if (titleLbl == null) continue;

                Point titlePos = titleLbl.PointToScreen(Point.Empty);

                var pointsLbl = allLabels
                    .Where(l => l != titleLbl && l.Text.Trim().StartsWith("POINTS", StringComparison.OrdinalIgnoreCase))
                    .Select(l => new { Label = l, Pos = l.PointToScreen(Point.Empty) })
                    .Where(x => x.Pos.Y > titlePos.Y && x.Pos.Y - titlePos.Y < 110 && Math.Abs(x.Pos.X - titlePos.X) < 150)
                    .OrderBy(x => x.Pos.Y - titlePos.Y)
                    .Select(x => x.Label)
                    .FirstOrDefault();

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

                var binding = new CouponCardBinding
                {
                    SlotIndex = i,
                    ItemKey = item.Key,
                    DisplayName = item.Name,
                    CostPoints = item.DefaultPoints,
                    Stock = item.DefaultStock,
                    TitleLabel = titleLbl,
                    PointsLabel = pointsLbl,
                    AvailabilityLabel = availLbl,
                    CardBackground = bgControl,
                    OriginalTitleColor = titleLbl.ForeColor,
                    OriginalTitleBackColor = titleLbl.BackColor
                };

                couponCards.Add(binding);

                AttachSelectionHandler(titleLbl, binding);
                if (pointsLbl != null) AttachSelectionHandler(pointsLbl, binding);
                if (availLbl != null) AttachSelectionHandler(availLbl, binding);
                if (bgControl != null) AttachSelectionHandler(bgControl, binding);
            }

            btnUpdate = this.update;
            if (btnUpdate != null) btnUpdate.Cursor = Cursors.Hand;

            btnEditCoupon = allControls.FirstOrDefault(c =>
                c != btnUpdate &&
                (c.Name.Contains("edit", StringComparison.OrdinalIgnoreCase) ||
                 c.Text.Trim().Equals("EDIT COUPON", StringComparison.OrdinalIgnoreCase) ||
                 c.Text.Trim().Equals("EDIT INVENTORY", StringComparison.OrdinalIgnoreCase)));

            if (btnEditCoupon == null && btnUpdate != null)
            {
                Point updatePos = btnUpdate.PointToScreen(Point.Empty);
                btnEditCoupon = allControls
                    .Where(c => c != btnUpdate && (c is PictureBox || c is Button || c is Panel))
                    .Where(c => c.Width >= 110 && c.Width <= 320 && c.Height >= 28 && c.Height <= 90)
                    .Select(c => new { Ctrl = c, Pos = c.PointToScreen(Point.Empty) })
                    .Where(x => Math.Abs(x.Pos.Y - updatePos.Y) < 30 && x.Pos.X < updatePos.X)
                    .OrderByDescending(x => x.Pos.X)
                    .Select(x => x.Ctrl)
                    .FirstOrDefault();
            }

            if (btnEditCoupon != null)
            {
                btnEditCoupon.Cursor = Cursors.Hand;
                btnEditCoupon.Click += async (s, e) => await OpenEditCouponDialogAsync();
            }
        }

        private void AttachSelectionHandler(Control ctrl, CouponCardBinding binding)
        {
            ctrl.Cursor = Cursors.Hand;
            ctrl.Click += (s, e) => SelectCouponCard(binding);
            ctrl.DoubleClick += async (s, e) =>
            {
                SelectCouponCard(binding);
                await OpenEditCouponDialogAsync();
            };
        }

        private void SelectCouponCard(CouponCardBinding target)
        {
            selectedCoupon = target;

            foreach (var card in couponCards)
            {
                bool isSelected = card == target;
                card.TitleLabel.ForeColor = isSelected ? Color.White : card.OriginalTitleColor;
                card.TitleLabel.BackColor = isSelected
                    ? Color.FromArgb(145, 55, 12)
                    : card.OriginalTitleBackColor;
            }
        }

        private async Task InitializeAndLoadInventoryAsync()
        {
            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM Shop_Items;", conn);
                long existingCount = Convert.ToInt64(await countCmd.ExecuteScalarAsync());
                if (existingCount == 0)
                {
                    foreach (var item in DefaultCoupons)
                    {
                        using var seedCmd = new MySqlCommand(
                            "INSERT INTO Shop_Items (ItemName, CostPoints, Stock) VALUES (@name, @pts, @stock);", conn);
                        seedCmd.Parameters.AddWithValue("@name", item.Name);
                        seedCmd.Parameters.AddWithValue("@pts", item.DefaultPoints);
                        seedCmd.Parameters.AddWithValue("@stock", item.DefaultStock);
                        await seedCmd.ExecuteNonQueryAsync();
                    }
                }

                await LoadInventoryFromDatabaseAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize shop inventory: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadInventoryFromDatabaseAsync()
        {
            try
            {
                using var conn = new MySqlConnection(connString);
                await conn.OpenAsync();

                var dbRows = new List<(int ItemId, string Name, int Cost, int Stock)>();
                using (var cmd = new MySqlCommand("SELECT ItemID, ItemName, CostPoints, Stock FROM Shop_Items ORDER BY ItemID ASC;", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        dbRows.Add((
                            Convert.ToInt32(reader["ItemID"]),
                            reader["ItemName"]?.ToString() ?? "",
                            Convert.ToInt32(reader["CostPoints"]),
                            Convert.ToInt32(reader["Stock"])
                        ));
                    }
                }

                foreach (var card in couponCards)
                {
                    var match = card.ItemId > 0
                        ? dbRows.FirstOrDefault(r => r.ItemId == card.ItemId)
                        : dbRows.FirstOrDefault(r => NormalizeKey(r.Name) == card.ItemKey);

                    if (match.ItemId == 0 && card.SlotIndex < dbRows.Count)
                    {
                        match = dbRows[card.SlotIndex];
                    }

                    if (match.ItemId > 0)
                    {
                        card.ItemId = match.ItemId;
                        card.DisplayName = match.Name;
                        card.ItemKey = NormalizeKey(match.Name);
                        card.CostPoints = match.Cost;
                        card.Stock = match.Stock;
                    }

                    RefreshCardLabels(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory items: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RefreshCardLabels(CouponCardBinding card)
        {
            if (card.TitleLabel != null)
                card.TitleLabel.Text = WrapTicketTitle(card.DisplayName.ToUpperInvariant());

            if (card.PointsLabel != null)
                card.PointsLabel.Text = $"{card.CostPoints} PTS";

            if (card.AvailabilityLabel != null)
            {
                if (card.Stock > 0)
                {
                    card.AvailabilityLabel.Text = $"STOCK: {card.Stock}";
                    card.AvailabilityLabel.ForeColor = Color.DarkGreen;
                }
                else
                {
                    card.AvailabilityLabel.Text = "OUT OF STOCK";
                    card.AvailabilityLabel.ForeColor = Color.Firebrick;
                }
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

        private async Task OpenEditCouponDialogAsync()
        {
            if (selectedCoupon == null)
            {
                MessageBox.Show("Click on a coupon ticket first before clicking EDIT INVENTORY.", "No Coupon Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new Form
            {
                Text = $"Edit Coupon — {selectedCoupon.DisplayName}",
                Size = new Size(420, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(45, 25, 12),
                ForeColor = Color.White
            };

            var lblNameTitle = new Label { Text = "Reward Item:", Left = 20, Top = 24, Width = 130, ForeColor = Color.Gold };
            var txtItemName = new TextBox
            {
                Text = selectedCoupon.DisplayName,
                Left = 155,
                Top = 21,
                Width = 220,
                MaxLength = 100,
                BackColor = Color.FromArgb(30, 16, 8),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font(this.Font, FontStyle.Bold)
            };

            var lblPts = new Label { Text = "Points Required:", Left = 20, Top = 68, Width = 130, ForeColor = Color.Gold };
            var numPts = new NumericUpDown
            {
                Left = 155,
                Top = 65,
                Width = 220,
                Minimum = 1,
                Maximum = 100000,
                Increment = 10,
                Value = Math.Max(1, selectedCoupon.CostPoints)
            };

            var lblStock = new Label { Text = "Available Stock:", Left = 20, Top = 112, Width = 130, ForeColor = Color.Gold };
            var numStock = new NumericUpDown
            {
                Left = 155,
                Top = 109,
                Width = 220,
                Minimum = 0,
                Maximum = 10000,
                Value = Math.Max(0, selectedCoupon.Stock)
            };

            var btnSave = new Button
            {
                Text = "SAVE COUPON",
                Left = 155,
                Top = 165,
                Width = 130,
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
                Top = 165,
                Width = 80,
                Height = 36,
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnCancel.Click += (s, e) => dlg.DialogResult = DialogResult.Cancel;
            btnSave.Click += async (s, e) =>
            {
                string updatedName = txtItemName.Text.Trim();
                if (string.IsNullOrWhiteSpace(updatedName))
                {
                    MessageBox.Show("Please enter a reward item name.", "Invalid Item Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemName.Focus();
                    return;
                }

                try
                {
                    using var conn = new MySqlConnection(connString);
                    await conn.OpenAsync();

                    if (selectedCoupon.ItemId > 0)
                    {
                        using var cmd = new MySqlCommand(
                            "UPDATE Shop_Items SET ItemName = @name, CostPoints = @pts, Stock = @stock WHERE ItemID = @id;", conn);
                        cmd.Parameters.AddWithValue("@name", updatedName);
                        cmd.Parameters.AddWithValue("@pts", (int)numPts.Value);
                        cmd.Parameters.AddWithValue("@stock", (int)numStock.Value);
                        cmd.Parameters.AddWithValue("@id", selectedCoupon.ItemId);
                        await cmd.ExecuteNonQueryAsync();
                    }
                    else
                    {
                        using var insCmd = new MySqlCommand(
                            "INSERT INTO Shop_Items (ItemName, CostPoints, Stock) VALUES (@name, @pts, @stock); SELECT LAST_INSERT_ID();", conn);
                        insCmd.Parameters.AddWithValue("@name", updatedName);
                        insCmd.Parameters.AddWithValue("@pts", (int)numPts.Value);
                        insCmd.Parameters.AddWithValue("@stock", (int)numStock.Value);
                        selectedCoupon.ItemId = Convert.ToInt32(await insCmd.ExecuteScalarAsync());
                    }

                    selectedCoupon.DisplayName = updatedName;
                    selectedCoupon.ItemKey = NormalizeKey(updatedName);
                    selectedCoupon.CostPoints = (int)numPts.Value;
                    selectedCoupon.Stock = (int)numStock.Value;
                    RefreshCardLabels(selectedCoupon);

                    dlg.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating coupon: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.Controls.AddRange(new Control[] { lblNameTitle, txtItemName, lblPts, numPts, lblStock, numStock, btnSave, btnCancel });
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
                .Replace("₱", "P")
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

        private async void update_Click(object sender, EventArgs e)
        {
            if (update != null) update.Enabled = false;
            try
            {
                await LoadInventoryFromDatabaseAsync();
                MessageBox.Show("Redemption shop inventory has been updated and synced.", "Inventory Synced", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (update != null) update.Enabled = true;
            }
        }

        private void toolinventory_Click(object sender, EventArgs e)
        {
            Form27 nextForm = new Form27();
            nextForm.FormClosed += (s, args) => Application.Exit();
            nextForm.Show();
            this.Hide();
        }

        private void button45_Click(object sender, EventArgs e)
        {
            X X = new X();
            X.FormClosed += (s, args) => this.Close();
            X.Show();
            this.Hide();
        }

        private void button44_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.FormClosed += (s, args) => this.Close();
            form11.Show();
            this.Hide();
        }

        private void button43_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.FormClosed += (s, args) => this.Close();
            form14.Show();
            this.Hide();
        }

        private void button42_Click(object sender, EventArgs e)
        {
            Form24 form24 = new Form24();
            form24.FormClosed += (s, args) => this.Close();
            form24.Show();
            this.Hide();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Form29 form29 = new Form29();
            form29.FormClosed += (s, args) => this.Close();
            form29.Show();
            this.Hide();
        }

        private void Form15_Load(object sender, EventArgs e)
        {

        }
    }
}