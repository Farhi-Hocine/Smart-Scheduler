// Simple and clean WinForms UI design ONLY (no logic)
// Controls used: MonthCalendar, DateTimePicker, Timer, NotifyIcon

using System;
using System.Drawing;
using System.Windows.Forms;

namespace _06_DateTimePicker_MonthCalender
{
    public partial class Form3 : Form
    {
        private MonthCalendar monthCalendar1;
        private DateTimePicker dateTimePicker1;
        private Button btnSetReminder;
        private Label lblTitle;
        private Label lblDate;
        private Label lblTime;
        private Label lblStatus;
        private GroupBox groupBoxSchedule;
        private Timer timer1;
        private NotifyIcon notifyIcon1;

        public Form3()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            // helper for rounded corners
            System.Drawing.Drawing2D.GraphicsPath GetRoundRect(Rectangle r, int d)
            {
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }

            // Form
            this.Text = "Smart Scheduler";
            this.Size = new Size(520, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Title
            lblTitle = new Label();
            lblTitle.Text = "Smart Scheduler";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(150, 15);

            // GroupBox
            groupBoxSchedule = new GroupBox();
            groupBoxSchedule.Text = "Schedule Reminder";
            groupBoxSchedule.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            groupBoxSchedule.ForeColor = Color.FromArgb(52, 58, 64);
            groupBoxSchedule.Size = new Size(460, 320);
            groupBoxSchedule.Location = new Point(25, 60);
            groupBoxSchedule.BackColor = Color.White;

            // Rounded corners for GroupBox
            groupBoxSchedule.Paint += (s, e) =>
            {
                var rect = groupBoxSchedule.ClientRectangle;
                rect.Inflate(-1, -1);
                using (var path = GetRoundRect(rect, 15))
                {
                    groupBoxSchedule.Region = new Region(path);
                }
            };

            // Date Label
            lblDate = new Label();
            lblDate.Text = "Select Date";
            lblDate.Font = new Font("Segoe UI", 9);
            lblDate.ForeColor = Color.FromArgb(108, 117, 125);
            lblDate.Location = new Point(20, 30);
            lblDate.AutoSize = true;

            // MonthCalendar
            monthCalendar1 = new MonthCalendar();
            monthCalendar1.Location = new Point(20, 55);
            monthCalendar1.MaxSelectionCount = 1;
            

            // Time Label
            lblTime = new Label();
            lblTime.Text = "Select Time";
            lblTime.Font = new Font("Segoe UI", 9);
            lblTime.ForeColor = Color.FromArgb(108, 117, 125);
            lblTime.Location = new Point(260, 30);
            lblTime.AutoSize = true;

            // DateTimePicker
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Font = new Font("Segoe UI", 10);
            dateTimePicker1.Location = new Point(260, 55);
            dateTimePicker1.Width = 160;

            // Button (modern style)
            btnSetReminder = new Button();
            btnSetReminder.Text = "Set Reminder";
            btnSetReminder.Size = new Size(160, 45);
            btnSetReminder.Location = new Point(260, 120);
            btnSetReminder.BackColor = Color.FromArgb(0, 123, 255);
            btnSetReminder.ForeColor = Color.White;
            btnSetReminder.FlatStyle = FlatStyle.Flat;
            btnSetReminder.FlatAppearance.BorderSize = 0;
            btnSetReminder.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSetReminder.Cursor = Cursors.Hand;
            btnSetReminder.Click += BtnSetReminder_Click;

            // Rounded button
            btnSetReminder.Region = new Region(
                GetRoundRect(new Rectangle(0, 0, btnSetReminder.Width, btnSetReminder.Height), 20)
            );

            // Hover effect
            btnSetReminder.MouseEnter += (s, e) =>
            {
                btnSetReminder.BackColor = Color.FromArgb(0, 105, 217);
            };

            btnSetReminder.MouseLeave += (s, e) =>
            {
                btnSetReminder.BackColor = Color.FromArgb(0, 123, 255);
            };

            // Status Label
            lblStatus = new Label();
            lblStatus.Text = "No reminder set";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 400);

            // Timer
            timer1 = new Timer();
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;

            // NotifyIcon
            notifyIcon1 = new NotifyIcon();
            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Text = "Smart Scheduler";
            notifyIcon1.Visible = true;

            // Add controls
            groupBoxSchedule.Controls.Add(lblDate);
            groupBoxSchedule.Controls.Add(monthCalendar1);
            groupBoxSchedule.Controls.Add(lblTime);
            groupBoxSchedule.Controls.Add(dateTimePicker1);
            groupBoxSchedule.Controls.Add(btnSetReminder);

            this.Controls.Add(lblTitle);
            this.Controls.Add(groupBoxSchedule);
            this.Controls.Add(lblStatus);
        }
        private DateTime TargeDateTime;
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (TargeDateTime <= DateTime.Now)
            {
                timer1.Stop();

                notifyIcon1.BalloonTipTitle = "Reminder";
                notifyIcon1.BalloonTipText = "Your scheduled time has arrived!";
                notifyIcon1.ShowBalloonTip(3000);

                lblStatus.Text = "Reminder triggered!";
            }


        }

        private DateTime GetTargetDateTime()
        {
            DateTime dt = monthCalendar1.SelectionRange.Start;
            DateTime t = dateTimePicker1.Value;
            return dt.Date + t.TimeOfDay ;
        }
        private void BtnSetReminder_Click(object sender, EventArgs e)
        {
            TargeDateTime = GetTargetDateTime();


            if (TargeDateTime <= DateTime.Now)
            {
                MessageBox.Show("PLease choose next Date time","ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            startOperation(TargeDateTime);



        }
        private void startOperation(DateTime dt)
        {

            lblStatus.Text = "Next Reminder :" + TargeDateTime;

            timer1.Start();
        }
    }
}
