using System;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class NotesForm : Form
    {
        public NotesForm()
        {
            InitializeComponent();
            Text = "Notes / Journal";
        }

        private void BtnSaveNote_Click(object sender, EventArgs e)
        {
            try
            {
                var note = txtNotes.Text.Trim();
                if (string.IsNullOrEmpty(note))
                {
                    MessageBox.Show("Note cannot be empty.");
                    return;
                }
                lstSavedNotes.Items.Add(note);
                txtNotes.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving note: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtNotes.Clear();
        }
    }
}