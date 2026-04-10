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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBoxHabits.SelectedItem != null)
            {
                listBoxCompleted.Items.Add(listBoxHabits.SelectedItem + " ✔");
            }
            else
            {
                MessageBox.Show("Select a habit first!");
            }
        }
    


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtHabit.Text == "")
            {
                MessageBox.Show("Enter a habit!");
                return;
            }

            listBoxHabits.Items.Add(txtHabit.Text);
        }
    }
}
