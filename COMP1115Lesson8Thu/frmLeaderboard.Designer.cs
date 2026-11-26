namespace COMP1115Lesson8Thu
{
    partial class frmLeaderboard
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
            btnClose = new Button();
            lvwLeaderboard = new ListView();
            Username = new ColumnHeader();
            Score = new ColumnHeader();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Location = new Point(1102, 587);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(134, 67);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lvwLeaderboard
            // 
            lvwLeaderboard.Columns.AddRange(new ColumnHeader[] { Username, Score });
            lvwLeaderboard.Location = new Point(469, 77);
            lvwLeaderboard.Name = "lvwLeaderboard";
            lvwLeaderboard.Size = new Size(410, 468);
            lvwLeaderboard.TabIndex = 1;
            lvwLeaderboard.UseCompatibleStateImageBehavior = false;
            lvwLeaderboard.View = View.Details;
            // 
            // Username
            // 
            Username.Text = "Username";
            Username.Width = 200;
            // 
            // Score
            // 
            Score.Text = "Score";
            Score.TextAlign = HorizontalAlignment.Right;
            Score.Width = 200;
            // 
            // frmLeaderboard
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 698);
            Controls.Add(lvwLeaderboard);
            Controls.Add(btnClose);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "frmLeaderboard";
            Text = "Leaderboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private ListView lvwLeaderboard;
        private ColumnHeader Username;
        private ColumnHeader Score;
    }
}