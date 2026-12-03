
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace QuanLySieuThiMDI
{
    public class frmProductCatalog : Form
    {
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPrice;

        private ComboBox cboCategory;

        private NumericUpDown numQuantity;

        private PictureBox picImage;

        private Button btnChooseImage;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvProducts;

        private Label lblImage;

        private ErrorProvider errorProvider;

        private readonly BindingSource source =
            new BindingSource();

        private Product selectedProduct;

        private string selectedImagePath = "";

        private readonly CultureInfo vi =
            CultureInfo.GetCultureInfo("vi-VN");

        public frmProductCatalog()
        {
            Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";

            Size = new Size(1050, 700);

            MinimumSize = new Size(900, 600);

            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();

            errorProvider = new ErrorProvider
            {
                ContainerControl = this
            };

            ConfigureControls();

            ConfigureGrid();

            InitializeBinding();

            RegisterEvents();

            ClearForm();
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
                Padding = new Padding(10)
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 235));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            GroupBox grpInput = new GroupBox
            {
                Text = "THÔNG TIN SẢN PHẨM",
                Dock = DockStyle.Fill
            };

            TableLayoutPanel input =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 3,
                    RowCount = 1,
                    Padding = new Padding(10)
                };

            input.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 65));

            input.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35));

            input.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 0));

            TableLayoutPanel fields =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 5
                };

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 120));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < 5; i++)
            {
                fields.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 20));
            }

            txtId = new TextBox();

            txtName = new TextBox();

            txtPrice = new TextBox();

            cboCategory = new ComboBox();

            numQuantity = new NumericUpDown();

            AddField(fields, "Mã sản phẩm:", txtId, 0);

            AddField(fields, "Tên sản phẩm:", txtName, 1);

            AddField(fields, "Loại:", cboCategory, 2);

            AddField(fields, "Đơn giá:", txtPrice, 3);

            AddField(fields, "Số lượng:", numQuantity, 4);

            input.Controls.Add(fields, 0, 0);

            // Hình ảnh
            TableLayoutPanel imageLayout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 3
                };

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25));

            picImage = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnChooseImage = new Button
            {
                Text = "CHỌN ẢNH",
                Dock = DockStyle.Fill
            };

            lblImage = new Label
            {
                Text = "Chưa chọn ảnh",
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            };

            imageLayout.Controls.Add(picImage, 0, 0);

            imageLayout.Controls.Add(btnChooseImage, 0, 1);

            imageLayout.Controls.Add(lblImage, 0, 2);

            input.Controls.Add(imageLayout, 1, 0);

            grpInput.Controls.Add(input);

            // Khu vực danh sách
            GroupBox grpList = new GroupBox
            {
                Text = "DANH SÁCH SẢN PHẨM",
                Dock = DockStyle.Fill
            };

            TableLayoutPanel listLayout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 2
                };

            listLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 48));

            listLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false
            };

            btnAdd = CreateButton(
                "THÊM", Color.SeaGreen);

            btnUpdate = CreateButton(
                "CẬP NHẬT", Color.RoyalBlue);

            btnDelete = CreateButton(
                "XÓA", Color.Firebrick);

            btnClear = CreateButton(
                "LÀM MỚI", Color.Gray);

            buttons.Controls.Add(btnAdd);

            buttons.Controls.Add(btnUpdate);

            buttons.Controls.Add(btnDelete);

            buttons.Controls.Add(btnClear);

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill
            };

            listLayout.Controls.Add(buttons, 0, 0);

            listLayout.Controls.Add(dgvProducts, 0, 1);

            grpList.Controls.Add(listLayout);

            root.Controls.Add(grpInput, 0, 0);

            root.Controls.Add(grpList, 0, 1);

            Controls.Add(root);
        }

        private void AddField(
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

            control.Margin = new Padding(3, 5, 8, 5);

            layout.Controls.Add(label, 0, row);

            layout.Controls.Add(control, 1, row);
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(125, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
        }

        // =====================================
        // CẤU HÌNH CONTROL
        // =====================================

        private void ConfigureControls()
        {
            txtId.ReadOnly = true;

            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCategory.Items.AddRange(new object[]
            {
                "Điện tử",
                "Thực phẩm",
                "Đồ uống",
                "Gia dụng",
                "Phụ kiện",
                "Khác"
            });

            numQuantity.Minimum = 0;

            numQuantity.Maximum = 1000000;
        }

        // =====================================
        // DATAGRIDVIEW
        // =====================================

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;

            dgvProducts.Columns.Clear();

            dgvProducts.ReadOnly = true;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;

            dgvProducts.AllowUserToAddRows = false;

            dgvProducts.RowHeadersVisible = false;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            AddGridColumn("ProductId", "Mã SP", 15);

            AddGridColumn("ProductName", "Tên sản phẩm", 24);

            AddGridColumn("Category", "Loại", 16);

            DataGridViewTextBoxColumn price =
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Đơn giá",
                    DataPropertyName = nameof(Product.Price),
                    FillWeight = 18
                };

            price.DefaultCellStyle.Format = "N0";

            dgvProducts.Columns.Add(price);

            AddGridColumn("Quantity", "Số lượng", 12);

            AddGridColumn("ImageFileName", "Ảnh", 15);
        }

        private void AddGridColumn(
            string property,
            string header,
            float weight)
        {
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = header,
                    DataPropertyName = property,
                    FillWeight = weight
                });
        }

        // =====================================
        // BINDING
        // =====================================

        private void InitializeBinding()
        {
            source.DataSource = SupermarketData.Products;

            dgvProducts.DataSource = source;
        }

        // =====================================
        // SỰ KIỆN
        // =====================================

        private void RegisterEvents()
        {
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click += btnDelete_Click;

            btnClear.Click += (s, e) => ClearForm();

            btnChooseImage.Click += btnChooseImage_Click;

            dgvProducts.SelectionChanged +=
                dgvProducts_SelectionChanged;
        }

        // =====================================
        // VALIDATION
        // =====================================

        private bool ValidateInput(out decimal price)
        {
            bool valid = true;

            price = 0;

            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider.SetError(
                    txtName,
                    "Tên sản phẩm không được để trống");

                valid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(
                    cboCategory,
                    "Vui lòng chọn loại sản phẩm");

                valid = false;
            }

            if (!decimal.TryParse(
                txtPrice.Text,
                NumberStyles.Number,
                vi,
                out price) || price < 0)
            {
                errorProvider.SetError(
                    txtPrice,
                    "Đơn giá không hợp lệ");

                valid = false;
            }

            return valid;
        }

        // =====================================
        // CHỌN ẢNH
        // =====================================

        private void btnChooseImage_Click(
            object sender,
            EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = dialog.FileName;

                    ShowImage(selectedImagePath);
                }
            }
        }

        private void ShowImage(string path)
        {
            if (picImage.Image != null)
            {
                Image old = picImage.Image;

                picImage.Image = null;

                old.Dispose();
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                lblImage.Text = "Chưa chọn ảnh";
                return;
            }

            lblImage.Text = Path.GetFileName(path);

            if (!File.Exists(path))
                return;

            using (Image image = Image.FromFile(path))
            {
                picImage.Image = new Bitmap(image);
            }
        }

        // =====================================
        // THÊM
        // =====================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;

            if (!ValidateInput(out price))
                return;

            Product product = new Product
            {
                ProductId = SupermarketData.GenerateProductId(),
                ProductName = txtName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = selectedImagePath
            };

            SupermarketData.Products.Add(product);

            MessageBox.Show("Thêm sản phẩm thành công!");

            ClearForm();
        }

        // =====================================
        // CẬP NHẬT
        // =====================================

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            decimal price;

            if (!ValidateInput(out price))
                return;

            selectedProduct.ProductName = txtName.Text.Trim();

            selectedProduct.Category =
                cboCategory.SelectedItem.ToString();

            selectedProduct.Price = price;

            selectedProduct.Quantity = (int)numQuantity.Value;

            selectedProduct.ImagePath = selectedImagePath;

            source.ResetCurrentItem();

            MessageBox.Show("Cập nhật thành công!");

        }

        // =====================================
        // XÓA
        // =====================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
                return;

            DialogResult result = MessageBox.Show(
                "Bạn chắc chắn muốn xóa sản phẩm?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SupermarketData.Products.Remove(selectedProduct);

                ClearForm();
            }
        }

        // =====================================
        // CHỌN DÒNG
        // =====================================

     

        private void dgvProducts_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
                return;

            Product product =
                dgvProducts.SelectedRows[0].DataBoundItem as Product;

            if (product == null)
                return;

            selectedProduct = product;

            txtId.Text = product.ProductId;

            txtName.Text = product.ProductName;

            cboCategory.SelectedItem = product.Category;

            txtPrice.Text = product.Price.ToString("N0", vi);

            numQuantity.Value = product.Quantity;

            selectedImagePath = product.ImagePath;

            ShowImage(product.ImagePath);
        }

        // =====================================
        // LÀM MỚI
        // =====================================

        private void ClearForm()
        {
            selectedProduct = null;

            txtId.Text = SupermarketData.GenerateProductId();

            txtName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();

            numQuantity.Value = 0;

            selectedImagePath = "";

            ShowImage("");

            errorProvider.Clear();

            dgvProducts.ClearSelection();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picImage.Image != null)
            {
                picImage.Image.Dispose();

                picImage.Image = null;
            }

            errorProvider.Dispose();

            base.OnFormClosed(e);
        }
    }
}
