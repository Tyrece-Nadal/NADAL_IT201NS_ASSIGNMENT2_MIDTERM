namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    partial class HabitTrackerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHabit;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.ListBox lstHabits;
        private System.Windows.Forms.ListBox lstCompleted;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHabit = new System.Windows.Forms.Label();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.lstHabits = new System.Windows.Forms.ListBox();
            this.lstCompleted = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            // lblHabit
            this.lblHabit.AutoSize = true;
            this.lblHabit.Location = new System.Drawing.Point(12, 15);
            this.lblHabit.Text = "Habit Name:";

            // txtHabitName
            this.txtHabitName.Location = new System.Drawing.Point(90, 12);
            this.txtHabitName.Width = 200;

            // btnAddHabit
            this.btnAddHabit.Location = new System.Drawing.Point(300, 10);
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.Click += new System.EventHandler(this.BtnAddHabit_Click);

            // lstHabits
            this.lstHabits.Location = new System.Drawing.Point(15, 45);
            this.lstHabits.Width = 200;
            this.lstHabits.Height = 200;

            // btnMarkDone
            this.btnMarkDone.Location = new System.Drawing.Point(230, 45);
            this.btnMarkDone.Text = "Mark as Done";
            this.btnMarkDone.Click += new System.EventHandler(this.BtnMarkDone_Click);

            // lstCompleted
            this.lstCompleted.Location = new System.Drawing.Point(330, 45);
            this.lstCompleted.Width = 200;
            this.lstCompleted.Height = 200;

            // Form
            this.ClientSize = new System.Drawing.Size(560, 270);
            this.Controls.Add(this.lblHabit);
            this.Controls.Add(this.txtHabitName);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.lstHabits);
            this.Controls.Add(this.btnMarkDone);
            this.Controls.Add(this.lstCompleted);
            this.Name = "HabitTrackerForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}