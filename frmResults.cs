using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Repeated_Number_Game
{
    public partial class frmResults : Form
    {
        frmGame.stGameResults _GameResults;

        public frmResults(frmGame.stGameResults GameResults)
        {
            InitializeComponent();

            _GameResults = GameResults;
        }

        void UpdatePassedFailedLabel()
        {
            if (_GameResults.IsPassed)
            {
                lblPassedFailed.Text = "PASSED";
                lblPassedFailed.ForeColor = frmGame.CorrectAnswerColor;
            }
            else
            {
                lblPassedFailed.Text = "FAILED";
                lblPassedFailed.ForeColor = frmGame.WrongAnswerColor;
            }
        }

        void UpdateUI()
        {
            UpdatePassedFailedLabel();

            lblRounds.Text = _GameResults.NumberOfRounds.ToString();
            lblCorrectAnswers.Text = _GameResults.CorrectAnswers.ToString();
            lblWrongAnswers.Text = _GameResults.WrongAnswers.ToString();
            lblTotalTimePlayed.Text = _GameResults.TotalTimePlayed.ToString() + 's';
            lblAvgTimePerRound.Text = _GameResults.AverageTimeForEachRound.ToString("F2") + 's';
        }

        private void frmResults_Load(object sender, EventArgs e)
        {
            UpdateUI();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //TODO: Add Sounds (win, lose, tick), icon for title, share it 
    }
}
