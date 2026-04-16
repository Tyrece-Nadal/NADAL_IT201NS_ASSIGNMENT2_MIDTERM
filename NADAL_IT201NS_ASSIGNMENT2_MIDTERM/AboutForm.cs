using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            Width = 400;
            Height = 200;
            var lbl = new Label();
            lbl.AutoSize = true;
            lbl.Location = new System.Drawing.Point(12, 12);
            lbl.Text = "Productivity & Habit Tracker MDI System\nDeveloper: Student Name\nVersion: 1.0\nDescription: Simple MDI app to manage tasks, habits, notes and focus timer.";
            Controls.Add(lbl);
        }
    }
}