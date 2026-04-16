namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    partial class NotesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSaveNote;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstSavedNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSaveNote = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lstSavedNotes = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            // txtNotes
            this.txtNotes.Location = new System.Drawing.Point(12, 12);
            this.txtNotes.Multiline = true;
            this.txtNotes.Width = 400;
            this.txtNotes.Height = 180;

            // btnSaveNote
            this.btnSaveNote.Location = new System.Drawing.Point(12, 200);
            this.btnSaveNote.Text = "Save Note";
            this.btnSaveNote.Click += new System.EventHandler(this.BtnSaveNote_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(110, 200);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // lstSavedNotes
            this.lstSavedNotes.Location = new System.Drawing.Point(12, 240);
            this.lstSavedNotes.Width = 400;
            this.lstSavedNotes.Height = 150;

            // Form
            this.ClientSize = new System.Drawing.Size(430, 410);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnSaveNote);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lstSavedNotes);
            this.Name = "NotesForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}