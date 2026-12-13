using System;
using System.Drawing;
using System.Windows.Forms;
using ParkingManagementSystem_WinForms.Models;
using ParkingManagementSystem_WinForms.Services;
using ParkingManagementSystem_WinForms.Forms;

namespace ParkingManagementSystem_WinForms
{
    public class MainForm : Form
    {
        private ParkingManager manager;

        private TextBox txtPlate;
        private TextBox txtOwner;
        private ComboBox cmbType;
        private DataGridView grid;
        private Label lblTotal;
        private Label lblAvailable;
        private Label lblOccupied;
        private Label lblWaiting;
        private ListBox lstWaiting;
        private ListBox lstHistory;
        private ListBox lstOperations;

        public MainForm()
        {
            manager = new ParkingManager(10);
            BuildForm();
            RefreshAll();
        }

        private void BuildForm()
        {
            Text = "Parking Management System";
            Size = new Size(1280, 850);
            MinimumSize = new Size(1050, 720);
            WindowState = FormWindowState.Maximized;
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(19, 26, 40);
            Font = new Font("Segoe UI", 10);

            Label title = new Label();
            title.Text = "PARKING MANAGEMENT SYSTEM";
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(232, 239, 248);
            title.Location = new Point(25, 18);
            title.Size = new Size(600, 40);
            Controls.Add(title);

            Button btnReports = MakeButton("Reports Dashboard", 790, 73, 220, 42);
            btnReports.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReports.BackColor = Color.FromArgb(36, 166, 145);
            btnReports.Click += delegate { using (ReportsForm reportsForm = new ReportsForm(manager)) reportsForm.ShowDialog(this); };
            Controls.Add(btnReports);

            lblTotal = MakeStatLabel("Total: 10", 25, 75, Color.FromArgb(69, 139, 218));
            lblAvailable = MakeStatLabel("Available: 10", 205, 75, Color.FromArgb(36, 166, 145));
            lblOccupied = MakeStatLabel("Occupied: 0", 385, 75, Color.FromArgb(220, 116, 105));
            lblWaiting = MakeStatLabel("Waiting: 0", 565, 75, Color.FromArgb(151, 123, 213));

            GroupBox entryGroup = new GroupBox();
            entryGroup.Text = "Car Entry";
            entryGroup.Location = new Point(25, 130);
            entryGroup.Size = new Size(330, 245);
            StyleGroup(entryGroup);
            Controls.Add(entryGroup);

            AddLabel(entryGroup, "License Plate", 18, 32);
            txtPlate = AddTextBox(entryGroup, 18, 58, 285);

            AddLabel(entryGroup, "Owner Name", 18, 95);
            txtOwner = AddTextBox(entryGroup, 18, 121, 285);

            AddLabel(entryGroup, "Car Type", 18, 158);
            cmbType = new ComboBox();
            cmbType.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });
            cmbType.SelectedIndex = 0;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(18, 184);
            cmbType.Width = 285;
            entryGroup.Controls.Add(cmbType);
            cmbType.BackColor = Color.FromArgb(43, 55, 75);
            cmbType.ForeColor = Color.FromArgb(232, 239, 248);
            txtPlate.BackColor = Color.FromArgb(43, 55, 75);
            txtOwner.BackColor = Color.FromArgb(43, 55, 75);

            Button btnEntry = MakeButton("Enter Car", 25, 390, 150, 42);
            btnEntry.Click += EntryClick;
            Controls.Add(btnEntry);

