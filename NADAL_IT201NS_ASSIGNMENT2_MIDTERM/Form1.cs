using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class MDIProductivityDashboard : Form
    {
        
        private DailyPlannerForm _dailyPlannerForm;
        private HabitTrackerForm _habitTrackerForm;
        private NotesForm _notesForm;
        private FocusTimerForm _focusTimerForm;
        private AboutForm _aboutForm;

        public MDIProductivityDashboard()
        {
            InitializeComponent();
            IsMdiContainer = true;
            Text = "MDI Productivity Dashboard";
        }

        private void OpenDailyPlanner(object sender, EventArgs e)
        {
            try
            {
                if (_dailyPlannerForm == null || _dailyPlannerForm.IsDisposed)
                {
                    _dailyPlannerForm = new DailyPlannerForm();
                    _dailyPlannerForm.MdiParent = this;
                    _dailyPlannerForm.Show();
                }
                else
                {
                    _dailyPlannerForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Daily Planner: " + ex.Message);
            }
        }

        private void OpenHabitTracker(object sender, EventArgs e)
        {
            try
            {
                if (_habitTrackerForm == null || _habitTrackerForm.IsDisposed)
                {
                    _habitTrackerForm = new HabitTrackerForm();
                    _habitTrackerForm.MdiParent = this;
                    _habitTrackerForm.Show();
                }
                else
                {
                    _habitTrackerForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Habit Tracker: " + ex.Message);
            }
        }

        private void OpenNotes(object sender, EventArgs e)
        {
            try
            {
                if (_notesForm == null || _notesForm.IsDisposed)
                {
                    _notesForm = new NotesForm();
                    _notesForm.MdiParent = this;
                    _notesForm.Show();
                }
                else
                {
                    _notesForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Notes: " + ex.Message);
            }
        }

        private void OpenFocusTimer(object sender, EventArgs e)
        {
            try
            {
                if (_focusTimerForm == null || _focusTimerForm.IsDisposed)
                {
                    _focusTimerForm = new FocusTimerForm();
                    _focusTimerForm.MdiParent = this;
                    _focusTimerForm.Show();
                }
                else
                {
                    _focusTimerForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Focus Timer: " + ex.Message);
            }
        }

        private void ExitApp(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CascadeWindows(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileHorizontal(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void TileVertical(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void OpenAbout(object sender, EventArgs e)
        {
            try
            {
                if (_aboutForm == null || _aboutForm.IsDisposed)
                {
                    _aboutForm = new AboutForm();
                    _aboutForm.MdiParent = this;
                    _aboutForm.Show();
                }
                else
                {
                    _aboutForm.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening About: " + ex.Message);
            }
        }
    }
}
