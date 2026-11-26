namespace COMP1115Lesson8Thu
{
    partial class Form1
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
            lblMessage = new Label();
            lblQuestion = new Label();
            txtAnswer = new TextBox();
            btnSubmit = new Button();
            btnRestart = new Button();
            btnTheme = new Button();
            lblTimeLimit = new Label();
            txtTimeLimit = new TextBox();
            btnSetTimeLimit = new Button();
            lblQuestionCount = new Label();
            txtQuestionCount = new TextBox();
            btnSetQuestionCount = new Button();
            txtUsername = new TextBox();
            lblUsername = new Label();
            btnLeaderboard = new Button();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(362, 329);
            lblMessage.Margin = new Padding(5, 0, 5, 0);
            lblMessage.MinimumSize = new Size(637, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(637, 32);
            lblMessage.TabIndex = 0;
            lblMessage.Text = "Enter your answer to start";
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(362, 466);
            lblQuestion.Margin = new Padding(5, 0, 5, 0);
            lblQuestion.MaximumSize = new Size(637, 0);
            lblQuestion.MinimumSize = new Size(637, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(637, 32);
            lblQuestion.TabIndex = 1;
            lblQuestion.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(362, 538);
            txtAnswer.Margin = new Padding(5);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(637, 39);
            txtAnswer.TabIndex = 2;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(252, 614);
            btnSubmit.Margin = new Padding(5);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(203, 45);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(474, 614);
            btnRestart.Margin = new Padding(5);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(203, 45);
            btnRestart.TabIndex = 4;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnTheme
            // 
            btnTheme.Location = new Point(696, 614);
            btnTheme.Margin = new Padding(5);
            btnTheme.Name = "btnTheme";
            btnTheme.Size = new Size(203, 45);
            btnTheme.TabIndex = 5;
            btnTheme.Text = "Toggle Theme";
            btnTheme.UseVisualStyleBackColor = true;
            btnTheme.Click += btnTheme_Click;
            // 
            // lblTimeLimit
            // 
            lblTimeLimit.AutoSize = true;
            lblTimeLimit.Location = new Point(345, 129);
            lblTimeLimit.Margin = new Padding(5, 0, 5, 0);
            lblTimeLimit.Name = "lblTimeLimit";
            lblTimeLimit.Size = new Size(126, 32);
            lblTimeLimit.TabIndex = 6;
            lblTimeLimit.Text = "Time Limit";
            // 
            // txtTimeLimit
            // 
            txtTimeLimit.Location = new Point(581, 132);
            txtTimeLimit.Margin = new Padding(5);
            txtTimeLimit.Name = "txtTimeLimit";
            txtTimeLimit.Size = new Size(201, 39);
            txtTimeLimit.TabIndex = 7;
            // 
            // btnSetTimeLimit
            // 
            btnSetTimeLimit.Location = new Point(846, 129);
            btnSetTimeLimit.Margin = new Padding(5);
            btnSetTimeLimit.Name = "btnSetTimeLimit";
            btnSetTimeLimit.Size = new Size(153, 45);
            btnSetTimeLimit.TabIndex = 8;
            btnSetTimeLimit.Text = "Set";
            btnSetTimeLimit.UseVisualStyleBackColor = true;
            btnSetTimeLimit.Click += btnSetTimeLimit_Click;
            // 
            // lblQuestionCount
            // 
            lblQuestionCount.AutoSize = true;
            lblQuestionCount.Location = new Point(345, 230);
            lblQuestionCount.Name = "lblQuestionCount";
            lblQuestionCount.Size = new Size(171, 32);
            lblQuestionCount.TabIndex = 9;
            lblQuestionCount.Text = "# of Questions";
            // 
            // txtQuestionCount
            // 
            txtQuestionCount.Location = new Point(581, 230);
            txtQuestionCount.Name = "txtQuestionCount";
            txtQuestionCount.Size = new Size(201, 39);
            txtQuestionCount.TabIndex = 10;
            // 
            // btnSetQuestionCount
            // 
            btnSetQuestionCount.Location = new Point(848, 233);
            btnSetQuestionCount.Name = "btnSetQuestionCount";
            btnSetQuestionCount.Size = new Size(151, 43);
            btnSetQuestionCount.TabIndex = 11;
            btnSetQuestionCount.Text = "Start Quiz";
            btnSetQuestionCount.UseVisualStyleBackColor = true;
            btnSetQuestionCount.Click += btnSetQuestionCount_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(581, 42);
            txtUsername.Margin = new Padding(5);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(201, 39);
            txtUsername.TabIndex = 13;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(345, 39);
            lblUsername.Margin = new Padding(5, 0, 5, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(121, 32);
            lblUsername.TabIndex = 12;
            lblUsername.Text = "Username";
            // 
            // btnLeaderboard
            // 
            btnLeaderboard.Location = new Point(918, 614);
            btnLeaderboard.Margin = new Padding(5);
            btnLeaderboard.Name = "btnLeaderboard";
            btnLeaderboard.Size = new Size(203, 45);
            btnLeaderboard.TabIndex = 14;
            btnLeaderboard.Text = "Leaderboard";
            btnLeaderboard.UseVisualStyleBackColor = true;
            btnLeaderboard.Click += btnLeaderboard_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 698);
            Controls.Add(btnLeaderboard);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(btnSetQuestionCount);
            Controls.Add(txtQuestionCount);
            Controls.Add(lblQuestionCount);
            Controls.Add(btnSetTimeLimit);
            Controls.Add(txtTimeLimit);
            Controls.Add(lblTimeLimit);
            Controls.Add(btnTheme);
            Controls.Add(btnRestart);
            Controls.Add(btnSubmit);
            Controls.Add(txtAnswer);
            Controls.Add(lblQuestion);
            Controls.Add(lblMessage);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Windows Forms Quiz";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessage;
        private Label lblQuestion;
        private TextBox txtAnswer;
        private Button btnSubmit;
        private Button btnRestart;
        private Button btnTheme;
        private Label lblTimeLimit;
        private TextBox txtTimeLimit;
        private Button btnSetTimeLimit;
        private Label lblQuestionCount;
        private TextBox txtQuestionCount;
        private Button btnSetQuestionCount;
        private TextBox txtUsername;
        private Label lblUsername;
        private Button btnLeaderboard;
    }
}