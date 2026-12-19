namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelFilterBar = new System.Windows.Forms.Panel();
            this.lblDateCaption = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.panelKpiContainer = new System.Windows.Forms.TableLayoutPanel();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.lblCardOrdersTitle = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblCardRevenueTitle = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.cardBestSeller = new System.Windows.Forms.Panel();
            this.lblCardBestSellerTitle = new System.Windows.Forms.Label();
            this.lblBestSeller = new System.Windows.Forms.Label();
            this.grpOrderHistory = new System.Windows.Forms.GroupBox();
            this.dgvReportOrders = new System.Windows.Forms.DataGridView();
            this.panelFilterBar.SuspendLayout();
            this.panelKpiContainer.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardBestSeller.SuspendLayout();
            this.grpOrderHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportOrders)).BeginInit();
            this.SuspendLayout();

            // panelFilterBar
            this.panelFilterBar.BackColor = System.Drawing.Color.White;
            this.panelFilterBar.Controls.Add(this.btnRunReport);
            this.panelFilterBar.Controls.Add(this.dtpReportDate);
            this.panelFilterBar.Controls.Add(this.lblDateCaption);
            this.panelFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilterBar.Location = new System.Drawing.Point(8, 8);
            this.panelFilterBar.Name = "panelFilterBar";
            this.panelFilterBar.Size = new System.Drawing.Size(1018, 62);
            this.panelFilterBar.TabIndex = 0;

            // lblDateCaption
            this.lblDateCaption.AutoSize = true;
            this.lblDateCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateCaption.Location = new System.Drawing.Point(18, 20);
            this.lblDateCaption.Name = "lblDateCaption";
            this.lblDateCaption.Size = new System.Drawing.Size(172, 19);
            this.lblDateCaption.Text = "📅 Chọn ngày xem báo cáo:";

            // dtpReportDate
            this.dtpReportDate.CustomFormat = "dd/MM/yyyy";
            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpReportDate.Location = new System.Drawing.Point(205, 16);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(180, 26);

            // btnRunReport
            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(405, 14);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(155, 34);
            this.btnRunReport.Text = "📊 Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            // panelKpiContainer (3 thẻ tóm tắt KPI nền màu nổi bật)
            this.panelKpiContainer.ColumnCount = 3;
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.panelKpiContainer.Controls.Add(this.cardOrders, 0, 0);
            this.panelKpiContainer.Controls.Add(this.cardRevenue, 1, 0);
            this.panelKpiContainer.Controls.Add(this.cardBestSeller, 2, 0);
            this.panelKpiContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKpiContainer.Location = new System.Drawing.Point(8, 70);
            this.panelKpiContainer.Name = "panelKpiContainer";
            this.panelKpiContainer.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.panelKpiContainer.RowCount = 1;
            this.panelKpiContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelKpiContainer.Size = new System.Drawing.Size(1018, 152);
            this.panelKpiContainer.TabIndex = 1;

            // Card 1: Tổng số hóa đơn (lblTotalOrders)
            this.cardOrders.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.cardOrders.Controls.Add(this.lblTotalOrders);
            this.cardOrders.Controls.Add(this.lblCardOrdersTitle);
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Padding = new System.Windows.Forms.Padding(16);

            this.lblCardOrdersTitle.AutoSize = true;
            this.lblCardOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblCardOrdersTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardOrdersTitle.Name = "lblCardOrdersTitle";
            this.lblCardOrdersTitle.Text = "🧾 TỔNG SỐ HÓA ĐƠN";

            this.lblTotalOrders.AutoSize = false;
            this.lblTotalOrders.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(263, 62);
            this.lblTotalOrders.Text = "0 đơn";

            // Card 2: Tổng doanh thu (lblTotalRevenue)
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardRevenue.Controls.Add(this.lblTotalRevenue);
            this.cardRevenue.Controls.Add(this.lblCardRevenueTitle);
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Padding = new System.Windows.Forms.Padding(16);

            this.lblCardRevenueTitle.AutoSize = true;
            this.lblCardRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblCardRevenueTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardRevenueTitle.Name = "lblCardRevenueTitle";
            this.lblCardRevenueTitle.Text = "💰 TỔNG DOANH THU NGÀY";

            this.lblTotalRevenue.AutoSize = false;
            this.lblTotalRevenue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(304, 62);
            this.lblTotalRevenue.Text = "0 đ";

            // Card 3: Mặt hàng bán chạy nhất (lblBestSeller)
            this.cardBestSeller.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.cardBestSeller.Controls.Add(this.lblBestSeller);
            this.cardBestSeller.Controls.Add(this.lblCardBestSellerTitle);
            this.cardBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBestSeller.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.cardBestSeller.Name = "cardBestSeller";
            this.cardBestSeller.Padding = new System.Windows.Forms.Padding(16);

            this.lblCardBestSellerTitle.AutoSize = true;
            this.lblCardBestSellerTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardBestSellerTitle.ForeColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblCardBestSellerTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardBestSellerTitle.Name = "lblCardBestSellerTitle";
            this.lblCardBestSellerTitle.Text = "🏆 MẶT HÀNG BÁN CHẠY NHẤT";

            this.lblBestSeller.AutoSize = false;
            this.lblBestSeller.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBestSeller.ForeColor = System.Drawing.Color.White;
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Size = new System.Drawing.Size(325, 62);
            this.lblBestSeller.Text = "Chưa có giao dịch";

            // grpOrderHistory
            this.grpOrderHistory.BackColor = System.Drawing.Color.White;
            this.grpOrderHistory.Controls.Add(this.dgvReportOrders);
            this.grpOrderHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOrderHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpOrderHistory.Location = new System.Drawing.Point(8, 222);
            this.grpOrderHistory.Name = "grpOrderHistory";
            this.grpOrderHistory.Padding = new System.Windows.Forms.Padding(10);
            this.grpOrderHistory.Size = new System.Drawing.Size(1018, 410);
            this.grpOrderHistory.TabIndex = 2;
            this.grpOrderHistory.TabStop = false;
            this.grpOrderHistory.Text = "Danh sách Hóa đơn phát sinh trong ngày";

            // dgvReportOrders
            this.dgvReportOrders.AllowUserToAddRows = false;
            this.dgvReportOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvReportOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReportOrders.Location = new System.Drawing.Point(10, 25);
            this.dgvReportOrders.Name = "dgvReportOrders";
            this.dgvReportOrders.ReadOnly = true;
            this.dgvReportOrders.RowHeadersVisible = false;
            this.dgvReportOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportOrders.Size = new System.Drawing.Size(998, 375);

            // FormQuickReport
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1034, 640);
            this.Controls.Add(this.grpOrderHistory);
            this.Controls.Add(this.panelKpiContainer);
            this.Controls.Add(this.panelFilterBar);
            this.Name = "FormQuickReport";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Text = "Báo cáo Doanh thu nhanh - MiniSupermarket";
            this.Load += new System.EventHandler(this.FormQuickReport_Load);
            this.panelFilterBar.ResumeLayout(false);
            this.panelFilterBar.PerformLayout();
            this.panelKpiContainer.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardOrders.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            this.cardBestSeller.ResumeLayout(false);
            this.cardBestSeller.PerformLayout();
            this.grpOrderHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportOrders)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelFilterBar;
        private System.Windows.Forms.Label lblDateCaption;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.TableLayoutPanel panelKpiContainer;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label lblCardOrdersTitle;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblCardRevenueTitle;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel cardBestSeller;
        private System.Windows.Forms.Label lblCardBestSellerTitle;
        private System.Windows.Forms.Label lblBestSeller;
        private System.Windows.Forms.GroupBox grpOrderHistory;
        private System.Windows.Forms.DataGridView dgvReportOrders;
    }
}
