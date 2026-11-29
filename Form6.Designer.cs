namespace BarangayQuest
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            picAvatar = new PictureBox();
            lblFullName = new Label();
            lblTasksFinished = new Label();
            lblWorkerRank = new Label();
            lblUserId = new Label();
            lblPhoneNumber = new Label();
            label2 = new Label();
            lblLguName = new Label();
            lblRole = new Label();
            lblTotalPoints = new Label();
            label4 = new Label();
            btnManageAccount = new Button();
            citizendashboard = new Button();
            questmap = new Button();
            citizenquest = new Button();
            pointshop = new Button();
            btLogout_Click = new Button();
            btBack_Click = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(60, 32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(878, 49);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(161, 123);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(777, 323);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(50, 158);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(84, 251);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // picAvatar
            // 
            picAvatar.BackColor = Color.FromArgb(64, 0, 0);
            picAvatar.BackgroundImage = (Image)resources.GetObject("picAvatar.BackgroundImage");
            picAvatar.BackgroundImageLayout = ImageLayout.Stretch;
            picAvatar.Location = new Point(176, 134);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(160, 118);
            picAvatar.TabIndex = 3;
            picAvatar.TabStop = false;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.FromArgb(54, 4, 2);
            lblFullName.Font = new Font("Times New Roman", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(255, 224, 96);
            lblFullName.Location = new Point(342, 134);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(100, 33);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "NAME";
            // 
            // lblTasksFinished
            // 
            lblTasksFinished.AutoSize = true;
            lblTasksFinished.BackColor = Color.FromArgb(252, 172, 24);
            lblTasksFinished.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTasksFinished.ForeColor = Color.Black;
            lblTasksFinished.Location = new Point(685, 268);
            lblTasksFinished.Name = "lblTasksFinished";
            lblTasksFinished.Size = new Size(133, 17);
            lblTasksFinished.TabIndex = 5;
            lblTasksFinished.Text = "TASKS FINISHED: ";
            // 
            // lblWorkerRank
            // 
            lblWorkerRank.AutoSize = true;
            lblWorkerRank.BackColor = Color.FromArgb(252, 172, 24);
            lblWorkerRank.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWorkerRank.ForeColor = Color.Black;
            lblWorkerRank.Location = new Point(224, 268);
            lblWorkerRank.Name = "lblWorkerRank";
            lblWorkerRank.Size = new Size(179, 17);
            lblWorkerRank.TabIndex = 6;
            lblWorkerRank.Text = "EXPERIENCED WORKER";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.BackColor = Color.FromArgb(54, 4, 2);
            lblUserId.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserId.ForeColor = Color.DarkGray;
            lblUserId.Location = new Point(364, 179);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(54, 15);
            lblUserId.TabIndex = 7;
            lblUserId.Text = "USER ID";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.BackColor = Color.FromArgb(60, 40, 0);
            lblPhoneNumber.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhoneNumber.ForeColor = Color.LightGray;
            lblPhoneNumber.Location = new Point(694, 324);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(174, 23);
            lblPhoneNumber.TabIndex = 8;
            lblPhoneNumber.Text = "PHONE NUMBER";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(60, 40, 0);
            label2.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 224, 96);
            label2.Location = new Point(727, 347);
            label2.Name = "label2";
            label2.Size = new Size(104, 15);
            label2.TabIndex = 9;
            label2.Text = "PHONE NUMBER";
            // 
            // lblLguName
            // 
            lblLguName.AutoSize = true;
            lblLguName.BackColor = Color.FromArgb(60, 40, 0);
            lblLguName.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLguName.ForeColor = Color.LightGray;
            lblLguName.Location = new Point(250, 324);
            lblLguName.Name = "lblLguName";
            lblLguName.Size = new Size(117, 23);
            lblLguName.TabIndex = 10;
            lblLguName.Text = "LGU NAME";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.FromArgb(60, 40, 0);
            lblRole.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.FromArgb(255, 224, 96);
            lblRole.Location = new Point(250, 347);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(109, 15);
            lblRole.TabIndex = 11;
            lblRole.Text = "LGU DISPATCHER";
            // 
            // lblTotalPoints
            // 
            lblTotalPoints.AutoSize = true;
            lblTotalPoints.BackColor = Color.FromArgb(60, 40, 0);
            lblTotalPoints.Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPoints.ForeColor = Color.Moccasin;
            lblTotalPoints.Location = new Point(441, 347);
            lblTotalPoints.Name = "lblTotalPoints";
            lblTotalPoints.Size = new Size(196, 31);
            lblTotalPoints.TabIndex = 12;
            lblTotalPoints.Text = "TOTAL POINTS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(60, 40, 0);
            label4.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.YellowGreen;
            label4.Location = new Point(459, 378);
            label4.Name = "label4";
            label4.Size = new Size(164, 15);
            label4.TabIndex = 13;
            label4.Text = "DIGITAL STIPEND WALLET";
            // 
            // btnManageAccount
            // 
            btnManageAccount.BackColor = Color.FromArgb(60, 40, 0);
            btnManageAccount.BackgroundImage = (Image)resources.GetObject("btnManageAccount.BackgroundImage");
            btnManageAccount.BackgroundImageLayout = ImageLayout.Stretch;
            btnManageAccount.FlatStyle = FlatStyle.Popup;
            btnManageAccount.Location = new Point(727, 407);
            btnManageAccount.Name = "btnManageAccount";
            btnManageAccount.Size = new Size(188, 25);
            btnManageAccount.TabIndex = 14;
            btnManageAccount.UseVisualStyleBackColor = false;
            // 
            // citizendashboard
            // 
            citizendashboard.BackColor = Color.FromArgb(236, 180, 120);
            citizendashboard.BackgroundImage = (Image)resources.GetObject("citizendashboard.BackgroundImage");
            citizendashboard.BackgroundImageLayout = ImageLayout.Stretch;
            citizendashboard.FlatStyle = FlatStyle.Flat;
            citizendashboard.ForeColor = Color.FromArgb(236, 180, 120);
            citizendashboard.Location = new Point(69, 194);
            citizendashboard.Name = "citizendashboard";
            citizendashboard.Size = new Size(39, 39);
            citizendashboard.TabIndex = 15;
            citizendashboard.UseVisualStyleBackColor = false;
            citizendashboard.Click += citizendashboard_Click;
            // 
            // questmap
            // 
            questmap.BackColor = Color.FromArgb(236, 180, 120);
            questmap.BackgroundImage = (Image)resources.GetObject("questmap.BackgroundImage");
            questmap.BackgroundImageLayout = ImageLayout.Stretch;
            questmap.FlatStyle = FlatStyle.Flat;
            questmap.ForeColor = Color.FromArgb(236, 180, 120);
            questmap.Location = new Point(69, 239);
            questmap.Name = "questmap";
            questmap.Size = new Size(39, 39);
            questmap.TabIndex = 16;
            questmap.UseVisualStyleBackColor = false;
            questmap.Click += questmap_Click;
            // 
            // citizenquest
            // 
            citizenquest.BackColor = Color.FromArgb(236, 180, 120);
            citizenquest.BackgroundImage = (Image)resources.GetObject("citizenquest.BackgroundImage");
            citizenquest.BackgroundImageLayout = ImageLayout.Stretch;
            citizenquest.FlatStyle = FlatStyle.Flat;
            citizenquest.ForeColor = Color.FromArgb(236, 180, 120);
            citizenquest.Location = new Point(69, 284);
            citizenquest.Name = "citizenquest";
            citizenquest.Size = new Size(39, 39);
            citizenquest.TabIndex = 17;
            citizenquest.UseVisualStyleBackColor = false;
            citizenquest.Click += citizenquest_Click;
            // 
            // pointshop
            // 
            pointshop.BackColor = Color.FromArgb(236, 180, 120);
            pointshop.BackgroundImage = (Image)resources.GetObject("pointshop.BackgroundImage");
            pointshop.BackgroundImageLayout = ImageLayout.Stretch;
            pointshop.FlatStyle = FlatStyle.Flat;
            pointshop.ForeColor = Color.FromArgb(236, 180, 120);
            pointshop.Location = new Point(69, 329);
            pointshop.Name = "pointshop";
            pointshop.Size = new Size(39, 39);
            pointshop.TabIndex = 18;
            pointshop.UseVisualStyleBackColor = false;
            pointshop.Click += pointshop_Click;
            // 
            // btLogout_Click
            // 
            btLogout_Click.BackColor = Color.FromArgb(60, 40, 0);
            btLogout_Click.BackgroundImage = (Image)resources.GetObject("btLogout_Click.BackgroundImage");
            btLogout_Click.BackgroundImageLayout = ImageLayout.Stretch;
            btLogout_Click.FlatStyle = FlatStyle.Popup;
            btLogout_Click.Location = new Point(823, 536);
            btLogout_Click.Name = "btLogout_Click";
            btLogout_Click.Size = new Size(155, 24);
            btLogout_Click.TabIndex = 19;
            btLogout_Click.UseVisualStyleBackColor = false;
            btLogout_Click.Click += logout_Click;
            // 
            // btBack_Click
            // 
            btBack_Click.BackColor = Color.FromArgb(60, 40, 0);
            btBack_Click.BackgroundImage = (Image)resources.GetObject("btBack_Click.BackgroundImage");
            btBack_Click.BackgroundImageLayout = ImageLayout.Stretch;
            btBack_Click.FlatStyle = FlatStyle.Flat;
            btBack_Click.ForeColor = Color.FromArgb(60, 40, 0);
            btBack_Click.Location = new Point(176, 382);
            btBack_Click.Name = "btBack_Click";
            btBack_Click.Size = new Size(133, 57);
            btBack_Click.TabIndex = 81;
            btBack_Click.UseVisualStyleBackColor = false;
            btBack_Click.Click += backbutton_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1009, 581);
            Controls.Add(btBack_Click);
            Controls.Add(btLogout_Click);
            Controls.Add(pointshop);
            Controls.Add(citizenquest);
            Controls.Add(questmap);
            Controls.Add(citizendashboard);
            Controls.Add(btnManageAccount);
            Controls.Add(label4);
            Controls.Add(lblTotalPoints);
            Controls.Add(lblRole);
            Controls.Add(lblLguName);
            Controls.Add(label2);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblUserId);
            Controls.Add(lblWorkerRank);
            Controls.Add(lblTasksFinished);
            Controls.Add(lblFullName);
            Controls.Add(picAvatar);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            DoubleBuffered = true;
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox picAvatar;
        private Label lblFullName;
        private Label lblTasksFinished;
        private Label lblWorkerRank;
        private Label lblUserId;
        private Label lblPhoneNumber;
        private Label label2;
        private Label lblLguName;
        private Label lblRole;
        private Label lblTotalPoints;
        private Label label4;
        private Button btnManageAccount;
        private Button citizendashboard;
        private Button questmap;
        private Button citizenquest;
        private Button pointshop;
        private Button btLogout_Click;
        private Button btBack_Click;
    }
}