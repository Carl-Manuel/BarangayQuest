using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form28 : Form
    {
        private readonly string _connString = "Server=localhost;Database=barangayquest_db;User ID=root;Password=Chickensalad123_;";
        private readonly FormResizer _resizer;

        private enum ShopCategory
        {
            FoodStaples,
            CashStipend,
            HouseholdEssentials
        }

        private sealed class ShopItem
        {
            public int SlotOrder { get; set; }
            public string ItemKey { get; set; } = "";
            public string DisplayName { get; set; } = "";
            public string Description { get; set; } = "";
            public int ItemId { get; set; }
            public int CostPoints { get; set; }
            public int Stock { get; set; }
            public ShopCategory Category { get; set; }
            public Image? Icon { get; set; }
        }

        private sealed class TicketSlot
        {
            public int SlotIndex { get; set; }
            public Control? TicketBackground { get; set; }
            public PictureBox? IconBox { get; set; }
            public Label TitleLabel { get; set; } = null!;
            public Label? PointsLabel { get; set; }
            public Label? AvailabilityLabel { get; set; }
            public Color OriginalTitleColor { get; set; }
            public Color OriginalTitleBackColor { get; set; }
            public ShopItem? CurrentItem { get; set; }
        }

        private static readonly (string Key, string DefaultName, string Description, int DefaultPoints, int DefaultStock, ShopCategory Category)[] CatalogDefinitions =
        {
            ("5KG SACK OF RICE", "5kg Sack of Rice", "5 kilograms of well-milled white rice for household relief.", 400, 30, ShopCategory.FoodStaples),
            ("1 TRAY OF EGGS", "1 Tray of Eggs", "1 full tray (30 pcs) of fresh farm chicken eggs.", 300, 15, ShopCategory.FoodStaples),
            ("COOKING ESSENTIALS PACK", "Cooking Essentials Pack", "Cooking oil, soy sauce, vinegar, salt, and seasoning pack.", 350, 18, ShopCategory.FoodStaples),
            ("INSTANT NOODLES AND SARDINES PACK", "Instant Noodles & Sardines Pack", "Assorted instant noodles and canned sardines bundle.", 180, 40, ShopCategory.FoodStaples),

            ("P250 CASH ASSISTANCE", "₱250 Cash Assistance", "Claimable ₱250 cash stipend voucher at the Barangay Treasury.", 500, 10, ShopCategory.CashStipend),
            ("P500 CASH ASSISTANCE", "₱500 Cash Assistance", "Claimable ₱500 cash stipend voucher at the Barangay Treasury.", 1000, 8, ShopCategory.CashStipend),
            ("P1000 CASH ASSISTANCE", "₱1000 Cash Assistance", "Claimable ₱1,000 cash stipend voucher at the Barangay Treasury.", 2000, 5, ShopCategory.CashStipend),

            ("FAMILY HYGIENE KIT", "Family Hygiene Kit", "Bath soap, shampoo, toothpaste, toothbrushes, and alcohol.", 250, 20, ShopCategory.HouseholdEssentials),
            ("LAUNDRY N CLEANING PACK", "Laundry & Cleaning Pack", "Detergent powder, fabric conditioner, and dishwashing liquid.", 200, 25, ShopCategory.HouseholdEssentials),
            ("5-GALLON PURIFIED WATER REFILL STUB", "5-Gallon Purified Water Refill Stub", "Redeemable stub for 1 purified 5-gallon water container refill.", 100, 50, ShopCategory.HouseholdEssentials)
        };

        private readonly List<ShopItem> _allItems = new();
        private readonly List<TicketSlot> _ticketSlots = new();

        private ShopCategory _activeCategory = ShopCategory.FoodStaples;
        private ShopItem? _selectedItem;
        private int _citizenUserId;
        private int _citizenPoints;
        private bool _isRedeeming = false;

        private Label? _lblRewardPointsValue;

        // Designer-placed big ticket controls on the right side
        private Control? _bigTicketBg;
        private PictureBox? _bigTicketIcon;
        private Label? _lblBigItemName;
        private Label? _lblBigDesc;
        private Label? _lblBigPoints;
        private Control? _btnGenerateCode;
        private Color _generateCodeOriginalBackColor = Color.FromArgb(62, 166, 20);
        private bool _bigTicketLayoutInitialized = false;

        public Form28()
        {
            InitializeComponent();
            BindShopControls();
            _resizer = new FormResizer(this);

            this.Load += async (s, e) => await InitializeShopAsync();
        }

        private void BindShopControls()
        {
            var allControls = GetAllControls(this).ToList();
            var allLabels = allControls.OfType<Label>().ToList();
            var allPictureBoxes = allControls.OfType<PictureBox>().ToList();

            _lblRewardPointsValue = allLabels.FirstOrDefault(l =>
                l.Text.Trim().Equals("REWARD POINTS", StringComparison.OrdinalIgnoreCase));

            // 1. Bind the 4 left-column ticket slots
            string[] initialSlotKeys =
            {
                "5KG SACK OF RICE",
                "1 TRAY OF EGGS",
                "COOKING ESSENTIALS PACK",
                "INSTANT NOODLES AND SARDINES PACK"
            };

            for (int i = 0; i < initialSlotKeys.Length; i++)
            {
                string key = initialSlotKeys[i];
                var titleLbl = allLabels.FirstOrDefault(l => NormalizeKey(l.Text) == key);
                if (titleLbl == null) continue;

                Point titlePos = titleLbl.PointToScreen(Point.Empty);

                var pointsLbl = allLabels
                    .Where(l => l != titleLbl && l.Text.Trim().StartsWith("POINTS", StringComparison.OrdinalIgnoreCase))
                    .Select(l => new { Label = l, Pos = l.PointToScreen(Point.Empty) })
                    .Where(x => x.Pos.Y > titlePos.Y && x.Pos.Y - titlePos.Y < 95 && Math.Abs(x.Pos.X - titlePos.X) < 120)
                    .OrderBy(x => x.Pos.Y - titlePos.Y)
                    .Select(x => x.Label)
                    .FirstOrDefault();

                var availLbl = allLabels
                    .Where(l => l != titleLbl && l.Text.Trim().StartsWith("AVAILABILITY", StringComparison.OrdinalIgnoreCase))
                    .Select(l => new { Label = l, Pos = l.PointToScreen(Point.Empty) })
                    .Where(x => x.Pos.Y > titlePos.Y && x.Pos.Y - titlePos.Y < 95 && x.Pos.X >= titlePos.X - 40 && x.Pos.X - titlePos.X < 240)
                    .OrderBy(x => x.Pos.Y - titlePos.Y)
                    .Select(x => x.Label)
                    .FirstOrDefault();

                Control? bgCtrl = null;
                if (titleLbl.Parent is Panel pnl && pnl.Width < 380 && pnl.Height < 140)
                {
                    bgCtrl = pnl;
                }
                else
                {
                    Rectangle titleRect = new Rectangle(titlePos, titleLbl.Size);
                    bgCtrl = allPictureBoxes
                        .Where(pb => pb.Width >= 140 && pb.Width <= 380 && pb.Height >= 45 && pb.Height <= 140)
                        .FirstOrDefault(pb => new Rectangle(pb.PointToScreen(Point.Empty), pb.Size).IntersectsWith(titleRect));
                }

                var iconBox = allPictureBoxes
                    .Where(pb => pb != bgCtrl && pb.Width >= 20 && pb.Width <= 85 && pb.Height >= 20 && pb.Height <= 85)
                    .Select(pb => new { Box = pb, Pos = pb.PointToScreen(Point.Empty) })
                    .Where(x => Math.Abs(x.Pos.Y - titlePos.Y) < 45 && x.Pos.X < titlePos.X && titlePos.X - x.Pos.X < 130)
                    .OrderBy(x => titlePos.X - x.Pos.X)
                    .Select(x => x.Box)
                    .FirstOrDefault();

                var slot = new TicketSlot
                {
                    SlotIndex = i,
                    TicketBackground = bgCtrl,
                    IconBox = iconBox,
                    TitleLabel = titleLbl,
                    PointsLabel = pointsLbl,
                    AvailabilityLabel = availLbl,
                    OriginalTitleColor = titleLbl.ForeColor,
                    OriginalTitleBackColor = titleLbl.BackColor
                };

                _ticketSlots.Add(slot);

                AttachSlotClick(titleLbl, slot);
                if (pointsLbl != null) AttachSlotClick(pointsLbl, slot);
                if (availLbl != null) AttachSlotClick(availLbl, slot);
                if (bgCtrl != null) AttachSlotClick(bgCtrl, slot);
                if (iconBox != null) AttachSlotClick(iconBox, slot);
            }

            // 2. Build catalog in memory
            for (int i = 0; i < CatalogDefinitions.Length; i++)
            {
                var def = CatalogDefinitions[i];
                var matchingSlot = _ticketSlots.FirstOrDefault(s => NormalizeKey(s.TitleLabel.Text) == def.Key);
                _allItems.Add(new ShopItem
                {
                    SlotOrder = i,
                    ItemKey = def.Key,
                    DisplayName = def.DefaultName,
                    Description = def.Description,
                    CostPoints = def.DefaultPoints,
                    Stock = def.DefaultStock,
                    Category = def.Category,
                    Icon = matchingSlot?.IconBox?.Image
                });
            }

            // 3. Bind the Designer-placed big ticket & generatecode button on the right
            _lblBigItemName = allLabels.FirstOrDefault(l =>
                l.Text.Trim().Equals("Item name", StringComparison.OrdinalIgnoreCase));

            _lblBigDesc = allLabels.FirstOrDefault(l =>
                l.Text.Trim().Equals("desc", StringComparison.OrdinalIgnoreCase));

            _lblBigPoints = allLabels.FirstOrDefault(l =>
                l.Text.Trim().Equals("amnt of points", StringComparison.OrdinalIgnoreCase));

            _btnGenerateCode = allControls.FirstOrDefault(c =>
                c.Name.Equals("generatecode", StringComparison.OrdinalIgnoreCase));

            if (_btnGenerateCode != null)
            {
                _btnGenerateCode.Cursor = Cursors.Hand;
                _generateCodeOriginalBackColor = _btnGenerateCode.BackColor;
            }

            if (_lblBigItemName != null)
            {
                Point namePos = _lblBigItemName.PointToScreen(Point.Empty);
                Rectangle nameRect = new Rectangle(namePos, _lblBigItemName.Size);

                // Look specifically for the big ticket PictureBox (not a container Panel) behind _lblBigItemName
                _bigTicketBg = allPictureBoxes
                    .Where(pb => pb.Width >= 260 && pb.Width <= 560 && pb.Height >= 100 && pb.Height <= 260)
                    .FirstOrDefault(pb => new Rectangle(pb.PointToScreen(Point.Empty), pb.Size).IntersectsWith(nameRect));

                if (_bigTicketBg != null)
                {
                    Rectangle bgRect = new Rectangle(_bigTicketBg.PointToScreen(Point.Empty), _bigTicketBg.Size);
                    _bigTicketIcon = allPictureBoxes
                        .Where(pb => pb != _bigTicketBg && pb.Width >= 30 && pb.Width <= 140 && pb.Height >= 30 && pb.Height <= 140)
                        .FirstOrDefault(pb => bgRect.Contains(pb.PointToScreen(Point.Empty)));
                }

                // Create a small icon PictureBox on the left stub if none was placed in the Designer
                if (_bigTicketIcon == null)
                {
                    Control parentCtrl = _lblBigItemName.Parent ?? this;
                    _bigTicketIcon = new PictureBox
                    {
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.FromArgb(247, 168, 27)
                    };
                    parentCtrl.Controls.Add(_bigTicketIcon);
                }

                FitBigTicketLabelsInsideCard();
            }

            // Keep big ticket and generatecode button hidden until an item is clicked
            SetRightPreviewVisible(false);

            foreach (var btnName in new[] { "foodstaples", "cashstipend", "householdessentials" })
            {
                var ctrl = allControls.FirstOrDefault(c => c.Name.Equals(btnName, StringComparison.OrdinalIgnoreCase));
                if (ctrl != null) ctrl.Cursor = Cursors.Hand;
            }
        }

        private void FitBigTicketLabelsInsideCard()
        {
            if (_bigTicketLayoutInitialized || _lblBigItemName == null) return;
            _bigTicketLayoutInitialized = true;

            Control labelParent = _lblBigItemName.Parent ?? this;

            // Anchor directly to the Designer-placed labels/button so coordinates stay strictly inside the right ticket
            int bodyCenterX = _lblBigItemName.Left + (_lblBigItemName.Width / 2);
            int bodyWidth = 245;
            int bodyLeft = bodyCenterX - (bodyWidth / 2);

            if (_bigTicketBg != null)
            {
                Point bgLocal = labelParent.PointToClient(_bigTicketBg.PointToScreen(Point.Empty));
                int rightBodyStart = bgLocal.X + (int)(_bigTicketBg.Width * 0.30);
                int rightBodyEnd = bgLocal.X + _bigTicketBg.Width - 18;
                bodyWidth = Math.Max(180, rightBodyEnd - rightBodyStart);
                bodyLeft = rightBodyStart;
                bodyCenterX = bodyLeft + (bodyWidth / 2);
            }

            // Position the item icon neatly in the left stub of the big ticket (to the left of the dashed line)
            if (_bigTicketIcon != null)
            {
                int iconSize = 68;
                if (_bigTicketBg != null)
                {
                    Point bgLocal = labelParent.PointToClient(_bigTicketBg.PointToScreen(Point.Empty));
                    int stubWidth = (int)(_bigTicketBg.Width * 0.27);
                    _bigTicketIcon.Left = bgLocal.X + (stubWidth - iconSize) / 2 + 4;
                    _bigTicketIcon.Top = bgLocal.Y + (_bigTicketBg.Height - iconSize) / 2;
                }
                else
                {
                    // Place on the left stub relative to the Designer's Item Name label
                    _bigTicketIcon.Left = Math.Max(16, bodyLeft - 118);
                    _bigTicketIcon.Top = _lblBigItemName.Top + 18;
                }
                _bigTicketIcon.Width = iconSize;
                _bigTicketIcon.Height = iconSize;
                _bigTicketIcon.BringToFront();
            }

            // Configure Title, Description, and Points labels with fixed width so they wrap cleanly inside the orange card
            int origNameTop = _lblBigItemName.Top;
            _lblBigItemName.AutoSize = false;
            _lblBigItemName.Left = bodyLeft;
            _lblBigItemName.Top = origNameTop - 4;
            _lblBigItemName.Width = bodyWidth;
            _lblBigItemName.Height = 36;
            _lblBigItemName.TextAlign = ContentAlignment.MiddleCenter;
            _lblBigItemName.Font = new Font(_lblBigItemName.Font.FontFamily, 13f, FontStyle.Bold);
            _lblBigItemName.BringToFront();

            if (_lblBigDesc != null)
            {
                _lblBigDesc.AutoSize = false;
                _lblBigDesc.Left = bodyLeft;
                _lblBigDesc.Top = _lblBigItemName.Bottom + 2;
                _lblBigDesc.Width = bodyWidth;
                _lblBigDesc.Height = 40;
                _lblBigDesc.TextAlign = ContentAlignment.MiddleCenter;
                _lblBigDesc.Font = new Font(_lblBigDesc.Font.FontFamily, 9f, FontStyle.Regular);
                _lblBigDesc.BringToFront();
            }

            if (_lblBigPoints != null)
            {
                int origPtsTop = _lblBigPoints.Top;
                _lblBigPoints.AutoSize = false;
                _lblBigPoints.Left = bodyLeft;
                _lblBigPoints.Top = Math.Max(origPtsTop, (_lblBigDesc?.Bottom ?? _lblBigItemName.Bottom) + 4);
                _lblBigPoints.Width = bodyWidth;
                _lblBigPoints.Height = 28;
                _lblBigPoints.TextAlign = ContentAlignment.MiddleCenter;
                _lblBigPoints.Font = new Font(_lblBigPoints.Font.FontFamily, 13f, FontStyle.Bold);
                _lblBigPoints.BringToFront();
            }
        }

        private void SetRightPreviewVisible(bool visible)
        {
            if (_bigTicketBg != null) _bigTicketBg.Visible = visible;
            if (_bigTicketIcon != null) _bigTicketIcon.Visible = visible;
            if (_lblBigItemName != null) _lblBigItemName.Visible = visible;
            if (_lblBigDesc != null) _lblBigDesc.Visible = visible;
            if (_lblBigPoints != null) _lblBigPoints.Visible = visible;
            if (_btnGenerateCode != null) _btnGenerateCode.Visible = visible;
        }

        private void AttachSlotClick(Control ctrl, TicketSlot slot)
        {
            ctrl.Cursor = Cursors.Hand;
            ctrl.Click += (s, e) =>
            {
                if (slot.CurrentItem != null)
                {
                    SelectShopItem(slot.CurrentItem);
                }
            };
        }

        private async Task InitializeShopAsync()
        {
            try
            {
                using var conn = new MySqlConnection(_connString);
                await conn.OpenAsync();

                using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM Shop_Items;", conn);
                long count = Convert.ToInt64(await countCmd.ExecuteScalarAsync());
                if (count == 0)
                {
                    foreach (var def in CatalogDefinitions)
                    {
                        using var insCmd = new MySqlCommand(
                            "INSERT INTO Shop_Items (ItemName, CostPoints, Stock) VALUES (@name, @pts, @stock);", conn);
                        insCmd.Parameters.AddWithValue("@name", def.DefaultName);
                        insCmd.Parameters.AddWithValue("@pts", def.DefaultPoints);
                        insCmd.Parameters.AddWithValue("@stock", def.DefaultStock);
                        await insCmd.ExecuteNonQueryAsync();
                    }
                }

                await LoadCitizenPointsAsync(conn);
                await LoadShopItemsFromDbAsync(conn);

                SwitchCategory(ShopCategory.FoodStaples);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load Redemption Shop:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCitizenPointsAsync(MySqlConnection conn)
        {
            int sessionUid = ResolveActiveCitizenUserId();

            string sql = sessionUid > 0
                ? @"SELECT UserID, COALESCE(Points, 0) AS Pts
                    FROM Users
                    WHERE UserID = @uid
                    LIMIT 1;"
                : @"SELECT UserID, COALESCE(Points, 0) AS Pts
                    FROM Users
                    WHERE Role = 'CitizenWorker'
                    ORDER BY UserID ASC
                    LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            if (sessionUid > 0) cmd.Parameters.AddWithValue("@uid", sessionUid);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                _citizenUserId = Convert.ToInt32(reader["UserID"]);
                _citizenPoints = Convert.ToInt32(reader["Pts"]);
            }

            if (_lblRewardPointsValue != null)
            {
                _lblRewardPointsValue.Text = $"{_citizenPoints} PTS";
            }
        }

        private async Task LoadShopItemsFromDbAsync(MySqlConnection conn)
        {
            var dbItems = new List<(int ItemId, string Name, int Cost, int Stock)>();

            using (var cmd = new MySqlCommand("SELECT ItemID, ItemName, CostPoints, Stock FROM Shop_Items ORDER BY ItemID ASC;", conn))
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    dbItems.Add((
                        Convert.ToInt32(reader["ItemID"]),
                        reader["ItemName"]?.ToString() ?? "",
                        Convert.ToInt32(reader["CostPoints"]),
                        Convert.ToInt32(reader["Stock"])
                    ));
                }
            }

            for (int i = 0; i < _allItems.Count; i++)
            {
                var item = _allItems[i];
                var match = item.ItemId > 0
                    ? dbItems.FirstOrDefault(d => d.ItemId == item.ItemId)
                    : dbItems.FirstOrDefault(d => NormalizeKey(d.Name) == item.ItemKey);

                if (match.ItemId == 0 && i < dbItems.Count)
                {
                    match = dbItems[i];
                }

                if (match.ItemId > 0)
                {
                    item.ItemId = match.ItemId;
                    item.DisplayName = match.Name;
                    item.ItemKey = NormalizeKey(match.Name);
                    item.CostPoints = match.Cost;
                    item.Stock = match.Stock;
                }
            }
        }

        private void SwitchCategory(ShopCategory category)
        {
            _activeCategory = category;
            _selectedItem = null;

            SetRightPreviewVisible(false);

            var categoryItems = _allItems
                .Where(i => i.Category == category)
                .ToList();

            for (int i = 0; i < _ticketSlots.Count; i++)
            {
                var slot = _ticketSlots[i];
                if (i < categoryItems.Count)
                {
                    var item = categoryItems[i];
                    slot.CurrentItem = item;
                    SetSlotVisibility(slot, true);

                    slot.TitleLabel.Text = WrapTicketTitle(item.DisplayName.ToUpperInvariant());
                    slot.TitleLabel.ForeColor = slot.OriginalTitleColor;
                    slot.TitleLabel.BackColor = slot.OriginalTitleBackColor;

                    if (slot.PointsLabel != null)
                        slot.PointsLabel.Text = $"{item.CostPoints} PTS";

                    if (slot.AvailabilityLabel != null)
                    {
                        if (item.Stock > 0)
                        {
                            slot.AvailabilityLabel.Text = $"AVAILABLE ({item.Stock})";
                            slot.AvailabilityLabel.ForeColor = Color.DarkGreen;
                        }
                        else
                        {
                            slot.AvailabilityLabel.Text = "UNAVAILABLE";
                            slot.AvailabilityLabel.ForeColor = Color.Firebrick;
                        }
                    }

                    if (slot.IconBox != null)
                    {
                        slot.IconBox.Image = item.Icon ?? _ticketSlots[0].IconBox?.Image;
                    }
                }
                else
                {
                    slot.CurrentItem = null;
                    SetSlotVisibility(slot, false);
                }
            }
        }

        private static void SetSlotVisibility(TicketSlot slot, bool visible)
        {
            slot.TitleLabel.Visible = visible;
            if (slot.PointsLabel != null) slot.PointsLabel.Visible = visible;
            if (slot.AvailabilityLabel != null) slot.AvailabilityLabel.Visible = visible;
            if (slot.IconBox != null) slot.IconBox.Visible = visible;
            if (slot.TicketBackground != null) slot.TicketBackground.Visible = visible;
        }

        private void SelectShopItem(ShopItem item)
        {
            _selectedItem = item;

            foreach (var slot in _ticketSlots)
            {
                bool isSelected = slot.CurrentItem == item;
                slot.TitleLabel.ForeColor = isSelected ? Color.White : slot.OriginalTitleColor;
                slot.TitleLabel.BackColor = isSelected
                    ? Color.FromArgb(145, 55, 12)
                    : slot.OriginalTitleBackColor;
            }

            if (_bigTicketIcon != null)
                _bigTicketIcon.Image = item.Icon ?? _ticketSlots.FirstOrDefault()?.IconBox?.Image;

            if (_lblBigItemName != null)
                _lblBigItemName.Text = item.DisplayName.ToUpperInvariant();

            if (_lblBigDesc != null)
                _lblBigDesc.Text = item.Description;

            if (_lblBigPoints != null)
                _lblBigPoints.Text = $"{item.CostPoints} PTS";

            bool canAfford = _citizenPoints >= item.CostPoints;
            bool inStock = item.Stock > 0;

            if (_btnGenerateCode != null)
            {
                _btnGenerateCode.Enabled = inStock && canAfford;
                _btnGenerateCode.BackColor = (inStock && canAfford)
                    ? _generateCodeOriginalBackColor
                    : Color.DimGray;
            }

            SetRightPreviewVisible(true);
        }

        private async Task RedeemSelectedItemAsync()
        {
            if (_isRedeeming || _selectedItem == null) return;

            if (_citizenUserId <= 0)
            {
                MessageBox.Show("No active CitizenWorker account detected. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedItem.Stock <= 0)
            {
                MessageBox.Show("This reward is currently unavailable (out of stock).", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_citizenPoints < _selectedItem.CostPoints)
            {
                MessageBox.Show("You do not have enough Reward Points to redeem this coupon.", "Insufficient Points", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Generate a redemption code for '{_selectedItem.DisplayName}' ({_selectedItem.CostPoints} PTS)?",
                "Redeem Code for Coupon",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _isRedeeming = true;
            if (_btnGenerateCode != null) _btnGenerateCode.Enabled = false;

            try
            {
                using var conn = new MySqlConnection(_connString);
                await conn.OpenAsync();
                using var tx = await conn.BeginTransactionAsync();

                using (var chkStock = new MySqlCommand("SELECT Stock, CostPoints FROM Shop_Items WHERE ItemID = @id FOR UPDATE;", conn, tx))
                {
                    chkStock.Parameters.AddWithValue("@id", _selectedItem.ItemId);
                    using var r = await chkStock.ExecuteReaderAsync();
                    if (!await r.ReadAsync() || Convert.ToInt32(r["Stock"]) <= 0)
                    {
                        await tx.RollbackAsync();
                        MessageBox.Show("This item just went out of stock.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _selectedItem.CostPoints = Convert.ToInt32(r["CostPoints"]);
                }

                using (var chkPts = new MySqlCommand("SELECT COALESCE(Points, 0) FROM Users WHERE UserID = @uid FOR UPDATE;", conn, tx))
                {
                    chkPts.Parameters.AddWithValue("@uid", _citizenUserId);
                    int livePts = Convert.ToInt32(await chkPts.ExecuteScalarAsync());
                    if (livePts < _selectedItem.CostPoints)
                    {
                        await tx.RollbackAsync();
                        MessageBox.Show("Insufficient Reward Points.", "Insufficient Points", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                using (var decPts = new MySqlCommand("UPDATE Users SET Points = Points - @cost WHERE UserID = @uid;", conn, tx))
                {
                    decPts.Parameters.AddWithValue("@cost", _selectedItem.CostPoints);
                    decPts.Parameters.AddWithValue("@uid", _citizenUserId);
                    await decPts.ExecuteNonQueryAsync();
                }

                using (var decStock = new MySqlCommand("UPDATE Shop_Items SET Stock = Stock - 1 WHERE ItemID = @id;", conn, tx))
                {
                    decStock.Parameters.AddWithValue("@id", _selectedItem.ItemId);
                    await decStock.ExecuteNonQueryAsync();
                }

                string voucherCode = $"BQ-{DateTime.Now:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

                string createVoucherSql = @"
                    CREATE TABLE IF NOT EXISTS Redemption_Vouchers (
                        VoucherID INT AUTO_INCREMENT PRIMARY KEY,
                        VoucherCode VARCHAR(40) NOT NULL UNIQUE,
                        UserID INT NOT NULL,
                        ItemID INT NOT NULL,
                        ItemName VARCHAR(120) NOT NULL,
                        PointsSpent INT NOT NULL,
                        Status ENUM('PendingClaim', 'Claimed', 'Cancelled') NOT NULL DEFAULT 'PendingClaim',
                        CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        ClaimedAt DATETIME DEFAULT NULL
                    );";
                using (var vTblCmd = new MySqlCommand(createVoucherSql, conn, tx))
                {
                    await vTblCmd.ExecuteNonQueryAsync();
                }

                using (var insVoucher = new MySqlCommand(
                    @"INSERT INTO Redemption_Vouchers (VoucherCode, UserID, ItemID, ItemName, PointsSpent, Status)
                      VALUES (@code, @uid, @id, @name, @pts, 'PendingClaim');", conn, tx))
                {
                    insVoucher.Parameters.AddWithValue("@code", voucherCode);
                    insVoucher.Parameters.AddWithValue("@uid", _citizenUserId);
                    insVoucher.Parameters.AddWithValue("@id", _selectedItem.ItemId);
                    insVoucher.Parameters.AddWithValue("@name", _selectedItem.DisplayName);
                    insVoucher.Parameters.AddWithValue("@pts", _selectedItem.CostPoints);
                    await insVoucher.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();

                var redeemedItem = _selectedItem;
                await LoadCitizenPointsAsync(conn);
                await LoadShopItemsFromDbAsync(conn);
                SwitchCategory(_activeCategory);
                SelectShopItem(redeemedItem);

                MessageBox.Show(
                    $"Coupon Code Generated!\n\n" +
                    $"Item: {redeemedItem.DisplayName}\n" +
                    $"Voucher Code: {voucherCode}\n\n" +
                    $"Present this code at the Barangay Hall (Form 29 Code Verifier) to claim your item.",
                    "Coupon Code Generated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate coupon code:\n{ex.Message}", "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRedeeming = false;
            }
        }

        private static int ResolveActiveCitizenUserId()
        {
            foreach (var typeName in new[] { "CitizenSession", "UserSession" })
            {
                var t = typeof(Form28).Assembly.GetTypes().FirstOrDefault(x => x.Name.Equals(typeName, StringComparison.Ordinal));
                var prop = t?.GetProperty("UserID", BindingFlags.Public | BindingFlags.Static);
                if (prop?.GetValue(null) is int id && id > 0)
                    return id;
            }
            return 0;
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
        // DESIGNER BUTTON CLICK HANDLERS
        // =========================================================================

        private async void generatecode_Click(object sender, EventArgs e)
        {
            await RedeemSelectedItemAsync();
        }

        private void foodstaples_Click(object sender, EventArgs e)
        {
            SwitchCategory(ShopCategory.FoodStaples);
        }

        private void cashstipend_Click(object sender, EventArgs e)
        {
            SwitchCategory(ShopCategory.CashStipend);
        }

        private void householdessentials_Click(object sender, EventArgs e)
        {
            SwitchCategory(ShopCategory.HouseholdEssentials);
        }

        private void questmap3_Click(object sender, EventArgs e)
        {
            Form23 form23 = new Form23();
            form23.FormClosed += (s, args) => this.Close();
            form23.Show();
            this.Hide();
        }

        private void citizenquest3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.FormClosed += (s, args) => this.Close();
            form6.Show();
            this.Hide();
        }

        private void citizendashboard3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.FormClosed += (s, args) => this.Close();
            form5.Show();
            this.Hide();
        }

        private void pointshop3_Click(object sender, EventArgs e)
        {
            SwitchCategory(_activeCategory);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
    }
}