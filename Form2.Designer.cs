namespace BarangayQuest
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            CitizenWorkerBtn = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // CitizenWorkerBtn
            // 
            CitizenWorkerBtn.BackgroundImage = (Image)resources.GetObject("CitizenWorkerBtn.BackgroundImage");
            CitizenWorkerBtn.BackgroundImageLayout = ImageLayout.Stretch;
            CitizenWorkerBtn.FlatAppearance.BorderSize = 0;
            CitizenWorkerBtn.FlatStyle = FlatStyle.Popup;
            CitizenWorkerBtn.Location = new Point(80, 225);
            CitizenWorkerBtn.Name = "CitizenWorkerBtn";
            CitizenWorkerBtn.Size = new Size(221, 215);
            CitizenWorkerBtn.TabIndex = 0;
            CitizenWorkerBtn.UseVisualStyleBackColor = true;
            CitizenWorkerBtn.Click += CitizenWorkerBtn_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(387, 225);
            button2.Name = "button2";
            button2.Size = new Size(221, 215);
            button2.TabIndex = 1;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(703, 225);
            button3.Name = "button3";
            button3.Size = new Size(221, 215);
            button3.TabIndex = 2;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1009, 581);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(CitizenWorkerBtn);
            DoubleBuffered = true;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button CitizenWorkerBtn;
        private Button button2;
        private Button button3;
    }
}