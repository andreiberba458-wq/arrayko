namespace arrayko
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            lblHeader = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblTitleLabel = new Label();
            lblStatusHeading = new Label();
            lblStatusText = new Label();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.BackColor = Color.Transparent;
            lblHeader.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = SystemColors.ButtonHighlight;
            lblHeader.Location = new Point(308, 42);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(365, 90);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "TRANSACTION COMPLETE!";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources._290761190_108639111898785_4665400144859697441_n_removebg_preview;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(780, 491);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(153, 91);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(12, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(80, 67);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // lblTitleLabel
            // 
            lblTitleLabel.BackColor = Color.LightGray;
            lblTitleLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleLabel.ForeColor = SystemColors.ActiveCaptionText;
            lblTitleLabel.Location = new Point(97, 227);
            lblTitleLabel.Name = "lblTitleLabel";
            lblTitleLabel.Size = new Size(310, 56);
            lblTitleLabel.TabIndex = 3;
            lblTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusHeading
            // 
            lblStatusHeading.BackColor = Color.LightGray;
            lblStatusHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusHeading.ForeColor = SystemColors.ActiveCaptionText;
            lblStatusHeading.Location = new Point(539, 185);
            lblStatusHeading.Name = "lblStatusHeading";
            lblStatusHeading.Size = new Size(310, 56);
            lblStatusHeading.TabIndex = 4;
            lblStatusHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusText
            // 
            lblStatusText.BackColor = Color.LightGray;
            lblStatusText.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusText.ForeColor = SystemColors.ActiveCaptionText;
            lblStatusText.Location = new Point(539, 270);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(310, 56);
            lblStatusText.TabIndex = 5;
            lblStatusText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 224, 192);
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(589, 434);
            button1.Name = "button1";
            button1.Size = new Size(222, 51);
            button1.TabIndex = 6;
            button1.Text = "CLOSE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 224, 192);
            button2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(185, 434);
            button2.Name = "button2";
            button2.Size = new Size(222, 51);
            button2.TabIndex = 7;
            button2.Text = "BACK TO MAIN MENU";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_58wwyz58wwyz58ww;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(935, 569);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblStatusText);
            Controls.Add(lblStatusHeading);
            Controls.Add(lblTitleLabel);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(lblHeader);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label lblTitleLabel;
        private Label lblStatusHeading;
        private Label lblStatusText;
        private Button button1;
        private Button button2;
    }
}