using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06_DateTimePicker_MonthCalender
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            lb.Text = dtp.Text + Environment.NewLine;
            lb.Text += dtp.Value.ToString("ddd-MMM-yyyy") + Environment.NewLine;
            lb.Text += dtp.Value.ToString("dd-MM-yyyy") + Environment.NewLine;
            lb.Text += dtp.Value.ToString("ddd/MMMM/yyyy") + Environment.NewLine;

        }

        private void lb_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            Console.WriteLine(monthCalendar1.SelectionRange.ToString());  
            Console.WriteLine(monthCalendar1.SelectionStart.ToShortDateString());
            Console.WriteLine(monthCalendar1.SelectionRange.Start.ToString("dd-MMMM-yyyy"));
        }
    }
}
