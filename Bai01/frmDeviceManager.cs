
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    // Không dùng partial, không dùng Designer
    public class frmDeviceManager : Form
    {
        // ==========================================
        // 1. KHAI BÁO CONTROL
        // ==========================================

        private TextBox txtDeviceId;
        private TextBox txtDeviceName;
        private TextBox txtPrice;

        private ComboBox cboCategory;
        private NumericUpDown numQuantity;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvDevices;

        private ErrorProvider errorProvider;

        // ==========================================
        // 2. KHAI BÁO DỮ LIỆU
        // ==========================================

        private readonly BindingList<Device> devices =
            new BindingList<Device>();

        private readonly BindingSource deviceSource =
            new BindingSource();

        private readonly BindingSource editorSource =
            new BindingSource();

        private DeviceEditor editor = new DeviceEditor();

        private Device selectedDevice;

        private int nextId = 1;

        private bool suppressSelectionChanged = false;

        private readonly CultureInfo vietnamCulture =
            CultureInfo.GetCultureInfo("vi-VN");

        // ==========================================
        // 3. KHỞI TẠO FORM
        // ==========================================

        public frmDeviceManager()
        {
            // Không gọi InitializeComponent()
            // Toàn bộ giao diện được tạo bằng BuildInterface()

            BuildInterface();

            errorProvider = new ErrorProvider();

            errorProvider.ContainerControl = this;

            errorProvider.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;

            ConfigureControls();

            ConfigureGrid();

            LoadCategories();

            InitializeBindings();

            RegisterEvents();

            StartNewRecord();
        }

        // ==========================================
        // 4. TẠO GIAO DIỆN
        // ==========================================

        private void BuildInterface()
        {
            Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ";

            StartPosition = FormStartPosition.CenterScreen;

            Size = new Size(1150, 750);

            MinimumSize = new Size(950, 650);

            Font = new Font("Segoe UI", 9F);

            BackColor = Color.FromArgb(245, 247, 250);

            // Layout chính
            TableLayoutPanel mainLayout =
                new TableLayoutPanel();

            mainLayout.Dock = DockStyle.Fill;

            mainLayout.ColumnCount = 1;

            mainLayout.RowCount = 4;

            mainLayout.Padding = new Padding(15);

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60)
            );

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100)
            );

            Controls.Add(mainLayout);

            // ------------------------------------------
            // HEADER
            // ------------------------------------------

            Panel headerPanel = new Panel();

            headerPanel.Dock = DockStyle.Fill;

            Label lblTitle = new Label();

            lblTitle.Text =
                "QUẢN LÝ THIẾT BỊ ĐIỆN TỬ";

            lblTitle.Font = new Font(
                "Segoe UI",
                17,
                FontStyle.Bold
            );

            lblTitle.ForeColor =
                Color.FromArgb(30, 64, 120);

            lblTitle.AutoSize = true;

            lblTitle.Location = new Point(5, 0);

            Label lblSubtitle = new Label();

            lblSubtitle.Text =
                "Quản lý danh mục, đơn giá và số lượng thiết bị";

            lblSubtitle.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Regular
            );

            lblSubtitle.ForeColor = Color.Gray;

            lblSubtitle.AutoSize = true;

            lblSubtitle.Location = new Point(7, 38);

            headerPanel.Controls.Add(lblTitle);

            headerPanel.Controls.Add(lblSubtitle);

            mainLayout.Controls.Add(headerPanel, 0, 0);

            // ------------------------------------------
            // GROUP INPUT
            // ------------------------------------------

            GroupBox grpInput = new GroupBox();

            grpInput.Text = "THÔNG TIN THIẾT BỊ";

            grpInput.Dock = DockStyle.Fill;

            grpInput.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Bold
            );

            TableLayoutPanel inputLayout =
                new TableLayoutPanel();

            inputLayout.Dock = DockStyle.Fill;

            inputLayout.ColumnCount = 4;

            inputLayout.RowCount = 3;

            inputLayout.Padding =
                new Padding(15, 18, 15, 8);

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110)
            );

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110)
            );

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50)
            );

            for (int i = 0; i < 3; i++)
            {
                inputLayout.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 33.33F)
                );
            }

            // Khởi tạo TextBox
            txtDeviceId = new TextBox();

            txtDeviceName = new TextBox();

            txtPrice = new TextBox();

            // Khởi tạo ComboBox
            cboCategory = new ComboBox();

            // Khởi tạo NumericUpDown
            numQuantity = new NumericUpDown();

            // Thêm trường mã thiết bị
            AddInputField(
                inputLayout,
                "Mã thiết bị:",
                txtDeviceId,
                0,
                0
            );

            // Thêm trường tên thiết bị
            AddInputField(
                inputLayout,
                "Tên thiết bị:",
                txtDeviceName,
                2,
                0
            );

            // Thêm trường loại thiết bị
            AddInputField(
                inputLayout,
                "Loại thiết bị:",
                cboCategory,
                0,
                1
            );

            // Thêm trường đơn giá
            AddInputField(
                inputLayout,
                "Đơn giá:",
                txtPrice,
                2,
                1
            );

            // Thêm trường số lượng
            AddInputField(
                inputLayout,
                "Số lượng tồn:",
                numQuantity,
                0,
                2
            );

            Label lblNote = new Label();

            lblNote.Text =
                "Mã thiết bị được tạo tự động";

            lblNote.ForeColor = Color.Gray;

            lblNote.Dock = DockStyle.Fill;

            lblNote.TextAlign =
                ContentAlignment.MiddleLeft;

            lblNote.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Italic
            );

            inputLayout.Controls.Add(lblNote, 2, 2);

            inputLayout.SetColumnSpan(lblNote, 2);

            grpInput.Controls.Add(inputLayout);

            mainLayout.Controls.Add(grpInput, 0, 1);

            // ------------------------------------------
            // BUTTON
            // ------------------------------------------

            FlowLayoutPanel buttonPanel =
                new FlowLayoutPanel();

            buttonPanel.Dock = DockStyle.Fill;

            buttonPanel.FlowDirection =
                FlowDirection.LeftToRight;

            buttonPanel.WrapContents = false;

            buttonPanel.Padding =
                new Padding(0, 8, 0, 0);

            btnAdd = CreateButton(
                "THÊM MỚI",
                Color.FromArgb(22, 163, 74)
            );

            btnUpdate = CreateButton(
                "CẬP NHẬT",
                Color.FromArgb(37, 99, 235)
            );

            btnDelete = CreateButton(
                "XÓA",
                Color.FromArgb(220, 38, 38)
            );

            btnClear = CreateButton(
                "LÀM MỚI / HỦY",
                Color.FromArgb(100, 116, 139)
            );

            buttonPanel.Controls.Add(btnAdd);

            buttonPanel.Controls.Add(btnUpdate);

            buttonPanel.Controls.Add(btnDelete);

            buttonPanel.Controls.Add(btnClear);

            mainLayout.Controls.Add(buttonPanel, 0, 2);

            // ------------------------------------------
            // GROUP DANH SÁCH
            // ------------------------------------------

            GroupBox grpList = new GroupBox();

            grpList.Text = "DANH SÁCH THIẾT BỊ";

            grpList.Dock = DockStyle.Fill;

            grpList.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Bold
            );

            dgvDevices = new DataGridView();

            dgvDevices.Dock = DockStyle.Fill;

            dgvDevices.BackgroundColor = Color.White;

            dgvDevices.BorderStyle = BorderStyle.None;

            dgvDevices.GridColor =
                Color.FromArgb(220, 226, 235);

            grpList.Controls.Add(dgvDevices);

            mainLayout.Controls.Add(grpList, 0, 3);
        }

        // ==========================================
        // 5. HÀM TẠO TRƯỜNG NHẬP
        // ==========================================

        private void AddInputField(
            TableLayoutPanel layout,
            string labelText,
            Control control,
            int column,
            int row)
        {
            Label label = new Label();

            label.Text = labelText;

            label.Dock = DockStyle.Fill;

            label.TextAlign =
                ContentAlignment.MiddleLeft;

            label.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Regular
            );

            control.Dock = DockStyle.Fill;

            control.Margin =
                new Padding(3, 5, 12, 5);

            control.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Regular
            );

            layout.Controls.Add(label, column, row);

            layout.Controls.Add(control, column + 1, row);
        }

        // ==========================================
        // 6. HÀM TẠO BUTTON
        // ==========================================

        private Button CreateButton(
            string text,
            Color backColor)
        {
            Button button = new Button();

            button.Text = text;

            button.Size = new Size(155, 40);

            button.Margin =
                new Padding(0, 0, 12, 0);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.BackColor = backColor;

            button.ForeColor = Color.White;

            button.Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Bold
            );

            button.Cursor = Cursors.Hand;

            return button;
        }

        // ==========================================
        // 7. CẤU HÌNH CONTROL
        // ==========================================

        private void ConfigureControls()
        {
            // Mã thiết bị không cho sửa
            txtDeviceId.ReadOnly = true;

            txtDeviceId.BackColor =
                Color.FromArgb(235, 238, 243);

            // ComboBox không cho nhập tùy ý
            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Cấu hình số lượng
            numQuantity.Minimum = 0;

            numQuantity.Maximum = 1000000;

            numQuantity.DecimalPlaces = 0;

            numQuantity.ThousandsSeparator = true;
        }

        // ==========================================
        // 8. NẠP LOẠI THIẾT BỊ
        // ==========================================

        private void LoadCategories()
        {
            cboCategory.Items.Clear();

            cboCategory.Items.AddRange(
                new object[]
                {
                    "Máy tính",
                    "Điện thoại",
                    "Máy in",
                    "Thiết bị mạng",
                    "Linh kiện",
                    "Khác"
                }
            );

            cboCategory.SelectedIndex = -1;
        }

        // ==========================================
        // 9. CẤU HÌNH DATAGRIDVIEW BẰNG CODE
        // ==========================================

        private void ConfigureGrid()
        {
            dgvDevices.AutoGenerateColumns = false;

            dgvDevices.Columns.Clear();

            dgvDevices.ReadOnly = true;

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.MultiSelect = false;

            dgvDevices.AllowUserToAddRows = false;

            dgvDevices.AllowUserToDeleteRows = false;

            dgvDevices.AllowUserToResizeRows = false;

            dgvDevices.RowHeadersVisible = false;

            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.RowTemplate.Height = 32;

            dgvDevices.EnableHeadersVisualStyles = false;

            dgvDevices.ColumnHeadersHeight = 38;

            dgvDevices.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 64, 120);

            dgvDevices.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvDevices.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvDevices.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvDevices.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvDevices.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvDevices.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            // Cột mã thiết bị
            dgvDevices.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colDeviceId",
                    HeaderText = "Mã thiết bị",
                    DataPropertyName = nameof(Device.DeviceId),
                    FillWeight = 18
                }
            );

            // Cột tên thiết bị
            dgvDevices.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colDeviceName",
                    HeaderText = "Tên thiết bị",
                    DataPropertyName = nameof(Device.DeviceName),
                    FillWeight = 27
                }
            );

            // Cột loại thiết bị
            dgvDevices.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "colCategory",
                    HeaderText = "Loại thiết bị",
                    DataPropertyName = nameof(Device.Category),
                    FillWeight = 18
                }
            );

            // Cột đơn giá
            DataGridViewTextBoxColumn priceColumn =
                new DataGridViewTextBoxColumn
                {
                    Name = "colPrice",
                    HeaderText = "Đơn giá",
                    DataPropertyName = nameof(Device.Price),
                    FillWeight = 22
                };

            priceColumn.DefaultCellStyle.Format = "C0";

            priceColumn.DefaultCellStyle.FormatProvider =
                vietnamCulture;

            priceColumn.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvDevices.Columns.Add(priceColumn);

            // Cột số lượng tồn
            DataGridViewTextBoxColumn quantityColumn =
                new DataGridViewTextBoxColumn
                {
                    Name = "colQuantity",
                    HeaderText = "Số lượng tồn",
                    DataPropertyName = nameof(Device.Quantity),
                    FillWeight = 15
                };

            quantityColumn.DefaultCellStyle.Format = "N0";

            dgvDevices.Columns.Add(quantityColumn);
        }

        // ==========================================
        // 10. DATA BINDING
        // ==========================================

        private void InitializeBindings()
        {
            // BindingSource danh sách
            deviceSource.DataSource = devices;

            dgvDevices.DataSource = deviceSource;

            // BindingSource khu vực nhập liệu
            editorSource.DataSource = editor;

            // Mã thiết bị
            txtDeviceId.DataBindings.Add(
                "Text",
                editorSource,
                nameof(DeviceEditor.DeviceId),
                true,
                DataSourceUpdateMode.OnPropertyChanged
            );

            // Tên thiết bị
            txtDeviceName.DataBindings.Add(
                "Text",
                editorSource,
                nameof(DeviceEditor.DeviceName),
                true,
                DataSourceUpdateMode.OnPropertyChanged
            );

            // Loại thiết bị
            cboCategory.DataBindings.Add(
                "SelectedItem",
                editorSource,
                nameof(DeviceEditor.Category),
                true,
                DataSourceUpdateMode.OnPropertyChanged
            );

            // Đơn giá
            txtPrice.DataBindings.Add(
                "Text",
                editorSource,
                nameof(DeviceEditor.PriceText),
                true,
                DataSourceUpdateMode.OnPropertyChanged
            );

            // Số lượng
            numQuantity.DataBindings.Add(
                "Value",
                editorSource,
                nameof(DeviceEditor.Quantity),
                true,
                DataSourceUpdateMode.OnPropertyChanged
            );
        }

        // ==========================================
        // 11. ĐĂNG KÝ SỰ KIỆN
        // ==========================================

        private void RegisterEvents()
        {
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click += btnDelete_Click;

            btnClear.Click += btnClear_Click;

            dgvDevices.SelectionChanged +=
                dgvDevices_SelectionChanged;

            // Kiểm tra lại tên khi nhập
            txtDeviceName.TextChanged += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(
                    txtDeviceName.Text))
                {
                    errorProvider.SetError(
                        txtDeviceName,
                        ""
                    );
                }
            };

            // Kiểm tra loại thiết bị
            cboCategory.SelectedIndexChanged += (s, e) =>
            {
                if (cboCategory.SelectedIndex >= 0)
                {
                    errorProvider.SetError(
                        cboCategory,
                        ""
                    );
                }
            };

            // Kiểm tra đơn giá
            txtPrice.TextChanged += (s, e) =>
            {
                decimal price;

                if (decimal.TryParse(
                    txtPrice.Text.Trim(),
                    NumberStyles.Number,
                    vietnamCulture,
                    out price) && price >= 0)
                {
                    errorProvider.SetError(
                        txtPrice,
                        ""
                    );
                }
            };
        }

        // ==========================================
        // 12. TẠO MÃ THIẾT BỊ
        // ==========================================

        private string GenerateDeviceId()
        {
            return "TB" + (nextId++).ToString("D4");
        }

        // ==========================================
        // 13. KIỂM TRA ĐƠN GIÁ
        // ==========================================

        private bool TryParsePrice(
            string text,
            out decimal price)
        {
            return decimal.TryParse(
                text.Trim(),
                NumberStyles.Number,
                vietnamCulture,
                out price
            );
        }

        // ==========================================
        // 14. VALIDATION
        // ==========================================

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;

            price = 0;

            editorSource.EndEdit();

            errorProvider.Clear();

            // Kiểm tra tên thiết bị
            if (string.IsNullOrWhiteSpace(
                txtDeviceName.Text))
            {
                errorProvider.SetError(
                    txtDeviceName,
                    "Tên thiết bị không được để trống!"
                );

                valid = false;
            }

            // Kiểm tra loại thiết bị
            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(
                    cboCategory,
                    "Vui lòng chọn loại thiết bị!"
                );

                valid = false;
            }

            // Kiểm tra đơn giá
            if (!TryParsePrice(txtPrice.Text, out price)
                || price < 0)
            {
                errorProvider.SetError(
                    txtPrice,
                    "Đơn giá phải là số hợp lệ và không được âm!"
                );

                valid = false;
            }

            return valid;
        }

        // ==========================================
        // 15. HIỂN THỊ THIẾT BỊ LÊN FORM
        // ==========================================

        private void DisplayDevice(Device device)
        {
            if (device == null)
                return;

            selectedDevice = device;

            editor = new DeviceEditor
            {
                DeviceId = device.DeviceId,

                DeviceName = device.DeviceName,

                Category = device.Category,

                PriceText = device.Price.ToString(
                    "0.##",
                    vietnamCulture
                ),

                Quantity = device.Quantity
            };

            editorSource.DataSource = editor;

            errorProvider.Clear();

            btnUpdate.Enabled = true;

            btnDelete.Enabled = true;
        }

        // ==========================================
        // 16. LÀM MỚI FORM
        // ==========================================

        private void StartNewRecord()
        {
            selectedDevice = null;

            suppressSelectionChanged = true;

            dgvDevices.ClearSelection();

            dgvDevices.CurrentCell = null;

            suppressSelectionChanged = false;

            editor = new DeviceEditor
            {
                DeviceId = GenerateDeviceId(),

                DeviceName = "",

                Category = "",

                PriceText = "",

                Quantity = 0
            };

            editorSource.DataSource = editor;

            errorProvider.Clear();

            btnUpdate.Enabled = false;

            btnDelete.Enabled = false;
        }

        // ==========================================
        // 17. CHỌN DÒNG DATAGRIDVIEW
        // ==========================================

        private void dgvDevices_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (suppressSelectionChanged)
                return;

            if (dgvDevices.SelectedRows.Count == 0)
                return;

            Device device =
                dgvDevices.SelectedRows[0].DataBoundItem
                as Device;

            if (device != null)
            {
                DisplayDevice(device);
            }
        }

        // ==========================================
        // 18. CHỌN THIẾT BỊ TRÊN GRID
        // ==========================================

        private void SelectDeviceInGrid(Device device)
        {
            int index = devices.IndexOf(device);

            if (index < 0 ||
                index >= dgvDevices.Rows.Count)
                return;

            suppressSelectionChanged = true;

            dgvDevices.ClearSelection();

            dgvDevices.Rows[index].Selected = true;

            dgvDevices.CurrentCell =
                dgvDevices.Rows[index].Cells[0];

            suppressSelectionChanged = false;

            DisplayDevice(device);
        }

        // ==========================================
        // 19. THÊM MỚI
        // ==========================================

        private void btnAdd_Click(
            object sender,
            EventArgs e)
        {
            decimal price;

            if (!ValidateInput(out price))
                return;

            Device device = new Device
            {
                DeviceId = txtDeviceId.Text,

                DeviceName = txtDeviceName.Text.Trim(),

                Category = cboCategory.SelectedItem.ToString(),

                Price = price,

                Quantity = (int)numQuantity.Value
            };

            // Thêm trực tiếp vào BindingList
            devices.Add(device);

            // DataGridView tự động cập nhật
            MessageBox.Show(
                "Thêm thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Tạo mã mới và chuẩn bị nhập tiếp
            StartNewRecord();
        }

        // ==========================================
        // 20. CẬP NHẬT
        // ==========================================

        private void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            decimal price;

            if (!ValidateInput(out price))
                return;

            // Cập nhật đối tượng đang chọn
            selectedDevice.DeviceName =
                txtDeviceName.Text.Trim();

            selectedDevice.Category =
                cboCategory.SelectedItem.ToString();

            selectedDevice.Price = price;

            selectedDevice.Quantity =
                (int)numQuantity.Value;

            // INotifyPropertyChanged thông báo cho Grid
            deviceSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            DisplayDevice(selectedDevice);
        }

        // ==========================================
        // 21. XÓA
        // ==========================================

        private void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int oldIndex = devices.IndexOf(selectedDevice);

            suppressSelectionChanged = true;

            devices.Remove(selectedDevice);

            suppressSelectionChanged = false;

            if (devices.Count > 0)
            {
                int nextIndex = Math.Min(
                    oldIndex,
                    devices.Count - 1
                );

                SelectDeviceInGrid(devices[nextIndex]);
            }
            else
            {
                StartNewRecord();
            }

            MessageBox.Show(
                "Xóa thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ==========================================
        // 22. LÀM MỚI / HỦY
        // ==========================================

        private void btnClear_Click(
            object sender,
            EventArgs e)
        {
            StartNewRecord();

            txtDeviceName.Focus();
        }
    }
}
