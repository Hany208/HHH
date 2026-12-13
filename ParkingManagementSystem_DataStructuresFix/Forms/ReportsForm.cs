using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ParkingManagementSystem_WinForms.Services;

namespace ParkingManagementSystem_WinForms.Forms
{
    public class ReportsForm : Form
    {
        private readonly ReportManager reports;
        private ComboBox cmbPeriod;
        private DateTimePicker datePicker;
        private Label lblEntries, lblExits, lblRevenue, lblInside, lblPeak;
        private DataGridView grid;
        private Panel chartPanel;
        private ParkingReport currentReport;
        private readonly PrintDocument printDocument = new PrintDocument();
        private int printRow;

        private readonly Color navy = Color.FromArgb(232, 239, 248);
        private readonly Color blue = Color.FromArgb(69, 139, 218);
        private readonly Color background = Color.FromArgb(19, 26, 40);
        private readonly Color surface = Color.FromArgb(31, 42, 60);
        private readonly Color surfaceAlt = Color.FromArgb(37, 50, 70);
        private readonly Color border = Color.FromArgb(55, 70, 91);
        private readonly Color muted = Color.FromArgb(164, 180, 201);
        private readonly Color green = Color.FromArgb(36, 166, 145);

        public ReportsForm(ParkingManager manager)
        {
            reports = new ReportManager(manager);
            BuildUi();
            printDocument.PrintPage += PrintDocument_PrintPage;
            GenerateReport();
        }

