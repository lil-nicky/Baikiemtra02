
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace QuanLyKho
{
    public class frmInventoryManager : Form
    {
        // =========================================
        // 1. KHAI BÁO CONTROL
        // =========================================

        private TextBox txtProductId;
        private TextBox txtProductName;
        private TextBox txtPrice;

        private ComboBox cboCategory;
        private NumericUpDown numQuantity;

        private PictureBox picProductImage;
        private Button btnChooseImage;
        private Label lblImageFile;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvProducts;

        private ToolStripStatusLabel lblTotalProducts;
        private ToolStripStatusLabel lblTotalQuantity;
        private ToolStripStatusLabel lblInventoryValue;
        private ToolStripStatusLabel lblClock;

        private ErrorProvider errorProvider;
        private Timer clockTimer;

        // =========================================
        // 2. KHAI BÁO DỮ LIỆU
        // =========================================

        private readonly BindingList<Product> products =
            new BindingList<Product>();

        private readonly BindingSource productSource =
            new BindingSource();

        private readonly BindingSource editorSource =
            new BindingSource();

        private ProductEditor editor = new ProductEditor();

        private Product selectedProduct;

        private int nextId = 1;

        private bool suppressSelectionChanged;

        private readonly CultureInfo vietnamCulture =
            CultureInfo.GetCultureInfo("vi-VN");

        // =========================================
        // 3. CONSTRUCTOR
        // =========================================

        public frmInventoryManager()
        {
            BuildInterface();

            errorProvider = new ErrorProvider
            {
                ContainerControl = this,
                BlinkStyle = ErrorBlinkStyle.NeverBlink
            };

            ConfigureControls();
            ConfigureGrid();
            LoadCategories();
            InitializeBindings();
            RegisterEvents();

            products.ListChanged += Products_ListChanged;

            StartNewRecord();
            UpdateStatus();
            StartClock();
        }

        // =========================================
        // 4. TẠO GIAO DIỆN TỔNG THỂ
        // =========================================

        private void BuildInterface()
        {
            Text = "PHẦN MỀM QUẢN LÝ KHO VÀ BÁO CÁO";

            StartPosition = FormStartPosition.CenterScreen;

            Size = new Size(1200, 800);

            MinimumSize = new Size(1000, 680);

            Font = new Font("Segoe UI", 9F);

            BackColor = Color.FromArgb(245, 247, 250);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 27));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 27));

            MenuStrip menu = CreateMenuStrip();

            ToolStrip tool = CreateToolStrip();

            Control content = CreateContent();

            StatusStrip status = CreateStatusStrip();

            root.Controls.Add(menu, 0, 0);
            root.Controls.Add(tool, 0, 1);
            root.Controls.Add(content, 0, 2);
            root.Controls.Add(status, 0, 3);

            Controls.Add(root);
        }

        // =========================================
        // 5. MENUS TRIP
        // =========================================

        private MenuStrip CreateMenuStrip()
        {
            MenuStrip menu = new MenuStrip
            {
                Dock = DockStyle.Fill
            };

            // Menu System
            ToolStripMenuItem system =
                new ToolStripMenuItem("System");

            ToolStripMenuItem openFile =
                new ToolStripMenuItem("Open File");

            ToolStripMenuItem saveReport =
                new ToolStripMenuItem("Save Report");

            ToolStripMenuItem exit =
                new ToolStripMenuItem("Exit");

            system.DropDownItems.Add(openFile);
            system.DropDownItems.Add(saveReport);
            system.DropDownItems.Add(new ToolStripSeparator());
            system.DropDownItems.Add(exit);

            // Menu Tools
            ToolStripMenuItem tools =
                new ToolStripMenuItem("Tools");

            ToolStripMenuItem import =
                new ToolStripMenuItem("Import CSV");

            ToolStripMenuItem export =
                new ToolStripMenuItem("Export CSV");

            tools.DropDownItems.Add(import);
            tools.DropDownItems.Add(export);

            menu.Items.Add(system);
            menu.Items.Add(tools);

            MainMenuStrip = menu;

            openFile.Click += (s, e) => OpenDataFile();

            saveReport.Click += (s, e) => SaveReport();

            exit.Click += (s, e) => Close();

            import.Click += (s, e) => ImportCsv();

            export.Click += (s, e) => ExportCsv();

            return menu;
        }

        // =========================================
        // 6. TOOLSTRIP
        // =========================================

        private ToolStrip CreateToolStrip()
        {
            ToolStrip tool = new ToolStrip
            {
                Dock = DockStyle.Fill,
                GripStyle = ToolStripGripStyle.Hidden,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            tool.Items.Add(CreateToolButton(
                "Open File",
                SystemIcons.Application,
                (s, e) => OpenDataFile()
            ));

            tool.Items.Add(CreateToolButton(
                "Save Report",
                SystemIcons.Information,
                (s, e) => SaveReport()
            ));

            tool.Items.Add(new ToolStripSeparator());

            tool.Items.Add(CreateToolButton(
                "Import CSV",
                SystemIcons.Question,
                (s, e) => ImportCsv()
            ));

            tool.Items.Add(CreateToolButton(
                "Export CSV",
                SystemIcons.Shield,
                (s, e) => ExportCsv()
            ));

            tool.Items.Add(new ToolStripSeparator());

            tool.Items.Add(CreateToolButton(
                "Exit",
                SystemIcons.Error,
                (s, e) => Close()
            ));

            return tool;
        }

        private ToolStripButton CreateToolButton(
            string text,
            Icon icon,
            EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton
            {
                Text = text,
                Image = icon.ToBitmap(),
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                ImageScaling = ToolStripItemImageScaling.SizeToFit
            };

            button.Click += handler;

            return button;
        }

        // =========================================
        // 7. STATUSSTRIP
        // =========================================

        private StatusStrip CreateStatusStrip()
        {
            StatusStrip status = new StatusStrip
            {
                Dock = DockStyle.Fill,
                SizingGrip = false
            };

            lblTotalProducts = new ToolStripStatusLabel();

            lblTotalQuantity = new ToolStripStatusLabel();

            lblInventoryValue = new ToolStripStatusLabel();

            lblClock = new ToolStripStatusLabel
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight
            };

            status.Items.Add(lblTotalProducts);

            status.Items.Add(
                new ToolStripStatusLabel("|"));

            status.Items.Add(lblTotalQuantity);

            status.Items.Add(
                new ToolStripStatusLabel("|"));

            status.Items.Add(lblInventoryValue);

            status.Items.Add(
                new ToolStripStatusLabel("|"));

            status.Items.Add(lblClock);

            return status;
        }

        // =========================================
        // 8. KHU VỰC NỘI DUNG
        // =========================================

        private Control CreateContent()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            TableLayoutPanel layout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3
                };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 220));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(CreateInputGroup(), 0, 0);

            layout.Controls.Add(CreateButtonPanel(), 0, 1);

            layout.Controls.Add(CreateGridGroup(), 0, 2);

            panel.Controls.Add(layout);

            return panel;
        }

        // =========================================
        // 9. GROUP THÔNG TIN SẢN PHẨM
        // =========================================

        private Control CreateInputGroup()
        {
            GroupBox group = new GroupBox
            {
                Text = "THÔNG TIN SẢN PHẨM",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold)
            };

            TableLayoutPanel inputMain =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    Padding = new Padding(10, 15, 10, 5)
                };

            inputMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 72));

            inputMain.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 28));

            // Các trường nhập liệu
            TableLayoutPanel fields =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 4,
                    RowCount = 3
                };

            fields.Padding = new Padding(5);

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            for (int i = 0; i < 3; i++)
            {
                fields.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 33.33F));
            }

            txtProductId = new TextBox();

            txtProductName = new TextBox();

            txtPrice = new TextBox();

            cboCategory = new ComboBox();

            numQuantity = new NumericUpDown();

            AddInputField(
                fields, "Mã sản phẩm:",
                txtProductId, 0, 0);

            AddInputField(
                fields, "Tên sản phẩm:",
                txtProductName, 2, 0);

            AddInputField(
                fields, "Loại sản phẩm:",
                cboCategory, 0, 1);

            AddInputField(
                fields, "Đơn giá:",
                txtPrice, 2, 1);

            AddInputField(
                fields, "Số lượng:",
                numQuantity, 0, 2);

            Label note = new Label
            {
                Text = "Mã sản phẩm được tạo tự động",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.Gray,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Italic)
            };

            fields.Controls.Add(note, 2, 2);

            fields.SetColumnSpan(note, 2);

            inputMain.Controls.Add(fields, 0, 0);

            inputMain.Controls.Add(CreateImagePanel(), 1, 0);

            group.Controls.Add(inputMain);

            return group;
        }

        // =========================================
        // 10. KHU VỰC HÌNH ẢNH
        // =========================================

        private Control CreateImagePanel()
        {
            TableLayoutPanel imageLayout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3,
                    Padding = new Padding(10, 0, 10, 0)
                };

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 23));

            picProductImage = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            btnChooseImage = new Button
            {
                Text = "CHỌN ẢNH",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold)
            };

            btnChooseImage.FlatAppearance.BorderSize = 0;

            lblImageFile = new Label
            {
                Text = "Chưa chọn ảnh",
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            imageLayout.Controls.Add(picProductImage, 0, 0);

            imageLayout.Controls.Add(btnChooseImage, 0, 1);

            imageLayout.Controls.Add(lblImageFile, 0, 2);

            return imageLayout;
        }

        // =========================================
        // 11. TẠO TRƯỜNG NHẬP LIỆU
        // =========================================

        private void AddInputField(
            TableLayoutPanel layout,
            string labelText,
            Control control,
            int column,
            int row)
        {
            Label label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9)
            };

            control.Dock = DockStyle.Fill;

            control.Margin = new Padding(3, 5, 12, 5);

            control.Font = new Font("Segoe UI", 10);

            layout.Controls.Add(label, column, row);

            layout.Controls.Add(control, column + 1, row);
        }

        // =========================================
        // 12. NÚT CHỨC NĂNG
        // =========================================

        private Control CreateButtonPanel()
        {
            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 7, 0, 0)
            };

            btnAdd = CreateButton(
                "THÊM MỚI",
                Color.FromArgb(22, 163, 74));

            btnUpdate = CreateButton(
                "CẬP NHẬT",
                Color.FromArgb(37, 99, 235));

            btnDelete = CreateButton(
                "XÓA",
                Color.FromArgb(220, 38, 38));

            btnClear = CreateButton(
                "LÀM MỚI",
                Color.FromArgb(100, 116, 139));

            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnUpdate);
            panel.Controls.Add(btnDelete);
            panel.Controls.Add(btnClear);

            return panel;
        }

        private Button CreateButton(
            string text,
            Color backColor)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(150, 38),
                Margin = new Padding(0, 0, 12, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // =========================================
        // 13. DATAGRIDVIEW
        // =========================================

        private Control CreateGridGroup()
        {
            GroupBox group = new GroupBox
            {
                Text = "DANH SÁCH SẢN PHẨM TRONG KHO",
                Dock = DockStyle.Fill,
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold)
            };

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };

            group.Controls.Add(dgvProducts);

            return group;
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;

            dgvProducts.Columns.Clear();

            dgvProducts.ReadOnly = true;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;

            dgvProducts.AllowUserToAddRows = false;

            dgvProducts.AllowUserToDeleteRows = false;

            dgvProducts.AllowUserToResizeRows = false;

            dgvProducts.RowHeadersVisible = false;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.RowTemplate.Height = 32;

            dgvProducts.EnableHeadersVisualStyles = false;

            dgvProducts.ColumnHeadersHeight = 38;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 64, 120);

            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvProducts.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvProducts.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvProducts.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã sản phẩm",
                DataPropertyName = nameof(Product.ProductId),
                FillWeight = 16
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = nameof(Product.ProductName),
                FillWeight = 23
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại sản phẩm",
                DataPropertyName = nameof(Product.Category),
                FillWeight = 17
            });

            DataGridViewTextBoxColumn priceColumn =
                new DataGridViewTextBoxColumn
                {
                    Name = "colPrice",
                    HeaderText = "Đơn giá",
                    DataPropertyName = nameof(Product.Price),
                    FillWeight = 18
                };

            priceColumn.DefaultCellStyle.Format = "C0";

            priceColumn.DefaultCellStyle.FormatProvider =
                vietnamCulture;

            priceColumn.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvProducts.Columns.Add(priceColumn);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = nameof(Product.Quantity),
                FillWeight = 12
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colImage",
                HeaderText = "Tên file ảnh",
                DataPropertyName = nameof(Product.ImageFileName),
                FillWeight = 14
            });
        }

        // =========================================
        // 14. CẤU HÌNH CONTROL
        // =========================================

        private void ConfigureControls()
        {
            txtProductId.ReadOnly = true;

            txtProductId.BackColor =
                Color.FromArgb(235, 238, 243);

            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            numQuantity.Minimum = 0;

            numQuantity.Maximum = 1000000;

            numQuantity.DecimalPlaces = 0;

            numQuantity.ThousandsSeparator = true;
        }

        private void LoadCategories()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Máy tính",
                "Điện thoại",
                "Máy in",
                "Thiết bị mạng",
                "Linh kiện",
                "Phụ kiện",
                "Khác"
            });

            cboCategory.SelectedIndex = -1;
        }

        // =========================================
        // 15. DATA BINDING
        // =========================================

        private void InitializeBindings()
        {
            productSource.DataSource = products;

            dgvProducts.DataSource = productSource;

            editorSource.DataSource = editor;

            txtProductId.DataBindings.Add(
                "Text",
                editorSource,
                nameof(ProductEditor.ProductId),
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtProductName.DataBindings.Add(
                "Text",
                editorSource,
                nameof(ProductEditor.ProductName),
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            cboCategory.DataBindings.Add(
                "SelectedItem",
                editorSource,
                nameof(ProductEditor.Category),
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtPrice.DataBindings.Add(
                "Text",
                editorSource,
                nameof(ProductEditor.PriceText),
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            numQuantity.DataBindings.Add(
                "Value",
                editorSource,
                nameof(ProductEditor.Quantity),
                true,
                DataSourceUpdateMode.OnPropertyChanged);
        }

        // =========================================
        // 16. ĐĂNG KÝ SỰ KIỆN
        // =========================================

        private void RegisterEvents()
        {
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click += btnDelete_Click;

            btnClear.Click += btnClear_Click;

            btnChooseImage.Click += btnChooseImage_Click;

            dgvProducts.SelectionChanged +=
                dgvProducts_SelectionChanged;

            FormClosing += frmInventoryManager_FormClosing;

            FormClosed += frmInventoryManager_FormClosed;

            txtProductName.TextChanged += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtProductName.Text))
                    errorProvider.SetError(txtProductName, "");
            };

            cboCategory.SelectedIndexChanged += (s, e) =>
            {
                if (cboCategory.SelectedIndex >= 0)
                    errorProvider.SetError(cboCategory, "");
            };

            txtPrice.TextChanged += (s, e) =>
            {
                decimal price;

                if (TryParsePrice(txtPrice.Text, out price)
                    && price >= 0)
                {
                    errorProvider.SetError(txtPrice, "");
                }
            };
        }

        // =========================================
        // 17. TẠO MÃ SẢN PHẨM
        // =========================================

        private string GenerateProductId()
        {
            return "SP" + (nextId++).ToString("D4");
        }

        private void UpdateNextId()
        {
            int maxId = 0;

            foreach (Product product in products)
            {
                string id = product.ProductId;

                if (id.StartsWith(
                    "SP",
                    StringComparison.OrdinalIgnoreCase))
                {
                    int number;

                    if (int.TryParse(id.Substring(2), out number))
                        maxId = Math.Max(maxId, number);
                }
            }

            nextId = maxId + 1;
        }

        // =========================================
        // 18. VALIDATION
        // =========================================

        private bool TryParsePrice(
            string text,
            out decimal price)
        {
            return decimal.TryParse(
                text.Trim(),
                NumberStyles.Number,
                vietnamCulture,
                out price);
        }

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;

            price = 0;

            editorSource.EndEdit();

            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(
                    txtProductName,
                    "Tên sản phẩm không được để trống!");

                valid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(
                    cboCategory,
                    "Vui lòng chọn loại sản phẩm!");

                valid = false;
            }

            if (!TryParsePrice(txtPrice.Text, out price)
                || price < 0)
            {
                errorProvider.SetError(
                    txtPrice,
                    "Đơn giá phải là số hợp lệ và không âm!");

                valid = false;
            }

            return valid;
        }

        // =========================================
        // 19. XỬ LÝ HÌNH ẢNH
        // =========================================

        private void ClearProductImage()
        {
            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;

                picProductImage.Image = null;

                oldImage.Dispose();
            }
        }

        private void RefreshProductImage(string path)
        {
            ClearProductImage();

            if (string.IsNullOrWhiteSpace(path))
            {
                lblImageFile.Text = "Chưa chọn ảnh";
                return;
            }

            lblImageFile.Text = Path.GetFileName(path);

            if (!File.Exists(path))
            {
                lblImageFile.Text += " (không tìm thấy)";
                return;
            }

            try
            {
                // Đọc ảnh mà không khóa file gốc
                using (FileStream stream = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite))
                {
                    using (Image source = Image.FromStream(stream))
                    {
                        picProductImage.Image = new Bitmap(source);
                    }
                }
            }
            catch (Exception ex)
            {
                lblImageFile.Text = "Không đọc được ảnh";

                MessageBox.Show(
                    "Không thể hiển thị ảnh:\n" + ex.Message,
                    "Lỗi hình ảnh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnChooseImage_Click(
            object sender,
            EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn ảnh sản phẩm";

                dialog.Filter =
                    "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    editor.ImagePath = dialog.FileName;

                    RefreshProductImage(dialog.FileName);
                }
            }
        }

        // =========================================
        // 20. HIỂN THỊ SẢN PHẨM
        // =========================================

        private void DisplayProduct(Product product)
        {
            if (product == null)
                return;

            selectedProduct = product;

            editor = new ProductEditor
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Category = product.Category,
                PriceText = product.Price.ToString(
                    "0.##", vietnamCulture),
                Quantity = product.Quantity,
                ImagePath = product.ImagePath
            };

            editorSource.DataSource = editor;

            RefreshProductImage(product.ImagePath);

            errorProvider.Clear();

            btnUpdate.Enabled = true;

            btnDelete.Enabled = true;
        }

        private void StartNewRecord()
        {
            selectedProduct = null;

            suppressSelectionChanged = true;

            dgvProducts.ClearSelection();

            dgvProducts.CurrentCell = null;

            suppressSelectionChanged = false;

            editor = new ProductEditor
            {
                ProductId = GenerateProductId(),
                ProductName = "",
                Category = "",
                PriceText = "",
                Quantity = 0,
                ImagePath = ""
            };

            editorSource.DataSource = editor;

            RefreshProductImage("");

            errorProvider.Clear();

            btnUpdate.Enabled = false;

            btnDelete.Enabled = false;
        }

        private void SelectProductInGrid(Product product)
        {
            int index = products.IndexOf(product);

            if (index < 0 || index >= dgvProducts.Rows.Count)
                return;

            suppressSelectionChanged = true;

            dgvProducts.ClearSelection();

            dgvProducts.Rows[index].Selected = true;

            dgvProducts.CurrentCell =
                dgvProducts.Rows[index].Cells[0];

            suppressSelectionChanged = false;

            DisplayProduct(product);
        }

        private void dgvProducts_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (suppressSelectionChanged)
                return;

            if (dgvProducts.SelectedRows.Count == 0)
                return;

            Product product =
                dgvProducts.SelectedRows[0].DataBoundItem as Product;

            if (product != null)
                DisplayProduct(product);
        }

        // =========================================
        // 21. THÊM SẢN PHẨM
        // =========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;

            if (!ValidateInput(out price))
                return;

            Product product = new Product
            {
                ProductId = txtProductId.Text,
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = editor.ImagePath
            };

            products.Add(product);

            SelectProductInGrid(product);

            MessageBox.Show(
                "Thêm sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================
        // 22. CẬP NHẬT SẢN PHẨM
        // =========================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!");
                return;
            }

            decimal price;

            if (!ValidateInput(out price))
                return;

            selectedProduct.ProductName =
                txtProductName.Text.Trim();

            selectedProduct.Category =
                cboCategory.SelectedItem.ToString();

            selectedProduct.Price = price;

            selectedProduct.Quantity =
                (int)numQuantity.Value;

            selectedProduct.ImagePath = editor.ImagePath;

            productSource.ResetCurrentItem();

            UpdateStatus();

            MessageBox.Show(
                "Cập nhật sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DisplayProduct(selectedProduct);
        }

        // =========================================
        // 23. XÓA SẢN PHẨM
        // =========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int oldIndex = products.IndexOf(selectedProduct);

            suppressSelectionChanged = true;

            products.Remove(selectedProduct);

            suppressSelectionChanged = false;

            if (products.Count > 0)
            {
                int newIndex = Math.Min(
                    oldIndex,
                    products.Count - 1);

                SelectProductInGrid(products[newIndex]);
            }
            else
            {
                StartNewRecord();
            }

            UpdateStatus();

            MessageBox.Show(
                "Xóa sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================
        // 24. LÀM MỚI
        // =========================================

        private void btnClear_Click(object sender, EventArgs e)
        {
            StartNewRecord();

            txtProductName.Focus();
        }

        // =========================================
        // 25. STATUSSTRIP VÀ THỐNG KÊ
        // =========================================

        private void Products_ListChanged(
            object sender,
            ListChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            long totalQuantity = 0;

            decimal totalValue = 0;

            foreach (Product product in products)
            {
                totalQuantity += product.Quantity;

                totalValue += product.Price * product.Quantity;
            }

            lblTotalProducts.Text =
                "Số mặt hàng: " + products.Count;

            lblTotalQuantity.Text =
                "Tổng số lượng: " +
                totalQuantity.ToString("N0", vietnamCulture);

            lblInventoryValue.Text =
                "Giá trị kho: " +
                totalValue.ToString("C0", vietnamCulture);
        }

        // =========================================
        // 26. ĐỒNG HỒ THỜI GIAN THỰC
        // =========================================

        private void StartClock()
        {
            clockTimer = new Timer();

            clockTimer.Interval = 1000;

            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text =
                    "Thời gian: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            clockTimer.Start();

            lblClock.Text =
                "Thời gian: " +
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // =========================================
        // 27. XÁC NHẬN THOÁT
        // =========================================

        private void frmInventoryManager_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                e.Cancel = true;
        }

        private void frmInventoryManager_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (clockTimer != null)
            {
                clockTimer.Stop();
                clockTimer.Dispose();
            }

            ClearProductImage();

            errorProvider.Dispose();
        }

        // =========================================
        // 28. OPEN FILE
        // CSV HOẶC JSON
        // =========================================

        private void OpenDataFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Mở dữ liệu kho";

                dialog.Filter =
                    "Data Files (*.csv;*.json)|*.csv;*.json|" +
                    "CSV Files (*.csv)|*.csv|" +
                    "JSON Files (*.json)|*.json";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string extension =
                    Path.GetExtension(dialog.FileName).ToLowerInvariant();

                if (extension == ".csv")
                {
                    ImportCsvFile(dialog.FileName);
                }
                else if (extension == ".json")
                {
                    ImportJsonFile(dialog.FileName);
                }
                else
                {
                    MessageBox.Show("Định dạng file không được hỗ trợ!");
                }
            }
        }

        // =========================================
        // 29. IMPORT CSV
        // =========================================

        private void ImportCsv()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn file CSV cần nhập";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    ImportCsvFile(dialog.FileName);
                }
            }
        }

        private bool ConfirmReplaceData()
        {
            if (products.Count == 0)
                return true;

            return MessageBox.Show(
                "Danh sách hiện tại sẽ bị thay thế bởi dữ liệu mới. " +
                "Bạn có muốn tiếp tục không?",
                "Xác nhận nhập dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        private string ResolveImagePath(
            string imagePath,
            string dataFile)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return "";

            if (Path.IsPathRooted(imagePath))
                return imagePath;

            string folder = Path.GetDirectoryName(dataFile);

            return Path.GetFullPath(
                Path.Combine(folder, imagePath));
        }

        private void ImportCsvFile(string filePath)
        {
            if (!ConfirmReplaceData())
                return;

            try
            {
                string content = File.ReadAllText(
                    filePath,
                    Encoding.UTF8);

                string firstLine = content.Split(
                    new[] { "\r\n", "\n", "\r" },
                    2,
                    StringSplitOptions.None)[0];

                char separator =
                    firstLine.Contains(";") ? ';' : ',';

                List<List<string>> rows =
                    ParseCsvContent(content, separator);

                if (rows.Count <= 1)
                {
                    MessageBox.Show("File CSV không có dữ liệu!");
                    return;
                }

                List<Product> imported =
                    new List<Product>();

                HashSet<string> ids =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                int errorCount = 0;

                for (int i = 1; i < rows.Count; i++)
                {
                    List<string> fields = rows[i];

                    if (fields.Count == 1 &&
                        string.IsNullOrWhiteSpace(fields[0]))
                        continue;

                    if (fields.Count < 6)
                    {
                        errorCount++;
                        continue;
                    }

                    string id = fields[0].Trim();

                    string name = fields[1].Trim();

                    string category = fields[2].Trim();

                    decimal price;

                    int quantity;

                    bool priceValid = decimal.TryParse(
                        fields[3],
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out price);

                    bool quantityValid = int.TryParse(
                        fields[4],
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out quantity);

                    if (string.IsNullOrWhiteSpace(id) ||
                        string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(category) ||
                        !priceValid ||
                        !quantityValid ||
                        price < 0 ||
                        quantity < 0 ||
                        !ids.Add(id))
                    {
                        errorCount++;
                        continue;
                    }

                    Product product = new Product
                    {
                        ProductId = id,
                        ProductName = name,
                        Category = category,
                        Price = price,
                        Quantity = quantity,
                        ImagePath = ResolveImagePath(
                            fields[5],
                            filePath)
                    };

                    imported.Add(product);
                }

                ReplaceProducts(imported);

                MessageBox.Show(
                    "Nhập CSV hoàn tất!\n" +
                    "Số sản phẩm thành công: " + imported.Count +
                    "\nSố dòng bị bỏ qua: " + errorCount,
                    "Kết quả nhập dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đọc file CSV:\n" + ex.Message,
                    "Lỗi nhập CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 30. PARSE CSV CÓ DẤU NHÁY
        // =========================================

        private List<List<string>> ParseCsvContent(
            string content,
            char separator)
        {
            List<List<string>> rows =
                new List<List<string>>();

            List<string> row = new List<string>();

            StringBuilder field = new StringBuilder();

            bool insideQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char c = content[i];

                if (c == '"')
                {
                    if (insideQuotes &&
                        i + 1 < content.Length &&
                        content[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }
                }
                else if (c == separator && !insideQuotes)
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if ((c == '\r' || c == '\n') && !insideQuotes)
                {
                    if (c == '\r' &&
                        i + 1 < content.Length &&
                        content[i + 1] == '\n')
                    {
                        i++;
                    }

                    row.Add(field.ToString());

                    field.Clear();

                    rows.Add(row);

                    row = new List<string>();
                }
                else
                {
                    field.Append(c);
                }
            }

            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }

            return rows;
        }

        // =========================================
        // 31. THAY THẾ DANH SÁCH SẢN PHẨM
        // =========================================

        private void ReplaceProducts(List<Product> imported)
        {
            suppressSelectionChanged = true;

            products.Clear();

            foreach (Product product in imported)
            {
                products.Add(product);
            }

            dgvProducts.ClearSelection();

            dgvProducts.CurrentCell = null;

            suppressSelectionChanged = false;

            selectedProduct = null;

            UpdateNextId();

            UpdateStatus();

            if (products.Count > 0)
            {
                SelectProductInGrid(products[0]);
            }
            else
            {
                StartNewRecord();
            }
        }

        // =========================================
        // 32. IMPORT JSON
        // =========================================

        private void ImportJsonFile(string filePath)
        {
            if (!ConfirmReplaceData())
                return;

            try
            {
                string content = File.ReadAllText(
                    filePath,
                    Encoding.UTF8);

                List<Product> data =
                    JsonSerializer.Deserialize<List<Product>>(
                        content,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (data == null)
                    throw new Exception("File JSON không hợp lệ.");

                List<Product> imported =
                    new List<Product>();

                HashSet<string> ids =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                foreach (Product product in data)
                {
                    if (product == null ||
                        string.IsNullOrWhiteSpace(product.ProductId) ||
                        string.IsNullOrWhiteSpace(product.ProductName) ||
                        string.IsNullOrWhiteSpace(product.Category) ||
                        product.Price < 0 ||
                        product.Quantity < 0 ||
                        !ids.Add(product.ProductId))
                    {
                        continue;
                    }

                    product.ImagePath = ResolveImagePath(
                        product.ImagePath,
                        filePath);

                    imported.Add(product);
                }

                ReplaceProducts(imported);

                MessageBox.Show(
                    "Nhập JSON thành công!\nSố sản phẩm: " +
                    imported.Count,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đọc file JSON:\n" + ex.Message,
                    "Lỗi nhập JSON",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 33. CHUYỂN DỮ LIỆU SANG CSV
        // =========================================

        private string CsvEscape(
            string value,
            char separator)
        {
            if (value == null)
                value = "";

            if (value.Contains(separator.ToString()) ||
                value.Contains("\"") ||
                value.Contains("\r") ||
                value.Contains("\n"))
            {
                return "\"" +
                    value.Replace("\"", "\"\"") +
                    "\"";
            }

            return value;
        }

        // =========================================
        // 34. EXPORT CSV
        // =========================================

        private void ExportCsv()
        {
            if (products.Count == 0)
            {
                MessageBox.Show(
                    "Không có sản phẩm để xuất CSV!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Xuất dữ liệu kho";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.FileName = "DanhSachKho.csv";

                dialog.DefaultExt = "csv";

                dialog.AddExtension = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    ExportCsvFile(dialog.FileName);
                }
            }
        }

        private void ExportCsvFile(string filePath)
        {
            try
            {
                char separator = ';';

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "ProductId;ProductName;Category;Price;Quantity;ImagePath");

                foreach (Product product in products)
                {
                    string[] fields =
                    {
                        CsvEscape(product.ProductId, separator),
                        CsvEscape(product.ProductName, separator),
                        CsvEscape(product.Category, separator),

                        product.Price.ToString(
                            CultureInfo.InvariantCulture),

                        product.Quantity.ToString(
                            CultureInfo.InvariantCulture),

                        CsvEscape(product.ImagePath, separator)
                    };

                    csv.AppendLine(
                        string.Join(";", fields));
                }

                File.WriteAllText(
                    filePath,
                    csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Xuất CSV thành công!\n" + filePath,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xuất CSV:\n" + ex.Message,
                    "Lỗi xuất CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // 35. SAVE REPORT - XUẤT TXT
        // =========================================

        private void SaveReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Lưu báo cáo tổng hợp";

                dialog.Filter = "Text Files (*.txt)|*.txt";

                dialog.FileName = "BaoCaoKho.txt";

                dialog.DefaultExt = "txt";

                dialog.AddExtension = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    SaveReportFile(dialog.FileName);
                }
            }
        }

        private void SaveReportFile(string filePath)
        {
            try
            {
                long totalQuantity = 0;

                decimal totalValue = 0;

                StringBuilder report = new StringBuilder();

                report.AppendLine("======================================");

                report.AppendLine("       BÁO CÁO TỔNG HỢP KHO");

                report.AppendLine("======================================");

                report.AppendLine(
                    "Thời gian: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                report.AppendLine();

                report.AppendLine("DANH SÁCH SẢN PHẨM");

                report.AppendLine("--------------------------------------");

                foreach (Product product in products)
                {
                    totalQuantity += product.Quantity;

                    totalValue += product.Price * product.Quantity;

                    report.AppendLine(
                        "Mã sản phẩm: " + product.ProductId);

                    report.AppendLine(
                        "Tên sản phẩm: " + product.ProductName);

                    report.AppendLine(
                        "Loại sản phẩm: " + product.Category);

                    report.AppendLine(
                        "Đơn giá: " +
                        product.Price.ToString("C0", vietnamCulture));

                    report.AppendLine(
                        "Số lượng: " + product.Quantity);

                    report.AppendLine(
                        "Ảnh: " + product.ImagePath);

                    report.AppendLine("--------------------------------------");
                }

                report.AppendLine();

                report.AppendLine(
                    "TỔNG SỐ MẶT HÀNG: " + products.Count);

                report.AppendLine(
                    "TỔNG SỐ LƯỢNG: " +
                    totalQuantity.ToString("N0", vietnamCulture));

                report.AppendLine(
                    "TỔNG GIÁ TRỊ KHO: " +
                    totalValue.ToString("C0", vietnamCulture));

                File.WriteAllText(
                    filePath,
                    report.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Lưu báo cáo thành công!\n" + filePath,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu báo cáo:\n" + ex.Message,
                    "Lỗi lưu báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
