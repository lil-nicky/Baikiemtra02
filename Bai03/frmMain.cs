
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySieuThiMDI
{
    public class frmMain : Form
    {
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblMessage;

        private ToolStripProgressBar progressBar;

        private string currentUser = "admin";

        public frmMain()
        {
            IsMdiContainer = true;

            Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ";

            StartPosition = FormStartPosition.CenterScreen;

            WindowState = FormWindowState.Maximized;

            MinimumSize = new Size(1000, 650);

            BuildMenu();

            BuildStatusStrip();

            FormClosing += frmMain_FormClosing;
        }

        // =====================================
        // TẠO MENU
        // =====================================

        private void BuildMenu()
        {
            MenuStrip menu = new MenuStrip
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10)
            };

            // HỆ THỐNG
            ToolStripMenuItem systemMenu =
                new ToolStripMenuItem("Hệ thống");

            ToolStripMenuItem logoutItem =
                new ToolStripMenuItem("Đăng xuất");

            ToolStripMenuItem exitItem =
                new ToolStripMenuItem("Thoát");

            systemMenu.DropDownItems.Add(logoutItem);

            systemMenu.DropDownItems.Add(
                new ToolStripSeparator());

            systemMenu.DropDownItems.Add(exitItem);

            // DANH MỤC
            ToolStripMenuItem catalogMenu =
                new ToolStripMenuItem("Danh mục");

            ToolStripMenuItem productItem =
                new ToolStripMenuItem("Quản lý sản phẩm");

            ToolStripMenuItem stockItem =
                new ToolStripMenuItem("Quản lý nhập xuất");

            catalogMenu.DropDownItems.Add(productItem);

            catalogMenu.DropDownItems.Add(stockItem);

            // BÁO CÁO
            ToolStripMenuItem reportMenu =
                new ToolStripMenuItem("Báo cáo");

            ToolStripMenuItem revenueItem =
                new ToolStripMenuItem("Thống kê doanh thu");

            reportMenu.DropDownItems.Add(revenueItem);

            // CỬA SỔ
            ToolStripMenuItem windowMenu =
                new ToolStripMenuItem("Cửa sổ");

            ToolStripMenuItem cascadeItem =
                new ToolStripMenuItem("Cascade");

            ToolStripMenuItem horizontalItem =
                new ToolStripMenuItem("Tile Horizontal");

            ToolStripMenuItem verticalItem =
                new ToolStripMenuItem("Tile Vertical");

            windowMenu.DropDownItems.Add(cascadeItem);

            windowMenu.DropDownItems.Add(horizontalItem);

            windowMenu.DropDownItems.Add(verticalItem);

            // Thêm menu vào MenuStrip
            menu.Items.Add(systemMenu);

            menu.Items.Add(catalogMenu);

            menu.Items.Add(reportMenu);

            menu.Items.Add(windowMenu);

            MainMenuStrip = menu;

            Controls.Add(menu);

            // Đăng ký sự kiện
            logoutItem.Click += (s, e) => Logout();

            exitItem.Click += (s, e) => Close();

            productItem.Click += (s, e) =>
                OpenChild(() => new frmProductCatalog());

            stockItem.Click += (s, e) =>
                OpenChild(() => new frmStockMovement());

            revenueItem.Click += (s, e) =>
                OpenChild(() => new frmAsyncReport());

            cascadeItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.Cascade);

            horizontalItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileHorizontal);

            verticalItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileVertical);
        }

        // =====================================
        // TẠO STATUSSTRIP
        // =====================================

        private void BuildStatusStrip()
        {
            StatusStrip status = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                SizingGrip = false
            };

            lblUser = new ToolStripStatusLabel();

            lblUser.Text = "Người dùng: " + currentUser;

            lblMessage = new ToolStripStatusLabel();

            lblMessage.Text = "Sẵn sàng";

            lblMessage.Spring = true;

            lblMessage.TextAlign =
                ContentAlignment.MiddleRight;

            progressBar = new ToolStripProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Style = ProgressBarStyle.Continuous,
                Visible = false,
                Size = new Size(180, 16)
            };

            status.Items.Add(lblUser);

            status.Items.Add(
                new ToolStripStatusLabel("|"));

            status.Items.Add(lblMessage);

            status.Items.Add(progressBar);

            Controls.Add(status);
        }

        // =====================================
        // MỞ FORM CON MDI
        // =====================================

        private void OpenChild<T>(Func<T> createForm)
            where T : Form
        {
            // Kiểm tra Form đã được mở chưa
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    if (child.WindowState ==
                        FormWindowState.Minimized)
                    {
                        child.WindowState =
                            FormWindowState.Normal;
                    }

                    child.Activate();

                    return;
                }
            }

            // Nếu chưa có thì tạo Form mới
            T form = createForm();

            form.MdiParent = this;

            form.StartPosition = FormStartPosition.CenterScreen;

            form.Show();
        }

        // =====================================
        // PROGRESSBAR DÙNG CHUNG
        // =====================================

        private void ExecuteOnUiThread(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(action);
                }
                catch (InvalidOperationException)
                {
                    // Form đang đóng
                }

                return;
            }

            action();
        }

        public void BeginSharedProgress(string message)
        {
            ExecuteOnUiThread(() =>
            {
                progressBar.Visible = true;

                progressBar.Value = 0;

                lblMessage.Text = message;
            });
        }

        public void ReportSharedProgress(int value)
        {
            ExecuteOnUiThread(() =>
            {
                progressBar.Visible = true;

                progressBar.Value = Math.Max(
                    progressBar.Minimum,
                    Math.Min(progressBar.Maximum, value)
                );
            });
        }

        public void EndSharedProgress()
        {
            ExecuteOnUiThread(() =>
            {
                progressBar.Value = 0;

                progressBar.Visible = false;

                lblMessage.Text = "Sẵn sàng";
            });
        }

        // =====================================
        // ĐĂNG XUẤT
        // =====================================

        private void Logout()
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            foreach (Form child in MdiChildren)
            {
                child.Close();
            }

            currentUser = "Khách";

            lblUser.Text = "Người dùng: " + currentUser;

            lblMessage.Text = "Đã đăng xuất phiên demo";
        }

        // =====================================
        // XÁC NHẬN THOÁT
        // =====================================

        private void frmMain_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát hệ thống không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                e.Cancel = true;
        }
    }
}
