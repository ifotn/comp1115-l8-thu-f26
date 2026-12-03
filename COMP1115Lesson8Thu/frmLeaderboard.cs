using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace COMP1115Lesson8Thu
{
    public partial class frmLeaderboard : Form
    {
        public frmLeaderboard()
        {
            InitializeComponent();
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            // clear existing list
            lvwLeaderboard.Items.Clear();

            // create list to hold scores from leaderboard.txt
            List<(string Username, int Score)> scores = new List<(string Username, int Score)>();

            // check if file exists - ! means NOT
            if (System.IO.File.Exists("leaderboard.txt") == false) return;

            // read all lines from leaderboard.txt storing in array
            string[] lines = System.IO.File.ReadAllLines("leaderboard.txt");

            // add each line to listview, splitting username and score with the ,
            foreach (string line in lines)
            {
                // divide each line into values separated by the ,
                string[] parts = line.Split(',');
                
                // populate list from array for safe type checking and later features
                if (parts.Length == 2)
                {
                    // verify Score is int, if so, add to list
                    // if 2nd value isn't an int, don't add to list, just ignore it
                    if (int.TryParse(parts[1], out int score)) {
                        scores.Add((parts[0], score));
                    }
                }
                //lvwLeaderboard.Items.Add(new ListViewItem(new[] { parts[0], parts[1] }));
            }

            // sort list in descending order high to low
            scores.Sort((a, b) => b.Score.CompareTo(a.Score));

            // remove all but top 5 scores
            if (scores.Count > 5)
            {
                scores.RemoveRange(5, scores.Count - 5);
            }

            // now populate ListView from List instead the array
            foreach (var score in scores)
            {
                lvwLeaderboard.Items.Add(new ListViewItem(new[] { score.Username, score.Score.ToString() }));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