            Button btnExit = MakeButton("Exit Car", 190, 390, 150, 42);
            btnExit.BackColor = Color.FromArgb(198, 91, 91);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 112, 108);
            btnExit.Click += ExitClick;
            Controls.Add(btnExit);

            Button btnSearch = MakeButton("Search Car", 25, 445, 150, 42);
            btnSearch.BackColor = Color.FromArgb(36, 166, 145);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(57, 188, 165);
            btnSearch.Click += SearchClick;
            Controls.Add(btnSearch);

            Button btnRefresh = MakeButton("Refresh", 190, 445, 150, 42);
            btnRefresh.BackColor = Color.FromArgb(91, 108, 132);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(111, 130, 156);
            btnRefresh.Click += delegate { RefreshAll(); };
            Controls.Add(btnRefresh);

            GroupBox slotsGroup = new GroupBox();
            slotsGroup.Text = "Parking Slots";
            slotsGroup.Location = new Point(380, 130);
            slotsGroup.Size = new Size(680, 357);
            slotsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            StyleGroup(slotsGroup);
            Controls.Add(slotsGroup);

            grid = new DataGridView();
            grid.Location = new Point(15, 28);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.Size = new Size(650, 310);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.FromArgb(31, 42, 60);
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 42, 62);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(37, 50, 70);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(222, 231, 243);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(31, 43, 62);
            grid.GridColor = Color.FromArgb(55, 70, 91);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 91, 116);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(240, 247, 255);
            grid.RowTemplate.Height = 30;
            grid.Columns.Add("Spot", "Spot");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Plate", "License Plate");
            grid.Columns.Add("Owner", "Owner");
            slotsGroup.Controls.Add(grid);

            GroupBox waitingGroup = new GroupBox();
            waitingGroup.Text = "Waiting Queue (First In First Out)";
            waitingGroup.Location = new Point(25, 510);
            waitingGroup.Size = new Size(330, 190);
            waitingGroup.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            StyleGroup(waitingGroup);
            Controls.Add(waitingGroup);
            lstWaiting = new ListBox();
            lstWaiting.Location = new Point(12, 25);
            lstWaiting.Size = new Size(305, 150);
            StyleListBox(lstWaiting);
            lstWaiting.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            waitingGroup.Controls.Add(lstWaiting);

            GroupBox historyGroup = new GroupBox();
            historyGroup.Text = "Parking History";
            historyGroup.Location = new Point(380, 510);
            historyGroup.Size = new Size(330, 190);
            historyGroup.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            StyleGroup(historyGroup);
            Controls.Add(historyGroup);
            lstHistory = new ListBox();
            lstHistory.Location = new Point(12, 25);
            lstHistory.Size = new Size(305, 150);
            StyleListBox(lstHistory);
            lstHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            historyGroup.Controls.Add(lstHistory);

            GroupBox operationsGroup = new GroupBox();
            operationsGroup.Text = "Recent Operations (Stack)";
            operationsGroup.Location = new Point(735, 510);
            operationsGroup.Size = new Size(325, 190);
            operationsGroup.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            StyleGroup(operationsGroup);
            Controls.Add(operationsGroup);
            lstOperations = new ListBox();
            lstOperations.Location = new Point(12, 25);
            lstOperations.Size = new Size(300, 150);
            StyleListBox(lstOperations);
            lstOperations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            operationsGroup.Controls.Add(lstOperations);
        }

        private void StyleListBox(ListBox list)
        {
            list.BackColor = Color.FromArgb(31, 42, 60);
            list.ForeColor = Color.FromArgb(222, 231, 243);
            list.BorderStyle = BorderStyle.FixedSingle;
            list.Font = new Font("Segoe UI", 9.5F);
        }

        private void StyleGroup(GroupBox group)
        {
            group.ForeColor = Color.FromArgb(213, 225, 240);
            group.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            group.BackColor = Color.FromArgb(31, 42, 60);
            group.Padding = new Padding(8);
        }

        private Label MakeStatLabel(string text, int x, int y, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(165, 38);
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.ForeColor = Color.FromArgb(245, 249, 255);
            label.BackColor = color;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Controls.Add(label);
            return label;
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = Color.FromArgb(213, 225, 240);
            parent.Controls.Add(label);
        }

        private TextBox AddTextBox(Control parent, int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Width = width;
            box.BackColor = Color.FromArgb(43, 55, 75);
            box.ForeColor = Color.FromArgb(240, 245, 252);
            box.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(box);
            return box;
        }

        private Button MakeButton(string text, int x, int y, int width, int height)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, height);
            button.BackColor = Color.FromArgb(69, 139, 218);
            button.ForeColor = Color.FromArgb(250, 252, 255);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(88, 158, 232);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(48, 112, 185);
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            return button;
        }

        private void EntryClick(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.Trim().ToUpper();
            string owner = txtOwner.Text.Trim();

            if (plate == "" || owner == "")
            {
                MessageBox.Show("Please enter license plate and owner name.");
                return;
            }

            Car car = new Car(plate, owner, cmbType.Text);
            string result = manager.EnterCar(car);
            MessageBox.Show(result);

            txtPlate.Clear();
            txtOwner.Clear();
            RefreshAll();
        }

        private void ExitClick(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.Trim().ToUpper();

            if (plate == "")
            {
                MessageBox.Show("Enter the license plate in the License Plate box first.");
                return;
            }

            MessageBox.Show(manager.ExitCar(plate));
            txtPlate.Clear();
            RefreshAll();
        }

        private void SearchClick(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.Trim().ToUpper();
            ParkingRecord record;

            if (plate == "")
            {
                MessageBox.Show("Enter a license plate to search.");
                return;
            }

            if (manager.ActiveCars.Find(plate, out record))
            {
                Car car = record.Car;
                MessageBox.Show("Car found!\nPlate: " + car.LicensePlate +
                    "\nOwner: " + car.OwnerName +
                    "\nType: " + car.CarType +
                    "\nParking Spot: " + record.SpotNumber);
            }
            else
            {
                MessageBox.Show("Car not found in the parking lot.");
            }
        }

        private void RefreshAll()
        {
            lblTotal.Text = "Total: " + manager.Spots.Length;
            lblAvailable.Text = "Available: " + manager.AvailableSpots.Count;
            lblOccupied.Text = "Occupied: " + manager.GetOccupiedCount();
            lblWaiting.Text = "Waiting: " + manager.WaitingCars.Count;

            grid.Rows.Clear();

            for (int i = 0; i < manager.Spots.Length; i++)
            {
                ParkingSpot spot = manager.Spots[i];

                if (spot.IsEmpty())
                    grid.Rows.Add(spot.SpotNumber, "Available", "-", "-");
                else
                    grid.Rows.Add(spot.SpotNumber, "Occupied",
                        spot.ParkedCar.LicensePlate, spot.ParkedCar.OwnerName);
            }

            lstWaiting.Items.Clear();
            foreach (Car car in manager.WaitingCars.Items())
                lstWaiting.Items.Add(car.LicensePlate + " - " + car.OwnerName);

            lstHistory.Items.Clear();
            foreach (ParkingRecord record in manager.History.Items())
            {
                string status = record.ExitTime == null ? "Parked" : "Exited";
                lstHistory.Items.Add(record.Car.LicensePlate + " | Spot " +
                    record.SpotNumber + " | " + status);
            }

            lstOperations.Items.Clear();
            int shown = 0;
            foreach (string operation in manager.RecentOperations.Items())
            {
                if (shown == 10) break;
                lstOperations.Items.Add(operation);
                shown++;
            }
        }
    }
}
