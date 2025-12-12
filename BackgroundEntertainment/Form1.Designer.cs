namespace BackgroundEntertainment
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            FadeTimer = new System.Windows.Forms.Timer(components);
            ShowMenuTimer = new System.Windows.Forms.Timer(components);
            BackgroundSnow = new PictureBox();
            profilePic = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            ingredientText = new Label();
            starCountText = new Label();
            cocktailText = new Label();
            goldMomentText = new Label();
            profileNameText = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)BackgroundSnow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)profilePic).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // FadeTimer
            // 
            FadeTimer.Enabled = true;
            FadeTimer.Interval = 60;
            FadeTimer.Tick += FadeTimer_Tick;
            // 
            // ShowMenuTimer
            // 
            ShowMenuTimer.Interval = 1;
            ShowMenuTimer.Tick += ShowMenuTimer_Tick;
            // 
            // BackgroundSnow
            // 
            BackgroundSnow.Image = Properties.Resources.u6j4612ixb5e1;
            BackgroundSnow.Location = new Point(12, 12);
            BackgroundSnow.Name = "BackgroundSnow";
            BackgroundSnow.Size = new Size(876, 501);
            BackgroundSnow.TabIndex = 0;
            BackgroundSnow.TabStop = false;
            // 
            // profilePic
            // 
            profilePic.Image = Properties.Resources.u6j4612ixb5e1;
            profilePic.Location = new Point(583, 34);
            profilePic.Name = "profilePic";
            profilePic.Size = new Size(255, 426);
            profilePic.SizeMode = PictureBoxSizeMode.Zoom;
            profilePic.TabIndex = 0;
            profilePic.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Salmon;
            label1.Location = new Point(14, 34);
            label1.Name = "label1";
            label1.Size = new Size(325, 79);
            label1.TabIndex = 1;
            label1.Text = "Profiel:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(ingredientText);
            panel1.Controls.Add(starCountText);
            panel1.Controls.Add(cocktailText);
            panel1.Controls.Add(goldMomentText);
            panel1.Controls.Add(profileNameText);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(profilePic);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(876, 501);
            panel1.TabIndex = 1;
            // 
            // ingredientText
            // 
            ingredientText.AutoSize = true;
            ingredientText.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ingredientText.ForeColor = SystemColors.ButtonHighlight;
            ingredientText.Location = new Point(49, 454);
            ingredientText.Name = "ingredientText";
            ingredientText.Size = new Size(83, 36);
            ingredientText.TabIndex = 10;
            ingredientText.Text = "Shots";
            // 
            // starCountText
            // 
            starCountText.AutoSize = true;
            starCountText.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            starCountText.ForeColor = SystemColors.ButtonHighlight;
            starCountText.Location = new Point(49, 355);
            starCountText.Name = "starCountText";
            starCountText.Size = new Size(234, 36);
            starCountText.TabIndex = 9;
            starCountText.Text = "Verdient -1 sterren";
            // 
            // cocktailText
            // 
            cocktailText.AutoSize = true;
            cocktailText.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cocktailText.ForeColor = SystemColors.ButtonHighlight;
            cocktailText.Location = new Point(49, 248);
            cocktailText.Name = "cocktailText";
            cocktailText.Size = new Size(238, 36);
            cocktailText.TabIndex = 8;
            cocktailText.Text = "Black Devil Martini";
            // 
            // goldMomentText
            // 
            goldMomentText.AutoSize = true;
            goldMomentText.Font = new Font("Impact", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            goldMomentText.ForeColor = SystemColors.ButtonHighlight;
            goldMomentText.Location = new Point(49, 146);
            goldMomentText.Name = "goldMomentText";
            goldMomentText.Size = new Size(384, 36);
            goldMomentText.TabIndex = 7;
            goldMomentText.Text = "Dat ik mijn studie heb afgerond";
            // 
            // profileNameText
            // 
            profileNameText.AutoSize = true;
            profileNameText.Font = new Font("Impact", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            profileNameText.ForeColor = SystemColors.ButtonHighlight;
            profileNameText.Location = new Point(345, 55);
            profileNameText.Name = "profileNameText";
            profileNameText.Size = new Size(168, 43);
            profileNameText.TabIndex = 6;
            profileNameText.Text = "Boudewijn";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Showcard Gothic", 20.25F, FontStyle.Bold);
            label5.ForeColor = Color.SandyBrown;
            label5.Location = new Point(49, 418);
            label5.Name = "label5";
            label5.Size = new Size(307, 33);
            label5.TabIndex = 5;
            label5.Text = "Geheime ingediënt:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 20.25F, FontStyle.Bold);
            label4.ForeColor = Color.Peru;
            label4.Location = new Point(49, 322);
            label4.Name = "label4";
            label4.Size = new Size(294, 33);
            label4.TabIndex = 4;
            label4.Text = "Verdient een ster:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 20.25F, FontStyle.Bold);
            label3.ForeColor = Color.Orange;
            label3.Location = new Point(49, 215);
            label3.Name = "label3";
            label3.Size = new Size(162, 33);
            label3.TabIndex = 3;
            label3.Text = "Cocktail:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 20.25F, FontStyle.Bold);
            label2.ForeColor = Color.Goldenrod;
            label2.Location = new Point(49, 113);
            label2.Name = "label2";
            label2.Size = new Size(266, 33);
            label2.TabIndex = 2;
            label2.Text = "Gouden Moment:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(900, 525);
            Controls.Add(panel1);
            Controls.Add(BackgroundSnow);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Opacity = 0D;
            Text = "Form1";
            Load += Form1_Load;
            Paint += Form1_Paint;
            ((System.ComponentModel.ISupportInitialize)BackgroundSnow).EndInit();
            ((System.ComponentModel.ISupportInitialize)profilePic).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer FadeTimer;
        private System.Windows.Forms.Timer ShowMenuTimer;
        private PictureBox BackgroundSnow;
        private PictureBox profilePic;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label starCountText;
        private Label cocktailText;
        private Label goldMomentText;
        private Label profileNameText;
        private Label ingredientText;
    }
}
