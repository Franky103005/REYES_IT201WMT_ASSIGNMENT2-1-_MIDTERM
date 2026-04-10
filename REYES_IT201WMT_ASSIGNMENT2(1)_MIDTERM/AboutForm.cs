using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REYES_IT201WMT_ASSIGNMENT2_1__MIDTERM
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();

            label1.Text = "Productivity Tracker System\n" +
                          "Developer: Your Name\n" +
                          "Version: 1.0";
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {

        }
    }
}
