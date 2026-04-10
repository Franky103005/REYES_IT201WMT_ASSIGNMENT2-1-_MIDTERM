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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DailyPlannerForm f = new DailyPlannerForm();
            f.MdiParent = this;
            f.Show();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HabitTrackerForm f = new HabitTrackerForm();
            f.MdiParent = this;
            f.Show();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HabitTrackerForm f = new HabitTrackerForm();
            f.MdiParent = this;
            f.Show();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FocusTimerForm f = new FocusTimerForm();
            f.MdiParent = this;
            f.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void windowToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutForm f = new AboutForm();
            f.MdiParent = this;
            f.Show();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is MdiClient)
                {
                    ctrl.BackColor = Color.LightYellow;
                }
            }
        }
    }
}
