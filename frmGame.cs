using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Repeated_Number_Game
{
    public partial class frmGame : Form
    {
        private static Random random = new Random();
        private static string countDownSoundLocation = @"C:\Users\User\Downloads\countdown.wav";
        private static SoundPlayer countDownSound = new SoundPlayer(countDownSoundLocation);

        public static Color WrongAnswerColor = Color.FromArgb(192, 0, 0);
        public static Color CorrectAnswerColor = Color.FromArgb(0, 192, 0);
        
        public struct stGameResults
        {
            public byte NumberOfRounds;
            public byte CorrectAnswers;
            public byte WrongAnswers;
            public bool IsPassed;
            public byte TotalTimePlayed;
            public float AverageTimeForEachRound;
        }

        class clsRoundInfo
        {
            public byte[] NumbersArray = new byte[25];

            public byte RoundNumber = 1;
            public byte NumberToCheck;
            public byte CorrectAnswer;
            public byte? PlayerAnswer;
            public byte TimePlayed;
        }

        clsRoundInfo RoundInfo;
        stGameResults GameResults;
        byte TimerSeconds = 10;
        bool IsGameEnded = false;

        public frmGame(decimal NumberOfRounds)
        {
            InitializeComponent();
            
            GameResults.NumberOfRounds = Convert.ToByte(NumberOfRounds);
            RoundInfo = InitializeRound(1);
            UpdateForm();
            timer1.Start();
        }

        clsRoundInfo InitializeRound(byte RoundNumber)
        {
            clsRoundInfo RoundInfo = new clsRoundInfo();

            RoundInfo.RoundNumber = RoundNumber;
            RoundInfo.NumbersArray = RandomizeArray();
            RoundInfo.NumberToCheck = GetRandomNumber();
            RoundInfo.CorrectAnswer = CountNumberToCheckInArray(RoundInfo.NumberToCheck, RoundInfo.NumbersArray);

            return RoundInfo;
        }

        byte CountNumberToCheckInArray(byte numberToCheck, byte[] arr)
        {
            byte Count = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == numberToCheck)
                    Count++;
            }

            return Count;
        }

        byte GetRandomNumber(int From = 0, int To = 9)
        {
            return Convert.ToByte(random.Next(From, To + 1));
        }

        byte[] RandomizeArray(int From = 0, int To = 9, byte Length = 25)
        {
            byte[] arr = new byte[Length];

            for (int i = 0; i < arr.Length; i++)
                arr[i] = Convert.ToByte(random.Next(From, To));

            return arr;
        }

        void UpdateNumberToCheckLabels(byte NumberToCheck)
        {
            lblNumberToCheck.Text = NumberToCheck.ToString();
            lblNumberToCheckInPanel.Text = NumberToCheck.ToString();
        }

        void UpdateNumbersArrayUI(byte[] NumbersArray)
        {
            for (int i = 0; i < NumbersArray.Length; i++)
                this.Controls[$"btn{i+1}"].Text = NumbersArray[i].ToString();
        }

        void UpdateForm()
        {
            lblRoundNumber.Text = RoundInfo.RoundNumber.ToString();
            lblTotalRounds.Text = "/  " + GameResults.NumberOfRounds;
            UpdateNumberToCheckLabels(RoundInfo.NumberToCheck);
            UpdateNumbersArrayUI(RoundInfo.NumbersArray);
            TimerSeconds = 10;
            lblTimer.Text = TimerSeconds.ToString();
            lblAnswerResult.Visible = false;
            txtAnswer.Clear();
            txtAnswer.Focus();
        }

        void PerformCorrectAnswerAction()
        {
            lblAnswerResult.Text = "CORRECT!";
            lblAnswerResult.ForeColor = CorrectAnswerColor;
            GameResults.CorrectAnswers++;
        }

        void PerformWrongAnswerAction()
        {
            lblAnswerResult.Text = "WRONG!";
            lblAnswerResult.ForeColor = WrongAnswerColor;
            GameResults.WrongAnswers++;
        }

        void PerformTimeIsUpAction()
        {
            lblAnswerResult.Text = "TIME IS UP!";
            lblAnswerResult.ForeColor = WrongAnswerColor;
            GameResults.WrongAnswers++;
        }

        byte GetRoundTimePlayed()
        {
            return (byte)(10 - Convert.ToByte(lblTimer.Text));
        }

        async Task FreezeForm()
        {
            btnSubmit.Enabled = false;
            txtAnswer.Enabled = false;
            timer1.Stop(); 

            await Task.Delay(2000); 

            timer1.Start(); 
            btnSubmit.Enabled = true;
            txtAnswer.Enabled = true;
        }

        void GoToNextRound()
        {
            RoundInfo = InitializeRound(++RoundInfo.RoundNumber);
            UpdateForm();
            timer1.Start();
        }

        byte? GetPlayerAnswer()
        {
            return !string.IsNullOrWhiteSpace(txtAnswer.Text) ? (byte?)Convert.ToByte(txtAnswer.Text) : null;
        }

        float CalculateAvgTimeForEachRound()
        {
            return (float)GameResults.TotalTimePlayed / GameResults.NumberOfRounds;
        }

        void ShowGameResultsForm()
        {
            this.Hide(); 
            using (Form frm = new frmResults(GameResults))
            {

                frm.ShowDialog();
            }
            this.Close();
        }

        void EndGame()
        {
            if (IsGameEnded) return;
            IsGameEnded = true;

            GameResults.AverageTimeForEachRound = CalculateAvgTimeForEachRound();
            GameResults.IsPassed = GameResults.CorrectAnswers >= GameResults.WrongAnswers;
            ShowGameResultsForm();
        }

        async void EvaluateRound()
        {
            if (IsGameEnded) return;
            
            timer1.Stop();
            
            RoundInfo.PlayerAnswer = GetPlayerAnswer();  
            RoundInfo.TimePlayed = GetRoundTimePlayed();
            GameResults.TotalTimePlayed += RoundInfo.TimePlayed;

            lblAnswerResult.Visible = true;

            if (RoundInfo.PlayerAnswer == RoundInfo.CorrectAnswer)
                PerformCorrectAnswerAction();
            else if (TimerSeconds <= 0)
                PerformTimeIsUpAction();
            else
                PerformWrongAnswerAction();

            await FreezeForm();

            if (RoundInfo.RoundNumber < GameResults.NumberOfRounds)
                GoToNextRound();
            else
                EndGame();
        }

        bool AreDigits(string Str)
        {
            foreach (char ch in Str)
            {
                if (!char.IsDigit(ch))
                    return false;
            }

            return true;
        }

        bool IsValidAnswer()
        {
            return !string.IsNullOrWhiteSpace(txtAnswer.Text) && AreDigits(txtAnswer.Text);
        }

        void UpdateTimer()
        {
            if (TimerSeconds <= 0)
                EvaluateRound();
            else
            {
                TimerSeconds--;
                countDownSound.Play();
                lblTimer.Text = " " + TimerSeconds.ToString();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!IsValidAnswer() || IsGameEnded) return;
            
            if (RoundInfo.RoundNumber <= GameResults.NumberOfRounds)
                EvaluateRound();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!IsGameEnded)
                UpdateTimer();
        }

    }
}
