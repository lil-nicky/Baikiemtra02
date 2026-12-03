
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySieuThiMDI
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;
        private Button btnCancelReport;

        private Button btnStartSync;
        private Button btnStopSync;

        private Label lblReportResult;
        private Label lblSyncStatus;

        private DataGridView dgvSync;

        private CancellationTokenSource reportCts;

        private CancellationTokenSource syncCts;

        private readonly List<ProductSnapshot> snapshot =
            new List<ProductSnapshot>();

        // Dữ liệu bản sao, không truy cập BindingList
        // từ Background Thread
        private class ProductSnapshot
        {
            public string ProductName { get; set; }

            public decimal Price { get; set; }

            public int Quantity { get; set; }
        }

        private class RevenueResult
        {
            public int ProductCount { get; set; }

            public int TotalSold { get; set; }

            public decimal Revenue { get; set; }
        }

        public frmAsyncReport()
        {
            Text = "BÁO CÁO DOANH THU VÀ ĐỒNG BỘ DỮ LIỆU";

            Size = new Size(1050, 680);

            MinimumSize = new Size(900, 550);

            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();

            ConfigureGrid();

            RegisterEvents();

            UpdateButtons();
        }

        // =========================================
        // 1. XÂY DỰNG GIAO DIỆN
        // =========================================

        private void BuildInterface()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 180));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Khu vực báo cáo
            GroupBox grpReport = new GroupBox
            {
                Text = "BÁO CÁO THỐNG KÊ DOANH THU",
                Dock = DockStyle.Fill
            };

            FlowLayoutPanel reportPanel =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.LeftToRight,
                    Padding = new Padding(12),
                    WrapContents = true
                };

            btnLoadReport = CreateButton(
                "TẢI BÁO CÁO DOANH THU",
                Color.FromArgb(37, 99, 235),
                220);

            btnCancelReport = CreateButton(
                "HỦY TẢI",
                Color.FromArgb(220, 38, 38),
                120);


            lblReportResult = new Label
            {
                Text = "Chưa có báo cáo",
                AutoSize = false,
                Width = 800,
                Height = 115,
                Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 64, 120),
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(10)
            };


            reportPanel.Controls.Add(btnLoadReport);

            reportPanel.Controls.Add(btnCancelReport);

            reportPanel.Controls.Add(lblReportResult);

            grpReport.Controls.Add(reportPanel);

            // Khu vực đồng bộ
            GroupBox grpSync = new GroupBox
            {
                Text = "ĐỒNG BỘ DỮ LIỆU NỀN",
                Dock = DockStyle.Fill
            };

            FlowLayoutPanel syncPanel =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(10),
                    WrapContents = false
                };

            btnStartSync = CreateButton(
                "BẮT ĐẦU ĐỒNG BỘ",
                Color.FromArgb(22, 163, 74),
                190);

            btnStopSync = CreateButton(
                "DỪNG ĐỒNG BỘ",
                Color.FromArgb(220, 38, 38),
                165);

            lblSyncStatus = new Label
            {
                Text = "Đang chờ đồng bộ",
                AutoSize = false,
                Width = 400,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(12, 5, 5, 5)
            };

            syncPanel.Controls.Add(btnStartSync);

            syncPanel.Controls.Add(btnStopSync);

            syncPanel.Controls.Add(lblSyncStatus);

            grpSync.Controls.Add(syncPanel);

            // Khu vực lịch sử đồng bộ
            GroupBox grpHistory = new GroupBox
            {
                Text = "NHẬT KÝ ĐỒNG BỘ DỮ LIỆU",
                Dock = DockStyle.Fill
            };

            dgvSync = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };

            grpHistory.Controls.Add(dgvSync);

            root.Controls.Add(grpReport, 0, 0);

            root.Controls.Add(grpSync, 0, 1);

            root.Controls.Add(grpHistory, 0, 2);

            Controls.Add(root);
        }

        private Button CreateButton(
            string text,
            Color color,
            int width)
        {
            return new Button
            {
                Text = text,
                Size = new Size(width, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),
                Margin = new Padding(5)
            };
        }

        // =========================================
        // 2. CẤU HÌNH DATAGRIDVIEW
        // =========================================

        private void ConfigureGrid()
        {
            dgvSync.AutoGenerateColumns = false;

            dgvSync.Columns.Clear();

            dgvSync.ReadOnly = true;

            dgvSync.AllowUserToAddRows = false;

            dgvSync.AllowUserToDeleteRows = false;

            dgvSync.RowHeadersVisible = false;

            dgvSync.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSync.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSync.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Thời gian",
                    Name = "colTime",
                    FillWeight = 25
                });

            dgvSync.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Nội dung đồng bộ",
                    Name = "colMessage",
                    FillWeight = 50
                });

            dgvSync.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Đơn hàng mới",
                    Name = "colOrders",
                    FillWeight = 25
                });
        }

        // =========================================
        // 3. ĐĂNG KÝ SỰ KIỆN
        // =========================================

        private void RegisterEvents()
        {
            btnLoadReport.Click += async (s, e) =>
                await LoadRevenueReportAsync();

            btnCancelReport.Click += (s, e) =>
                reportCts?.Cancel();

            btnStartSync.Click += async (s, e) =>
                await RunSyncLoopAsync();

            btnStopSync.Click += (s, e) =>
                syncCts?.Cancel();

            FormClosing += frmAsyncReport_FormClosing;
        }

        // =========================================
        // 4. CẬP NHẬT TRẠNG THÁI NÚT
        // =========================================

        private void UpdateButtons()
        {
            btnLoadReport.Enabled = reportCts == null;

            btnCancelReport.Enabled = reportCts != null;

            btnStartSync.Enabled = syncCts == null;

            btnStopSync.Enabled = syncCts != null;
        }

        // =========================================
        // 5. CHỤP DỮ LIỆU TRƯỚC KHI CHẠY THREAD
        // =========================================

        private List<ProductSnapshot> GetProductSnapshot()
        {
            List<ProductSnapshot> result =
                new List<ProductSnapshot>();

            // Đọc danh sách trong UI Thread
            foreach (Product product in SupermarketData.Products)
            {
                result.Add(new ProductSnapshot
                {
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = product.Quantity
                });
            }

            return result;
        }

        // =========================================
        // 6. SCENARIO B: TẢI BÁO CÁO BẤT ĐỒNG BỘ
        // =========================================

        private async Task LoadRevenueReportAsync()
        {
            if (reportCts != null)
                return;

            CancellationTokenSource cts =
                new CancellationTokenSource();

            reportCts = cts;

            // Chụp dữ liệu trên UI Thread
            List<ProductSnapshot> data =
                GetProductSnapshot();

            frmMain parent = MdiParent as frmMain;

            parent?.BeginSharedProgress(
                "Đang tải báo cáo doanh thu...");

            // Progress được tạo trên UI Thread
            IProgress<int> progress =
                new Progress<int>(value =>
                {
                    parent?.ReportSharedProgress(value);
                });

            UpdateButtons();

            lblReportResult.Text =
                "Đang xử lý dữ liệu, vui lòng chờ...";

            try
            {
                CancellationToken token = cts.Token;

                // Đẩy tác vụ sang Thread Pool
                RevenueResult result = await Task.Run(
                    async () =>
                    {
                        // Giả lập truy xuất và xử lý dữ liệu lớn
                        // 100 lần x 40ms = khoảng 4 giây

                        for (int i = 1; i <= 100; i++)
                        {
                            token.ThrowIfCancellationRequested();

                            await Task.Delay(40, token);

                            progress.Report(i);
                        }

                        decimal revenue = 0;

                        int totalSold = 0;

                        foreach (ProductSnapshot product in data)
                        {
                            // Giả lập 30% lượng hàng tồn được bán
                            int sold = (int)Math.Ceiling(
                                product.Quantity * 0.30m);

                            totalSold += sold;

                            revenue += product.Price * sold;
                        }

                        return new RevenueResult
                        {
                            ProductCount = data.Count,
                            TotalSold = totalSold,
                            Revenue = revenue
                        };
                    },
                    token);

                lblReportResult.Text =
                    "BÁO CÁO HOÀN THÀNH\n" +
                    "Số mặt hàng: " + result.ProductCount +
                    "\nSố lượng bán giả lập: " + result.TotalSold +
                    "\nDoanh thu ước tính: " +
                    result.Revenue.ToString("N0") + " VNĐ";
            }
            catch (OperationCanceledException)
            {
                lblReportResult.Text =
                    "Đã hủy quá trình tải báo cáo.";
            }
            catch (Exception ex)
            {
                lblReportResult.Text =
                    "Lỗi tải báo cáo: " + ex.Message;
            }
            finally
            {
                parent?.EndSharedProgress();

                if (ReferenceEquals(reportCts, cts))
                    reportCts = null;

                cts.Dispose();

                if (!IsDisposed)
                    UpdateButtons();
            }
        }

        // =========================================
        // 7. SCENARIO C: ĐỒNG BỘ CHẠY NGẦM
        // =========================================

        private async Task RunSyncLoopAsync()
        {
            if (syncCts != null)
                return;

            CancellationTokenSource cts =
                new CancellationTokenSource();

            syncCts = cts;

            CancellationToken token = cts.Token;

            UpdateButtons();

            lblSyncStatus.Text =
                "Đang đồng bộ, chu kỳ 2 giây...";

            try
            {
                // Chạy vòng lặp trên Thread Pool
                await Task.Run(
                    async () =>
                    {
                        Random random = new Random();

                        int totalNewOrders = 0;

                        while (!token.IsCancellationRequested)
                        {
                            // Mỗi 2 giây giả lập dữ liệu mới
                            await Task.Delay(2000, token);

                            int newOrders = random.Next(1, 5);

                            totalNewOrders += newOrders;

                            string time =
                                DateTime.Now.ToString(
                                    "dd/MM/yyyy HH:mm:ss");

                            string message =
                                "Phát hiện đơn hàng mới";

                            // Tuyệt đối không truy cập Control trực tiếp
                            // từ Thread phụ
                            AppendSyncLogThreadSafe(
                                time,
                                message,
                                newOrders,
                                totalNewOrders);
                        }
                    },
                    token);
            }
            catch (OperationCanceledException)
            {
                // Người dùng đã nhấn Dừng đồng bộ
            }
            finally
            {
                if (ReferenceEquals(syncCts, cts))
                    syncCts = null;

                cts.Dispose();

                if (!IsDisposed)
                {
                    lblSyncStatus.Text =
                        "Đã dừng đồng bộ.";

                    UpdateButtons();
                }
            }
        }

        // =========================================
        // 8. SAFE CROSS-THREAD OPERATION
        // =========================================

        private void AppendSyncLogThreadSafe(
            string time,
            string message,
            int newOrders,
            int totalOrders)
        {
            // Kiểm tra có đang chạy ngoài UI Thread không
            if (this.InvokeRequired)
            {
                try
                {
                    // Chuyển thao tác về UI Thread
                    this.Invoke(
                        new Action(() =>
                        {
                            AppendSyncLogThreadSafe(
                                time,
                                message,
                                newOrders,
                                totalOrders);
                        }));
                }
                catch (InvalidOperationException)
                {
                    // Form đang đóng hoặc handle đã bị hủy
                }

                return;
            }

            // Từ đây trở xuống chỉ chạy trên UI Thread
            if (IsDisposed || !IsHandleCreated)
                return;

            lblSyncStatus.Text =
                "Đồng bộ thành công: " +
                totalOrders + " đơn hàng";

            dgvSync.Rows.Insert(
                0,
                time,
                message,
                newOrders);

            // Giữ tối đa 200 dòng nhật ký
            while (dgvSync.Rows.Count > 200)
            {
                dgvSync.Rows.RemoveAt(
                    dgvSync.Rows.Count - 1);
            }
        }

        // =========================================
        // 9. DỪNG CÁC TÁC VỤ KHI ĐÓNG FORM
        // =========================================

        private void frmAsyncReport_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            reportCts?.Cancel();

            syncCts?.Cancel();
        }
    }
}
