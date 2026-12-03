
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySieuThiMDI
{
    public class frmStockMovement : Form
    {
        private ComboBox cboProduct;

        private NumericUpDown numQuantity;

        private Button btnImport;

        private Button btnExport;

        private DataGridView dgvTransactions;

        private readonly BindingSource transactionSource =
            new BindingSource();

        public frmStockMovement()
        {
            Text = "QUẢN LÝ NHẬP XUẤT KHO";

            Size = new Size(950, 600);

            MinimumSize = new Size(800, 500);

            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();

            ConfigureControls();

            ConfigureGrid();

            InitializeBinding();

            RegisterEvents();
        }

        // =====================================
        // GIAO DIỆN
        // =====================================

        private void BuildInterface()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            GroupBox grpInput = new GroupBox
            {
                Text = "THÔNG TIN GIAO DỊCH KHO",
                Dock = DockStyle.Fill
            };

            TableLayoutPanel layout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 3,
                    Padding = new Padding(12)
                };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 130));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            cboProduct = new ComboBox();

            numQuantity = new NumericUpDown();

            AddInput(layout, "Sản phẩm:", cboProduct, 0);

            AddInput(layout, "Số lượng:", numQuantity, 1);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill
            };

            btnImport = CreateButton(
                "NHẬP KHO",
                Color.SeaGreen);

            btnExport = CreateButton(
                "XUẤT KHO",
                Color.Firebrick);

            buttons.Controls.Add(btnImport);

            buttons.Controls.Add(btnExport);

            layout.Controls.Add(buttons, 1, 2);

            grpInput.Controls.Add(layout);

            // Lịch sử giao dịch
            GroupBox grpHistory = new GroupBox
            {
                Text = "LỊCH SỬ NHẬP XUẤT",
                Dock = DockStyle.Fill
            };

            dgvTransactions = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };

            grpHistory.Controls.Add(dgvTransactions);

            root.Controls.Add(grpInput, 0, 0);

            root.Controls.Add(grpHistory, 0, 1);

            Controls.Add(root);
        }

        private void AddInput(
            TableLayoutPanel layout,
            string text,
            Control control,
            int row)
        {
            Label label = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            control.Dock = DockStyle.Fill;

            layout.Controls.Add(label, 0, row);

            layout.Controls.Add(control, 1, row);
        }

        private Button CreateButton(
            string text,
            Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(145, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),
                Margin = new Padding(5)
            };
        }

        // =====================================
        // CẤU HÌNH
        // =====================================

        private void ConfigureControls()
        {
            cboProduct.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboProduct.DataSource =
                SupermarketData.Products;

            cboProduct.DisplayMember =
                nameof(Product.ProductName);

            cboProduct.ValueMember =
                nameof(Product.ProductId);

            numQuantity.Minimum = 1;

            numQuantity.Maximum = 1000000;
        }

        // =====================================
        // DATAGRIDVIEW
        // =====================================

        private void ConfigureGrid()
        {
            dgvTransactions.AutoGenerateColumns = false;

            dgvTransactions.Columns.Clear();

            dgvTransactions.ReadOnly = true;

            dgvTransactions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTransactions.MultiSelect = false;

            dgvTransactions.AllowUserToAddRows = false;

            dgvTransactions.RowHeadersVisible = false;

            dgvTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            AddColumn(
                "TransactionDate",
                "Thời gian",
                "dd/MM/yyyy HH:mm:ss",
                20);

            AddColumn(
                "ProductId",
                "Mã SP",
                null,
                12);

            AddColumn(
                "ProductName",
                "Tên sản phẩm",
                null,
                22);

            AddColumn(
                "TransactionType",
                "Loại giao dịch",
                null,
                15);

            AddColumn(
                "Quantity",
                "Số lượng",
                "N0",
                10);

            AddColumn(
                "BeforeQuantity",
                "Tồn trước",
                "N0",
                10);

            AddColumn(
                "AfterQuantity",
                "Tồn sau",
                "N0",
                11);
        }

        private void AddColumn(
            string property,
            string header,
            string format,
            float weight)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property,
                    HeaderText = header,
                    FillWeight = weight
                };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            dgvTransactions.Columns.Add(column);
        }

        // =====================================
        // BINDING
        // =====================================

        private void InitializeBinding()
        {
            transactionSource.DataSource =
                SupermarketData.Transactions;

            dgvTransactions.DataSource =
                transactionSource;
        }

        // =====================================
        // SỰ KIỆN
        // =====================================

        private void RegisterEvents()
        {
            btnImport.Click += (s, e) =>
                ProcessMovement(true);

            btnExport.Click += (s, e) =>
                ProcessMovement(false);
        }

        // =====================================
        // XỬ LÝ NHẬP XUẤT
        // =====================================

        private void ProcessMovement(bool isImport)
        {
            Product product = cboProduct.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int quantity = (int)numQuantity.Value;

            int beforeQuantity = product.Quantity;

            int afterQuantity;

            if (isImport)
            {
                if (quantity > int.MaxValue - beforeQuantity)
                {
                    MessageBox.Show(
                        "Số lượng vượt quá giới hạn cho phép!");

                    return;
                }

                afterQuantity = beforeQuantity + quantity;
            }
            else
            {
                if (quantity > beforeQuantity)
                {
                    MessageBox.Show(
                        "Số lượng xuất lớn hơn số lượng tồn kho!",
                        "Không đủ hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                afterQuantity = beforeQuantity - quantity;
            }

            // Cập nhật số lượng sản phẩm
            product.Quantity = afterQuantity;

            // Lưu lịch sử giao dịch
            StockTransaction transaction =
                new StockTransaction
                {
                    TransactionDate = DateTime.Now,

                    ProductId = product.ProductId,

                    ProductName = product.ProductName,

                    TransactionType = isImport
                        ? "Nhập kho"
                        : "Xuất kho",

                    Quantity = quantity,

                    BeforeQuantity = beforeQuantity,

                    AfterQuantity = afterQuantity
                };

            SupermarketData.Transactions.Add(transaction);

            transactionSource.ResetBindings(false);

            MessageBox.Show(
                (isImport
                    ? "Nhập kho"
                    : "Xuất kho") +
                " thành công!\n" +
                "Số lượng tồn mới: " + afterQuantity,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
