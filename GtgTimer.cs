using System;
using System.Drawing;
using System.Windows.Forms;

public class GtgTimer : Form
{
    // Permanent macOS Dark Mode Palette
    private Color bgMacDark = Color.FromArgb(28, 28, 30);       // System background
    private Color controlMacDark = Color.FromArgb(44, 44, 46); // Dropdown / Control background
    private Color accentAppleBlue = Color.FromArgb(10, 132, 255); // macOS Dark Accent Blue
    private Color textMacWhite = Color.FromArgb(242, 242, 247);  // Primary text
    private Color textMacGray = Color.FromArgb(142, 142, 147);   // Label subtext
    
    // Status Colors
    private Color statusGreen = Color.FromArgb(48, 209, 88);
    private Color statusOrange = Color.FromArgb(255, 159, 10);
    private Color statusRed = Color.FromArgb(255, 69, 58);

    private ComboBox cmbInterval, cmbStartHour, cmbEndHour;
    private Button btnToggle;
    private Label lblStatus, lblHeader;
    
    private Timer ticker;
    private NotifyIcon notifyIcon;
    
    private bool isRunning = false;
    private int lastTriggeredMinute = -1, lastTriggeredHour = -1;

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new GtgTimer());
    }

    public GtgTimer()
    {
        // 1. Form Configuration
        this.Text = "GTG Timer";
        this.Size = new Size(356, 380);
        this.BackColor = bgMacDark;
        this.ForeColor = textMacWhite;
        this.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Regular);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        // 2. Branding Header (Centered horizontally across the form width)
        lblHeader = new Label() {
            Text = "GTG Timer",
            Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold),
            ForeColor = textMacWhite,
            Location = new Point(0, 20),
            Size = new Size(340, 40),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // 3. Compact Layout UI Positions
        CreateLabel("Interval", 20, 80);
        cmbInterval = CreateModernCombo(new string[] { "Every 15 Minutes", "Every 30 Minutes", "Every 1 Hour" }, 20, 102, 300);

        CreateLabel("Start Time", 20, 150);
        cmbStartHour = CreateModernCombo(GetHoursArray(), 20, 172, 140);

        CreateLabel("End Time", 180, 150);
        cmbEndHour = CreateModernCombo(GetHoursArray(), 180, 172, 140);
        cmbStartHour.SelectedIndex = 8;  // Default 8 AM
        cmbEndHour.SelectedIndex = 17;   // Default 5 PM

        // 4. Status Monitor Panel
        lblStatus = new Label() {
            Text = "Status: Idle",
            Location = new Point(20, 225),
            Size = new Size(300, 35),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(44, 44, 46),
            ForeColor = textMacWhite,
            Font = new Font("Segoe UI Variable Small", 9F, FontStyle.Bold)
        };

        // 5. Execution Action Toggle
        btnToggle = new Button() {
            Text = "Start Tracking",
            Location = new Point(20, 275),
            Size = new Size(300, 45),
            FlatStyle = FlatStyle.Flat,
            BackColor = accentAppleBlue,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Variable Display", 10.5F, FontStyle.Bold)
        };
        btnToggle.FlatAppearance.BorderSize = 0;
        btnToggle.Click += new EventHandler(BtnToggle_Click);

        this.Controls.AddRange(new Control[] { 
            lblHeader, cmbInterval, cmbStartHour, cmbEndHour, 
            lblStatus, btnToggle 
        });

        // Core Engines
        ticker = new Timer();
        ticker.Interval = 1000;
        ticker.Tick += new EventHandler(Ticker_Tick);
        
        notifyIcon = new NotifyIcon() { Visible = true, Text = "GTG Timer" };
        try { notifyIcon.Icon = this.Icon; } catch { }
        
        this.FormClosing += new FormClosingEventHandler(GtgTimer_FormClosing);
    }

    private void CreateLabel(string txt, int x, int y) {
        Label l = new Label() { 
            Text = txt, 
            Location = new Point(x, y), 
            Size = new Size(150, 18), 
            ForeColor = textMacGray, 
            Font = new Font("Segoe UI Variable Small", 8F, FontStyle.Bold) 
        };
        this.Controls.Add(l);
    }

    private ComboBox CreateModernCombo(string[] items, int x, int y, int width) {
        ComboBox c = new ComboBox() { 
            Location = new Point(x, y), 
            Size = new Size(width, 30), 
            DropDownStyle = ComboBoxStyle.DropDownList, 
            FlatStyle = FlatStyle.Flat,
            BackColor = controlMacDark,
            ForeColor = textMacWhite
        };
        c.Items.AddRange(items);
        c.SelectedIndex = 0;
        return c;
    }

    private string[] GetHoursArray() {
        return new string[] { "12 AM", "1 AM", "2 AM", "3 AM", "4 AM", "5 AM", "6 AM", "7 AM", "8 AM", "9 AM", "10 AM", "11 AM",
                              "12 PM", "1 PM", "2 PM", "3 PM", "4 PM", "5 PM", "6 PM", "7 PM", "8 PM", "9 PM", "10 PM", "11 PM" };
    }

    private void BtnToggle_Click(object sender, EventArgs e) {
        if (!isRunning) {
            isRunning = true;
            btnToggle.Text = "Stop Tracking";
            btnToggle.BackColor = statusRed;
            SetInputs(false);
            lblStatus.Text = "Status: Monitoring";
            lblStatus.ForeColor = statusGreen;
            ticker.Start();
        } else {
            isRunning = false;
            btnToggle.Text = "Start Tracking";
            btnToggle.BackColor = accentAppleBlue;
            SetInputs(true);
            lblStatus.Text = "Status: Idle";
            lblStatus.ForeColor = textMacWhite;
            ticker.Stop();
        }
    }

    private void SetInputs(bool state) {
        cmbInterval.Enabled = cmbStartHour.Enabled = cmbEndHour.Enabled = state;
    }

    private void Ticker_Tick(object sender, EventArgs e) {
        DateTime now = DateTime.Now;
        int currentHour = now.Hour, currentMinute = now.Minute;
        int start = cmbStartHour.SelectedIndex, end = cmbEndHour.SelectedIndex;
        bool inWindow = (start <= end) ? (currentHour >= start && currentHour < end) : (currentHour >= start || currentHour < end);

        if (!inWindow) {
            lblStatus.Text = "Status: Outside Active Hours";
            lblStatus.ForeColor = statusOrange;
            return;
        }

        int interval = cmbInterval.SelectedIndex == 0 ? 15 : (cmbInterval.SelectedIndex == 1 ? 30 : 60);
        if (currentMinute % interval == 0 && (lastTriggeredMinute != currentMinute || lastTriggeredHour != currentHour)) {
            TriggerAlarm();
            lastTriggeredMinute = currentMinute;
            lastTriggeredHour = currentHour;
        }
    }

    private void TriggerAlarm() {
        MessageBox.Show("Time for your scheduled activity check!", "GTG Timer", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
    }

    private void GtgTimer_FormClosing(object sender, FormClosingEventArgs e) {
        notifyIcon.Visible = false;
        notifyIcon.Dispose();
    }
}