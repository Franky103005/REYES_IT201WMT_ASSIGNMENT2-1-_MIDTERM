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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void txtTask_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTask.Text == "" || cmbPriority.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            listBoxTasks.Items.Add(txtTask.Text + " - " + cmbPriority.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTask.Clear();
 
        }
    }
}
