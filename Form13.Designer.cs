namespace BarangayQuest
{
    partial class Form13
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form13));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            backbutton2 = new Button();
            publish = new Button();
            announcementtxt = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(45, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(911, 67);
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(60, 40, 0);
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(62, 20);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(275, 50);
            pictureBox2.TabIndex = 26;
            pictureBox2.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(157, 102);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(778, 421);
            pictureBox4.TabIndex = 71;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(60, 40, 0);
            pictureBox5.BackgroundImage = (Image)resources.GetObject("pictureBox5.BackgroundImage");
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(171, 140);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(751, 256);
            pictureBox5.TabIndex = 72;
            pictureBox5.TabStop = false;
            // 
            // backbutton2
            // 
            backbutton2.BackColor = Color.FromArgb(60, 40, 0);
            backbutton2.BackgroundImage = (Image)resources.GetObject("backbutton2.BackgroundImage");
            backbutton2.BackgroundImageLayout = ImageLayout.Stretch;
            backbutton2.FlatStyle = FlatStyle.Flat;
            backbutton2.ForeColor = Color.FromArgb(60, 40, 0);
            backbutton2.Location = new Point(191, 416);
            backbutton2.Name = "backbutton2";
            backbutton2.Size = new Size(133, 57);
            backbutton2.TabIndex = 80;
            backbutton2.UseVisualStyleBackColor = false;
            backbutton2.Click += backbutton2_Click;
            // 
            // publish
            // 
            publish.BackColor = Color.FromArgb(60, 40, 0);
            publish.BackgroundImage = (Image)resources.GetObject("publish.BackgroundImage");
            publish.BackgroundImageLayout = ImageLayout.Stretch;
            publish.FlatStyle = FlatStyle.Flat;
            publish.ForeColor = Color.FromArgb(60, 40, 0);
            publish.Location = new Point(668, 429);
            publish.Name = "publish";
            publish.Size = new Size(228, 44);
            publish.TabIndex = 81;
            publish.UseVisualStyleBackColor = false;
            publish.Click += publish_Click;
            // 
            // announcementtxt
            // 
            announcementtxt.BackColor = Color.FromArgb(64, 0, 0);
            announcementtxt.BorderStyle = BorderStyle.None;
            announcementtxt.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            announcementtxt.ForeColor = Color.LightGray;
            announcementtxt.Location = new Point(205, 199);
            announcementtxt.Name = "announcementtxt";
            announcementtxt.Size = new Size(677, 28);
            announcementtxt.TabIndex = 86;
            // 
            // Form13
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1009, 581);
            Controls.Add(announcementtxt);
            Controls.Add(publish);
            Controls.Add(backbutton2);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form13";
            Text = "Form13";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Button backbutton2;
        private Button publish;
        private TextBox announcementtxt;
    }
}