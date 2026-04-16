namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    partial class FocusTimerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.TextBox txtMinutes;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblTime;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblMinutes = new System.Windows.Forms.Label();
            this.txtMinutes = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblTime = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // lblMinutes
            this.lblMinutes.AutoSize = true;
            this.lblMinutes.Location = new System.Drawing.Point(12, 15);
            this.lblMinutes.Text = "Minutes:";

            // txtMinutes
            this.txtMinutes.Location = new System.Drawing.Point(80, 12);
            this.txtMinutes.Width = 80;

            // btnStart
            this.btnStart.Location = new System.Drawing.Point(180, 10);
            this.btnStart.Text = "Start";
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);

            // btnStop
            this.btnStop.Location = new System.Drawing.Point(260, 10);
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);

            // lblTime
            this.lblTime.Location = new System.Drawing.Point(12, 50);
            this.lblTime.Width = 200;
            this.lblTime.Height = 30;
            this.lblTime.Text = "00:00";
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);

            // Form
            this.ClientSize = new System.Drawing.Size(360, 100);
            this.Controls.Add(this.lblMinutes);
            this.Controls.Add(this.txtMinutes);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblTime);
            this.Name = "FocusTimerForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}