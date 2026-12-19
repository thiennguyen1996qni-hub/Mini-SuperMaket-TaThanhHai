using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object sender, EventArgs e)
        {
            // Bảo vệ phân quyền lớp thứ 2 ngay bên trong FormQuickReport
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpReportDate.Value = DateTime.Today;
            await LoadReportByDateAsync(dtpReportDate.Value);
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            await LoadReportByDateAsync(dtpReportDate.Value);
        }

        private async Task LoadReportByDateAsync(DateTime reportDate)
        {
            try
            {
                string dateParam = reportDate.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>($"orders/quick-report?date={dateParam}");
                if (report != null)
                {
                    lblTotalOrders.Text = $"{report.TotalOrders} hóa đơn";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvReportOrders.DataSource = report.Orders;

                    if (dgvReportOrders.Columns["OrderId"] != null) dgvReportOrders.Columns["OrderId"].HeaderText = "Mã HĐ";
                    if (dgvReportOrders.Columns["OrderTime"] != null) dgvReportOrders.Columns["OrderTime"].HeaderText = "Thời gian";
                    if (dgvReportOrders.Columns["CashierUsername"] != null) dgvReportOrders.Columns["CashierUsername"].HeaderText = "Thu ngân";
                    if (dgvReportOrders.Columns["CustomerName"] != null) dgvReportOrders.Columns["CustomerName"].HeaderText = "Khách hàng";
                    if (dgvReportOrders.Columns["ItemCount"] != null) dgvReportOrders.Columns["ItemCount"].HeaderText = "Tổng SL";
                    if (dgvReportOrders.Columns["TotalAmount"] != null)
                    {
                        dgvReportOrders.Columns["TotalAmount"].HeaderText = "Tổng tiền (VNĐ)";
                        dgvReportOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public string ReportDate { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<OrderSummaryItemDto> Orders { get; set; } = new();
    }

    public class OrderSummaryItemDto
    {
        public int OrderId { get; set; }
        public string OrderTime { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