        private void BuildUi()
        {
            Text = "Parking Management - Reports";
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(900, 650);
            BackColor = background;
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.No;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(22), BackColor = background };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0, 0, 0, 10) };
            var title = new Label { Text = "REPORTS DASHBOARD", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = navy, AutoSize = true, Margin = new Padding(0, 0, 0, 2) };
            var subtitle = new Label { Text = "Parking activity and revenue overview", ForeColor = muted, AutoSize = true, Margin = new Padding(3, 0, 0, 0) };
            header.Controls.Add(title); header.Controls.Add(subtitle); root.Controls.Add(header, 0, 0);

            var filter = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(14) };
            filter.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, filter.ClientRectangle, border, ButtonBorderStyle.Solid);
            var lblPeriod = new Label { Text = "Report period", AutoSize = true, ForeColor = navy, Location = new Point(18, 12) };
            cmbPeriod = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(18, 36), Width = 180, Font = new Font("Segoe UI", 10) };
            cmbPeriod.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" }); cmbPeriod.SelectedIndex = 0; cmbPeriod.BackColor = Color.FromArgb(43, 55, 75); cmbPeriod.ForeColor = Color.FromArgb(232, 239, 248);
            var lblDate = new Label { Text = "Select date", AutoSize = true, ForeColor = navy, Location = new Point(220, 12) };
            datePicker = new DateTimePicker { Format = DateTimePickerFormat.Long, Location = new Point(220, 36), Width = 220, MaxDate = DateTime.Today, CalendarMonthBackground = surface, CalendarForeColor = navy };
            var btnGenerate = CreateButton("Generate report", blue, 460, 33, 160, 38); btnGenerate.Click += (s, e) => GenerateReport();
            var btnPrint = CreateButton("Print report", green, 632, 33, 135, 38); btnPrint.Click += PrintReport;
            var btnPdf = CreateButton("Save PDF", Color.FromArgb(198, 91, 91), 778, 33, 120, 38); btnPdf.Click += SaveReportPdf;
            filter.Controls.AddRange(new Control[] { lblPeriod, cmbPeriod, lblDate, datePicker, btnGenerate, btnPrint, btnPdf });
            root.Controls.Add(filter, 0, 1);

            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, Padding = new Padding(0, 10, 0, 5) };
            for (int i = 0; i < 5; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            lblEntries = AddCard(cards, 0, "CARS ENTERED", "0", blue);
            lblExits = AddCard(cards, 1, "CARS EXITED", "0", Color.FromArgb(220, 116, 105));
            lblRevenue = AddCard(cards, 2, "COLLECTED REVENUE", "0.00 EGP", green);
            lblInside = AddCard(cards, 3, "INSIDE AT PERIOD END", "0", Color.FromArgb(151, 123, 213));
            lblPeak = AddCard(cards, 4, "PEAK ENTRY HOUR", "N/A", Color.FromArgb(218, 168, 83));
            root.Controls.Add(cards, 0, 2);

            var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            var tablePanel = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(12) };
            var tableTitle = new Label { Text = "VEHICLE ACTIVITY", Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = navy };
            grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = surfaceAlt, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false, GridColor = border };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 42, 62); grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(245, 249, 255); grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold); grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9); grid.DefaultCellStyle.BackColor = surface; grid.DefaultCellStyle.ForeColor = Color.FromArgb(222, 231, 243); grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(31, 43, 62); grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 91, 116); grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(245, 249, 255); grid.RowTemplate.Height = 32;
            grid.Columns.Add("Plate", "License Plate"); grid.Columns.Add("Owner", "Owner"); grid.Columns.Add("Spot", "Spot"); grid.Columns.Add("Entry", "Entry Time"); grid.Columns.Add("Exit", "Exit Time"); grid.Columns.Add("Fee", "Fee (EGP)"); grid.Columns.Add("Payment", "Payment");
            tablePanel.Controls.Add(grid); tablePanel.Controls.Add(tableTitle);
            content.Controls.Add(tablePanel, 0, 0);

            var chartHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(14), Margin = new Padding(12, 0, 0, 0) };
            var chartTitle = new Label { Text = "REVENUE BY DAY", Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = navy };
            chartPanel = new Panel { Dock = DockStyle.Fill, BackColor = surface };
            chartPanel.Paint += DrawChart;
            var note = new Label { Text = "Revenue includes completed and collected exit fees only.", Dock = DockStyle.Bottom, Height = 42, ForeColor = muted, Font = new Font("Segoe UI", 8.5F) };
            chartHost.Controls.Add(chartPanel); chartHost.Controls.Add(note); chartHost.Controls.Add(chartTitle);
            content.Controls.Add(chartHost, 1, 0);
            root.Controls.Add(content, 0, 3);
        }

        private Label AddCard(TableLayoutPanel parent, int column, string caption, string value, Color accent)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(12) };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, border, ButtonBorderStyle.Solid);
            var top = new Label { Text = caption, Dock = DockStyle.Top, Height = 25, ForeColor = muted, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            var valueLabel = new Label { Text = value, Dock = DockStyle.Fill, ForeColor = accent, Font = new Font("Segoe UI", 17, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            card.Controls.Add(valueLabel); card.Controls.Add(top); parent.Controls.Add(card, column, 0);
            return valueLabel;
        }

        private Button CreateButton(string text, Color color, int x, int y, int width, int height)
        {
            var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height), BackColor = color, ForeColor = Color.FromArgb(250, 252, 255), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderSize = 0; button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.12f); button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.08f); return button;
        }

        private void GenerateReport()
        {
            ReportPeriod period = cmbPeriod.SelectedIndex == 1 ? ReportPeriod.Weekly : cmbPeriod.SelectedIndex == 2 ? ReportPeriod.Monthly : ReportPeriod.Daily;
            currentReport = reports.Generate(period, datePicker.Value);
            lblEntries.Text = currentReport.Entries.ToString("N0");
            lblExits.Text = currentReport.Exits.ToString("N0");
            lblRevenue.Text = currentReport.Revenue.ToString("N2") + " EGP";
            lblInside.Text = currentReport.CarsInsideAtEnd.ToString("N0");
            lblPeak.Text = currentReport.PeakEntryHour;
            Text = "Reports Dashboard - " + currentReport.StartDate.ToString("dd MMM yyyy") + " to " + currentReport.EndDate.ToString("dd MMM yyyy");

            grid.Rows.Clear();
            foreach (var record in currentReport.Records)
                grid.Rows.Add(record.Car.LicensePlate, record.Car.OwnerName, record.SpotNumber,
                    record.EntryTime.ToString("dd/MM/yy HH:mm"), record.ExitTime.HasValue ? record.ExitTime.Value.ToString("dd/MM/yy HH:mm") : "Still inside",
                    record.Fee.ToString("0.00"), record.PaymentCollected ? "Collected" : "Not collected");
            chartPanel.Invalidate();
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            if (currentReport == null || currentReport.RevenueByDay.Count == 0) return;
            Graphics g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int left = 42, bottom = chartPanel.Height - 35, top = 20, right = chartPanel.Width - 12;
            int plotHeight = Math.Max(30, bottom - top); int plotWidth = Math.Max(30, right - left);
            decimal max = Math.Max(1, currentReport.RevenueByDay.Max(x => x.Value));
            using var axis = new Pen(border);
            using var barBrush = new SolidBrush(Color.FromArgb(36, 166, 145));
            using var textBrush = new SolidBrush(muted);
            using var font = new Font("Segoe UI", 8);
            g.DrawLine(axis, left, top, left, bottom); g.DrawLine(axis, left, bottom, right, bottom);
            int count = currentReport.RevenueByDay.Count; float slot = (float)plotWidth / count; float barWidth = Math.Max(3, slot * 0.58f);
            for (int i = 0; i < count; i++)
            {
                var item = currentReport.RevenueByDay[i];
                float height = (float)(item.Value / max) * (plotHeight - 12);
                float x = left + i * slot + (slot - barWidth) / 2;
                g.FillRectangle(barBrush, x, bottom - height, barWidth, Math.Max(1, height));
                if (count <= 10 || i % Math.Max(1, count / 8) == 0)
                    g.DrawString(item.Key, font, textBrush, x - 5, bottom + 5);
            }
            g.DrawString("EGP", font, textBrush, 3, 2);
        }

        private void PrintReport(object sender, EventArgs e)
        {
            if (currentReport == null) return;
            try
            {
                printRow = 0;
                using var preview = new PrintPreviewDialog
                {
                    Document = printDocument,
                    Width = 1100,
                    Height = 800,
                    StartPosition = FormStartPosition.CenterParent
                };
                preview.ShowDialog(this);
                printRow = 0;
                using var dialog = new PrintDialog { Document = printDocument, UseEXDialog = true, AllowSomePages = false };
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    printRow = 0;
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to print the report: " + ex.Message, "Print error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveReportPdf(object sender, EventArgs e)
        {
            if (currentReport == null) return;

            string pdfPrinter = null;
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (string.Equals(printer, "Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                {
                    pdfPrinter = printer;
                    break;
                }
            }

            if (pdfPrinter == null)
            {
                MessageBox.Show("Microsoft Print to PDF is not installed or enabled on this Windows device. You can use Print report and choose another available printer.",
                    "PDF printer not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Save parking report as PDF",
                Filter = "PDF files (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                FileName = "Parking_Report_" + currentReport.StartDate.ToString("yyyyMMdd") + ".pdf",
                OverwritePrompt = true
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK) return;

            PrinterSettings previousPrinterSettings = printDocument.PrinterSettings;
            PrintController previousPrintController = printDocument.PrintController;
            try
            {
                printRow = 0;
                printDocument.PrinterSettings = new PrinterSettings
                {
                    PrinterName = pdfPrinter,
                    PrintToFile = true,
                    PrintFileName = saveDialog.FileName
                };
                printDocument.PrintController = new StandardPrintController();
                printDocument.Print();
                MessageBox.Show("PDF report saved successfully:\n" + saveDialog.FileName,
                    "Report saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save the PDF report: " + ex.Message,
                    "PDF error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                printRow = 0;
                printDocument.PrinterSettings = previousPrinterSettings;
                printDocument.PrintController = previousPrintController;
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics; float y = 45; float left = 45;
            using var titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
            using var bold = new Font("Segoe UI", 10, FontStyle.Bold);
            using var normal = new Font("Segoe UI", 9);
            using var brush = new SolidBrush(Color.Black);
            g.DrawString("PARKING MANAGEMENT - REPORT", titleFont, brush, left, y); y += 42;
            g.DrawString("Period: " + currentReport.StartDate.ToString("dd/MM/yyyy") + " - " + currentReport.EndDate.ToString("dd/MM/yyyy"), normal, brush, left, y); y += 25;
            g.DrawString("Entries: " + currentReport.Entries + "     Exits: " + currentReport.Exits + "     Cars inside at period end: " + currentReport.CarsInsideAtEnd, bold, brush, left, y); y += 22;
            g.DrawString("Collected revenue: " + currentReport.Revenue.ToString("0.00") + " EGP     Peak entry hour: " + currentReport.PeakEntryHour, bold, brush, left, y); y += 32;
            g.DrawLine(Pens.Gray, left, y, e.MarginBounds.Right, y); y += 10;
            g.DrawString("Plate", bold, brush, left, y); g.DrawString("Owner", bold, brush, left + 100, y); g.DrawString("Entry", bold, brush, left + 230, y); g.DrawString("Exit", bold, brush, left + 355, y); g.DrawString("Fee", bold, brush, left + 485, y); y += 22;
            while (printRow < currentReport.Records.Count && y < e.MarginBounds.Bottom - 25)
            {
                var r = currentReport.Records[printRow++];
                g.DrawString(r.Car.LicensePlate, normal, brush, left, y);
                g.DrawString(r.Car.OwnerName, normal, brush, left + 100, y);
                g.DrawString(r.EntryTime.ToString("dd/MM HH:mm"), normal, brush, left + 230, y);
                g.DrawString(r.ExitTime.HasValue ? r.ExitTime.Value.ToString("dd/MM HH:mm") : "Inside", normal, brush, left + 355, y);
                g.DrawString(r.Fee.ToString("0.00"), normal, brush, left + 485, y); y += 20;
            }
            e.HasMorePages = printRow < currentReport.Records.Count;
        }
    }
}
