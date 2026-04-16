using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
            Text = "Daily Planner";
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                var task = txtTaskName.Text.Trim();
                var priority = cbPriority.SelectedItem as string;

                if (string.IsNullOrEmpty(task))
                {
                    MessageBox.Show("Task name cannot be empty.");
                    return;
                }
                if (string.IsNullOrEmpty(priority))
                {
                    MessageBox.Show("Please select a priority.");
                    return;
                }

                lstTasks.Items.Add($"{task} - {priority}");
                txtTaskName.Clear();
                cbPriority.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding task: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtTaskName.Clear();
            cbPriority.SelectedIndex = -1;
        }
    }
}