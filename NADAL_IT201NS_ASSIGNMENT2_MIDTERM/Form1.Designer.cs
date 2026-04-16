namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    partial class MDIProductivityDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();

            
            var dashboardMenu = new System.Windows.Forms.ToolStripMenuItem("Dashboard");
            var dailyPlannerMenu = new System.Windows.Forms.ToolStripMenuItem("Daily Planner");
            var habitTrackerMenu = new System.Windows.Forms.ToolStripMenuItem("Habit Tracker");
            var notesMenu = new System.Windows.Forms.ToolStripMenuItem("Notes");
            var focusTimerMenu = new System.Windows.Forms.ToolStripMenuItem("Focus Timer");
            var exitMenu = new System.Windows.Forms.ToolStripMenuItem("Exit");

            var windowMenu = new System.Windows.Forms.ToolStripMenuItem("Window");
            var cascadeMenu = new System.Windows.Forms.ToolStripMenuItem("Cascade");
            var tileHMenu = new System.Windows.Forms.ToolStripMenuItem("Tile Horizontal");
            var tileVMenu = new System.Windows.Forms.ToolStripMenuItem("Tile Vertical");

            var helpMenu = new System.Windows.Forms.ToolStripMenuItem("Help");
            var aboutMenu = new System.Windows.Forms.ToolStripMenuItem("About");

            
            dailyPlannerMenu.Click += new System.EventHandler(this.OpenDailyPlanner);
            habitTrackerMenu.Click += new System.EventHandler(this.OpenHabitTracker);
            notesMenu.Click += new System.EventHandler(this.OpenNotes);
            focusTimerMenu.Click += new System.EventHandler(this.OpenFocusTimer);
            exitMenu.Click += new System.EventHandler(this.ExitApp);

            cascadeMenu.Click += new System.EventHandler(this.CascadeWindows);
            tileHMenu.Click += new System.EventHandler(this.TileHorizontal);
            tileVMenu.Click += new System.EventHandler(this.TileVertical);

            aboutMenu.Click += new System.EventHandler(this.OpenAbout);

            
            windowMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                cascadeMenu, tileHMenu, tileVMenu
            });

            helpMenu.DropDownItems.Add(aboutMenu);

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                dashboardMenu,
                dailyPlannerMenu,
                habitTrackerMenu,
                notesMenu,
                focusTimerMenu,
                exitMenu,
                windowMenu,
                helpMenu
            });

            
            var tsDaily = new System.Windows.Forms.ToolStripButton("Daily");
            var tsHabit = new System.Windows.Forms.ToolStripButton("Habit");
            var tsNotes = new System.Windows.Forms.ToolStripButton("Notes");
            var tsTimer = new System.Windows.Forms.ToolStripButton("Timer");
            var tsAbout = new System.Windows.Forms.ToolStripButton("About");

            tsDaily.Click += new System.EventHandler(this.OpenDailyPlanner);
            tsHabit.Click += new System.EventHandler(this.OpenHabitTracker);
            tsNotes.Click += new System.EventHandler(this.OpenNotes);
            tsTimer.Click += new System.EventHandler(this.OpenFocusTimer);
            tsAbout.Click += new System.EventHandler(this.OpenAbout);

            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                tsDaily, tsHabit, tsNotes, tsTimer, tsAbout
            });

            
            this.SuspendLayout();
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Name = "MDIProductivityDashboard";
            this.Text = "MDI Productivity Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

