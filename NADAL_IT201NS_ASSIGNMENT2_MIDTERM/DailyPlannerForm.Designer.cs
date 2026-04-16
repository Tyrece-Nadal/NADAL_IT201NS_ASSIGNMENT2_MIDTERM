namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    partial class DailyPlannerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTask;
        private System.Windows.Forms.TextBox txtTaskName;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cbPriority;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstTasks;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTask = new System.Windows.Forms.Label();
            this.txtTaskName = new System.Windows.Forms.TextBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cbPriority = new System.Windows.Forms.ComboBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lstTasks = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            // lblTask
            this.lblTask.AutoSize = true;
            this.lblTask.Location = new System.Drawing.Point(12, 15);
            this.lblTask.Text = "Task Name:";

            // txtTaskName
            this.txtTaskName.Location = new System.Drawing.Point(90, 12);
            this.txtTaskName.Width = 200;

            // lblPriority
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(12, 45);
            this.lblPriority.Text = "Priority:";

            // cbPriority
            this.cbPriority.Location = new System.Drawing.Point(90, 42);
            this.cbPriority.Width = 120;
            this.cbPriority.Items.AddRange(new object[] { "High", "Medium", "Low" });

            // btnAddTask
            this.btnAddTask.Location = new System.Drawing.Point(15, 75);
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.Click += new System.EventHandler(this.BtnAddTask_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(110, 75);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // lstTasks
            this.lstTasks.Location = new System.Drawing.Point(15, 110);
            this.lstTasks.Width = 350;
            this.lstTasks.Height = 200;

            // Form
            this.ClientSize = new System.Drawing.Size(400, 330);
            this.Controls.Add(this.lblTask);
            this.Controls.Add(this.txtTaskName);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.cbPriority);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lstTasks);
            this.Name = "DailyPlannerForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}