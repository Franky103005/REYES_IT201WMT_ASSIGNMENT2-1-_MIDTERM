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
    public partial class FocusTimerForm : Form
    {
        Timer timer = new Timer();
        int timeLeft;
        public FocusTimerForm()
        {
            InitializeComponent();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
        }

        private void FocusTimerForm_Load(object sender, EventArgs e)
        {

        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                lblTimer.Text = timeLeft.ToString() + " sec";
            }
            else
            {
                timer.Stop();
                MessageBox.Show("Time's up!");
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int minutes = int.Parse(txtMinutes.Text);

                if (minutes <= 0)
                {
                    MessageBox.Show("Enter valid time!");
                    return;
                }

                timeLeft = minutes * 60;
                timer.Start();
            }
            catch
            {
                MessageBox.Show("Invalid input!");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }
    }
}
