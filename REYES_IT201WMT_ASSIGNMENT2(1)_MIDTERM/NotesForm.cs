using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REYES_IT201WMT_ASSIGNMENT2_1__MIDTERM
{
    public partial class NotesForm : Form
    {
        public NotesForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtMinutes.Text == "")
            {
                MessageBox.Show("Write something!");
                return;
            }

            MessageBox.Show("Note Saved!");
        }

        private void txtMinutes_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMinutes.Clear();
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
