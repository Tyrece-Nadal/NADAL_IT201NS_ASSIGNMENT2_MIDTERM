using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
            Text = "Habit Tracker";
        }

        private void BtnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                var habit = txtHabitName.Text.Trim();
                if (string.IsNullOrEmpty(habit))
                {
                    MessageBox.Show("Habit name cannot be empty.");
                    return;
                }
                lstHabits.Items.Add(habit);
                txtHabitName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding habit: " + ex.Message);
            }
        }

        private void BtnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstHabits.SelectedItem == null)
                {
                    MessageBox.Show("Select a habit to mark as done.");
                    return;
                }
                var item = lstHabits.SelectedItem.ToString();
                lstCompleted.Items.Add(item);
                lstHabits.Items.Remove(lstHabits.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking habit done: " + ex.Message);
            }
        }
    }
}