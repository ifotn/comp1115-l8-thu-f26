using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace COMP1115Lesson8Thu
{
    public partial class Form1 : Form
    {
        // create array of questions & answers
        // string[,] questions = new string[5, 2];

        // declare array of Question objects
        Question[] quiz;

        int currentQuestion = 0;
        int correctAnswers = 0;
        bool isDark = false;
        int questionCount = 0;

        public Form1()
        {
            InitializeComponent();
            LoadQuestions();
            txtAnswer.Enabled = false;
            btnSubmit.Enabled = false;
            ShowMessage("Set # of Questions to Start", Color.Black);
        }

        /// <summary>
        /// populate array of questions & answers, show 1st question
        /// </summary>
        private void LoadQuestions()
        {
            // populate quiz with array of new Question objects
            quiz = new Question[]
            {
                new Question("What is 2+2?", "4"),
                new Question("What day is our class?", "Thursday"),
                new Question("What language are we using?", "C#"),
                new Question("What's the capital of Denmark?", "Copenhagen"),
                new Question("What's 'Mardi Gras' in English?", "Fat Tuesday")
            };
            // StartQuiz();
        }

        /// <summary>
        /// start a new quiz
        /// </summary>
        private void StartQuiz()
        {
            // require username to start
            if (String.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowMessage("Enter your username", Color.Red);
                return;
            }

            // reset questions to start of array
            currentQuestion = 0;

            // reset score
            correctAnswers = 0;

            // show 1st question
            ShowQuestion(0);
            ShowMessage("", Color.Black);

            txtAnswer.Enabled = true;
            btnSubmit.Enabled = true;
        }

        /// <summary>
        /// display question
        /// </summary>
        /// <param name="index">position in array of current question</param>
        private void ShowQuestion(int index)
        {
            // show Title property of 1st Question object in quiz array
            lblQuestion.Text = quiz[index].Title;
        }

        /// <summary>
        /// show message in response to user answer
        /// </summary>
        /// <param name="text">message to display</param>
        /// <param name="colour">text colour to use</param>
        private void ShowMessage(string text, Color colour)
        {
            lblMessage.Text = text;
            lblMessage.ForeColor = colour;
        }

        /// <summary>
        /// show % of correct answers
        /// </summary>
        /// <param name="correct"># correct answers</param>
        /// <param name="total"># of total questions</param>
        /// <returns>% w/o decimals</returns>
        private int GetPercentScore(int correct, int total)
        {
            if (total == 0)
            {
                return 0;
            }
            return correct * 100 / total;
        }

        /// <summary>
        /// determine letter grade based on % correct
        /// </summary>
        /// <param name="percent">correct %</param>
        /// <returns>letter grade</returns>
        private string GetGrade(int percent)
        {
            if (percent >= 90)
            {
                return "A";
            }
            else if (percent >= 80)
            {
                return "B";
            }
            else if (percent >= 70)
            {
                return "C";
            }
            else if (percent >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    // check for empty or all spaces answer
            //    if (String.IsNullOrWhiteSpace(txtAnswer.Text))
            //    {
            //        ShowMessage("Please enter an answer", Color.Red);
            //        txtAnswer.Focus();
            //        return;
            //    }

            //    // validate 1st answer as int since 1st answer is numeric
            //    int answer = int.Parse(txtAnswer.Text);

            //    if (answer == int.Parse(questions[currentQuestion, 1]))
            //    {
            //        ShowMessage("Correct", Color.Green);
            //        correctAnswers++;
            //    }
            //    else
            //    {
            //        // user entered a number but not the correct answer
            //        ShowMessage("Incorrect", Color.Red);
            //    }
            //}
            //catch (FormatException)
            //{
            //    ShowMessage("Enter a whole number", Color.Red);
            //    txtAnswer.Focus();  // what does Focus() do?
            //    return; // don't do anything else in this method
            //}
            //catch (OverflowException)
            //{
            //    ShowMessage("Input too large or too small", Color.Red);
            //    txtAnswer.Focus();
            //    return;
            //}

            // does user answer match the answer value for current question
            // use ToLower to compare both strings all lowercase
            if (quiz[currentQuestion].CheckAnswer(txtAnswer.Text) == true)
            { 
                ShowMessage("Correct", Color.Green);
                // add 1 to user's score
                correctAnswers++;
            }
            else
            {
                ShowMessage("Incorrect", Color.Red);
            }

            // move to next question
            currentQuestion++;

            // if there are more questions, show next question
            if (currentQuestion < questionCount) //s.GetLength(0))
            {
                ShowQuestion(currentQuestion);
            }
            else
            {
                FinishQuiz();
            }

            txtAnswer.Text = "";
        }

        /// <summary>
        /// show result and prevent re-submission
        /// </summary>
        private void FinishQuiz()
        {
            // disable Submit button as user has finished
            btnSubmit.Enabled = false;
            //lblQuestion.Text = $"Correct Answers: {correctAnswers}";
            int percent = GetPercentScore(correctAnswers, questionCount);
            string letterGrade = GetGrade(percent);
            lblQuestion.Text = $"Score: {correctAnswers}/{questionCount} ({percent})% - Grade: {letterGrade}";

            // save to leaderboard text file
            if (txtUsername.Text == "")
            {
                ShowMessage("Enter your username", Color.Red);
                return;
            }

            string username = txtUsername.Text;
            // AppendAllText() adds to file if it exists & creates it first if not
            // each write attempt starts on a new line
            System.IO.File.AppendAllText("leaderboard.txt", $"{username},{percent}{Environment.NewLine}");
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            // reset question count
            questionCount = 0;

            txtQuestionCount.Text = "";
            txtAnswer.Enabled = false;
            btnSubmit.Enabled = false;
            btnSetQuestionCount.Enabled = true;
            ShowMessage("Set # of Questions to Start", Color.Black);
            lblQuestion.Text = "";

            //StartQuiz();
            //// reset questions to start of array
            //currentQuestion = 0;

            //// reset score
            //correctAnswers = 0;

            //// update UI
            //ShowMessage("Enter your answer to start", Color.Black);
            //ShowQuestion(0);

            //btnSubmit.Enabled = true;
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            if (isDark == true)
            {
                BackColor = Color.Black;
                lblMessage.ForeColor = Color.White;
                lblQuestion.ForeColor = Color.White;
                txtAnswer.BackColor = Color.DimGray;
                btnSubmit.BackColor = Color.DarkSlateGray;
                btnSubmit.ForeColor = Color.White;
                btnRestart.BackColor = Color.DarkSlateGray;
                btnRestart.ForeColor = Color.White;
                btnTheme.BackColor = Color.DarkSlateGray;
                btnTheme.ForeColor = Color.White;
                isDark = false;
                lblTimeLimit.ForeColor = Color.White;
                lblQuestionCount.ForeColor = Color.White;
                btnSetTimeLimit.BackColor = Color.DarkSlateGray;
                btnSetTimeLimit.ForeColor = Color.White;
                btnSetQuestionCount.BackColor = Color.DarkSlateGray;
                btnSetQuestionCount.ForeColor = Color.White;
            }
            else
            {
                BackColor = Color.White;
                lblMessage.ForeColor = Color.Black;
                lblQuestion.ForeColor = Color.Black;
                txtAnswer.BackColor = Color.White;
                btnSubmit.BackColor = Color.DimGray;
                btnSubmit.ForeColor = Color.White;
                btnRestart.BackColor = Color.DimGray;
                btnRestart.ForeColor = Color.White;
                btnTheme.BackColor = Color.DimGray;
                btnTheme.ForeColor = Color.White;
                isDark = true;
                lblTimeLimit.ForeColor = Color.Black;
                lblQuestionCount.ForeColor = Color.Black;
                btnSetTimeLimit.BackColor = Color.DimGray;
                btnSetTimeLimit.ForeColor = Color.White;
                btnSetQuestionCount.BackColor = Color.DimGray;
                btnSetQuestionCount.ForeColor = Color.White;
            }
        }

        private void btnSetTimeLimit_Click(object sender, EventArgs e)
        {
            // ensure time limit is numeric.  alternative to try / catch
            // int.TryParse tries to convert a string to an int
            // if it fails, this returns false
            // if it succeeds, this returns true and gives an output of an int after the conversion
            if (int.TryParse(txtTimeLimit.Text, out int timeLimit) == false)
            {
                ShowMessage("Invalid Time Limit", Color.Red);
                txtTimeLimit.Focus();
            }
            else
            {
                // timeLimit must be > 0
                if (timeLimit < 1)
                {
                    ShowMessage("Invalid Time Limit", Color.Red);
                    txtTimeLimit.Focus();
                }
                else
                {
                    lblTimeLimit.Text = $"Time Limit: {timeLimit}";
                    ShowMessage("", Color.Black);
                }
            }

        }

        private void btnSetQuestionCount_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtQuestionCount.Text, out int numberOfQuestions) == false)
            {
                ShowMessage("Invalid Question Count", Color.Red);
                txtAnswer.Enabled = false;
                btnSubmit.Enabled = false;
            }
            else
            {
                if (numberOfQuestions < 1 || numberOfQuestions > quiz.Length)
                {
                    ShowMessage("Invalid Question Count", Color.Red);
                    txtAnswer.Enabled = false;
                    btnSubmit.Enabled = false;
                }
                else
                {
                    questionCount = numberOfQuestions;
                    StartQuiz();
                    btnSetQuestionCount.Enabled = false;
                }
            }
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            // create new form instance in memory
            var frmLeaderboard = new frmLeaderboard();

            frmLeaderboard.Show();
            // this.Hide();
        }
    }
}
