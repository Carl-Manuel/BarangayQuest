namespace BarangayQuest
{
    partial class Form23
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form23));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            pointshop3 = new Button();
            unnamed = new Button();
            citizendashboard3 = new Button();
            pictureBox2 = new PictureBox();
            citizenquest3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(54, 4, 2);
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(124, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(873, 503);
            pictureBox1.TabIndex = 196;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Location = new Point(150, 60);
            panel1.Name = "panel1";
            panel1.Size = new Size(823, 455);
            panel1.TabIndex = 197;
            // 
            // pointshop3
            // 
            pointshop3.BackColor = Color.FromArgb(236, 180, 120);
            pointshop3.BackgroundImage = (Image)resources.GetObject("pointshop3.BackgroundImage");
            pointshop3.BackgroundImageLayout = ImageLayout.Stretch;
            pointshop3.FlatStyle = FlatStyle.Flat;
            pointshop3.ForeColor = Color.FromArgb(236, 180, 120);
            pointshop3.Location = new Point(54, 297);
            pointshop3.Name = "pointshop3";
            pointshop3.Size = new Size(39, 39);
            pointshop3.TabIndex = 282;
            pointshop3.UseVisualStyleBackColor = false;
            pointshop3.Click += pointshop3_Click;
            // 
            // unnamed
            // 
            unnamed.BackColor = Color.FromArgb(236, 180, 120);
            unnamed.BackgroundImage = (Image)resources.GetObject("unnamed.BackgroundImage");
            unnamed.BackgroundImageLayout = ImageLayout.Stretch;
            unnamed.FlatStyle = FlatStyle.Flat;
            unnamed.ForeColor = Color.FromArgb(236, 180, 120);
            unnamed.Location = new Point(54, 207);
            unnamed.Name = "unnamed";
            unnamed.Size = new Size(39, 39);
            unnamed.TabIndex = 281;
            unnamed.UseVisualStyleBackColor = false;
            unnamed.Click += unnamed_Click;
            // 
            // citizendashboard3
            // 
            citizendashboard3.BackColor = Color.FromArgb(236, 180, 120);
            citizendashboard3.BackgroundImage = (Image)resources.GetObject("citizendashboard3.BackgroundImage");
            citizendashboard3.BackgroundImageLayout = ImageLayout.Stretch;
            citizendashboard3.FlatStyle = FlatStyle.Flat;
            citizendashboard3.ForeColor = Color.FromArgb(236, 180, 120);
            citizendashboard3.Location = new Point(54, 162);
            citizendashboard3.Name = "citizendashboard3";
            citizendashboard3.Size = new Size(39, 39);
            citizendashboard3.TabIndex = 279;
            citizendashboard3.UseVisualStyleBackColor = false;
            citizendashboard3.Click += citizendashboard3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(34, 126);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(84, 251);
            pictureBox2.TabIndex = 278;
            pictureBox2.TabStop = false;
            // 
            // citizenquest3
            // 
            citizenquest3.BackColor = Color.FromArgb(236, 180, 120);
            citizenquest3.BackgroundImage = (Image)resources.GetObject("citizenquest3.BackgroundImage");
            citizenquest3.BackgroundImageLayout = ImageLayout.Stretch;
            citizenquest3.FlatStyle = FlatStyle.Flat;
            citizenquest3.ForeColor = Color.FromArgb(236, 180, 120);
            citizenquest3.Location = new Point(54, 252);
            citizenquest3.Name = "citizenquest3";
            citizenquest3.Size = new Size(39, 39);
            citizenquest3.TabIndex = 283;
            citizenquest3.UseVisualStyleBackColor = false;
            citizenquest3.Click += citizenquest3_Click;
            // 
            // Form23
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1009, 581);
            Controls.Add(citizenquest3);
            Controls.Add(pointshop3);
            Controls.Add(unnamed);
            Controls.Add(citizendashboard3);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "Form23";
            Text = " ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Button pointshop3;
        private Button unnamed;
        private Button citizendashboard3;
        private PictureBox pictureBox2;
        private Button citizenquest3;
    }
}