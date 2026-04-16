using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class FocusTimerForm : Form
    {
        private Timer _timer;
        private int _remainingSeconds;

        public FocusTimerForm()
        {
            InitializeComponent();
            Text = "Focus Timer";
            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Please enter minutes.");
                    return;
                }

                if (!int.TryParse(txtMinutes.Text.Trim(), out int minutes))
                {
                    MessageBox.Show("Minutes must be numeric.");
                    return;
                }

                if (minutes <= 0)
                {
                    MessageBox.Show("Minutes should be greater than zero.");
                    return;
                }

                _remainingSeconds = minutes * 60;
                UpdateTimeLabel();
                _timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting timer: " + ex.Message);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            _timer.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (_remainingSeconds > 0)
                {
                    _remainingSeconds--;
                    UpdateTimeLabel();
                }
                else
                {
                    _timer.Stop();
                    MessageBox.Show("Time is up!");
                }
            }
            catch (Exception ex)
            {
                _timer.Stop();
                MessageBox.Show("Timer error: " + ex.Message);
            }
        }

        private void UpdateTimeLabel()
        {
            var ts = TimeSpan.FromSeconds(_remainingSeconds);
            lblTime.Text = ts.ToString(@"mm\:ss");
        }
    }
}