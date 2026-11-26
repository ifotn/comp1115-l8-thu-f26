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

            // check if file exists - ! means NOT
            if (System.IO.File.Exists("leaderboard.txt") == false) return;

            // read all lines from leaderboard.txt storing in array
            string[] lines = System.IO.File.ReadAllLines("leaderboard.txt");

            // add each line to listview, splitting username and score with the ,
            foreach (string line in lines)
            {
                // divide each line into values separated by the ,
                string[] parts = line.Split(',');
                //string username = parts[0];
                //string score = parts[1];

                lvwLeaderboard.Items.Add(new ListViewItem(new[] { parts[0], parts[1] }));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
