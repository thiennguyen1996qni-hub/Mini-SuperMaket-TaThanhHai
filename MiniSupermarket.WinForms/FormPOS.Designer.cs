namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            this.panelRight = new System.Windows.Forms.Panel();
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.lblPhoneCaption = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.btnLookupCustomer = new System.Windows.Forms.Button();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.grpPayment = new System.Windows.Forms.GroupBox();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblCashCaption = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblChangeCaption = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelBarcodeTop = new System.Windows.Forms.Panel();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.btnScanAdd = new System.Windows.Forms.Button();
            this.lblBarcodeHint = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.panelRight.SuspendLayout();
            this.grpCustomer.SuspendLayout();
            this.grpPayment.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelBarcodeTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();

            // panelRight (35% khu vực phải - Khách hàng & Thanh toán)
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.btnClearCart);
            this.panelRight.Controls.Add(this.btnCheckout);
            this.panelRight.Controls.Add(this.grpPayment);
            this.panelRight.Controls.Add(this.grpCustomer);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(674, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(14);
            this.panelRight.Size = new System.Drawing.Size(360, 640);
            this.panelRight.TabIndex = 1;

            // grpCustomer
            this.grpCustomer.Controls.Add(this.lblCustomerName);
            this.grpCustomer.Controls.Add(this.btnLookupCustomer);
            this.grpCustomer.Controls.Add(this.txtCustomerPhone);
            this.grpCustomer.Controls.Add(this.lblPhoneCaption);
            this.grpCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCustomer.Location = new System.Drawing.Point(14, 12);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Size = new System.Drawing.Size(332, 132);
            this.grpCustomer.TabIndex = 0;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Khách hàng thân thiết (Tích điểm)";

            // lblPhoneCaption
            this.lblPhoneCaption.AutoSize = true;
            this.lblPhoneCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblPhoneCaption.Location = new System.Drawing.Point(14, 28);
            this.lblPhoneCaption.Name = "lblPhoneCaption";
            this.lblPhoneCaption.Size = new System.Drawing.Size(130, 15);
            this.lblPhoneCaption.TabIndex = 0;
            this.lblPhoneCaption.Text = "Số ĐT khách hàng:";

            // txtCustomerPhone
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtCustomerPhone.Location = new System.Drawing.Point(14, 50);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            this.txtCustomerPhone.Size = new System.Drawing.Size(212, 25);
            this.txtCustomerPhone.TabIndex = 1;
            this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);

            // btnLookupCustomer
            this.btnLookupCustomer.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLookupCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLookupCustomer.FlatAppearance.BorderSize = 0;
            this.btnLookupCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLookupCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLookupCustomer.ForeColor = System.Drawing.Color.White;
            this.btnLookupCustomer.Location = new System.Drawing.Point(234, 49);
            this.btnLookupCustomer.Name = "btnLookupCustomer";
            this.btnLookupCustomer.Size = new System.Drawing.Size(84, 27);
            this.btnLookupCustomer.TabIndex = 2;
            this.btnLookupCustomer.Text = "Tra cứu";
            this.btnLookupCustomer.UseVisualStyleBackColor = false;
            this.btnLookupCustomer.Click += new System.EventHandler(this.btnLookupCustomer_Click);

            // lblCustomerName
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblCustomerName.Location = new System.Drawing.Point(14, 90);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(110, 17);
            this.lblCustomerName.TabIndex = 3;
            this.lblCustomerName.Text = "Khách vãng lai";

            // grpPayment
            this.grpPayment.Controls.Add(this.lblChange);
            this.grpPayment.Controls.Add(this.lblChangeCaption);
            this.grpPayment.Controls.Add(this.txtCashReceived);
            this.grpPayment.Controls.Add(this.lblCashCaption);
            this.grpPayment.Controls.Add(this.lblTotalAmount);
            this.grpPayment.Controls.Add(this.lblTotalCaption);
            this.grpPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPayment.Location = new System.Drawing.Point(14, 156);
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.Size = new System.Drawing.Size(332, 270);
            this.grpPayment.TabIndex = 1;
            this.grpPayment.TabStop = false;
            this.grpPayment.Text = "Thông tin Thanh toán Hóa đơn";

            // lblTotalCaption
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblTotalCaption.Location = new System.Drawing.Point(14, 32);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(160, 17);
            this.lblTotalCaption.TabIndex = 0;
            this.lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";

            // lblTotalAmount
            this.lblTotalAmount.AutoSize = false;
            this.lblTotalAmount.BackColor = System.Drawing.Color.FromArgb(236, 250, 241);
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(22, 130, 68);
            this.lblTotalAmount.Location = new System.Drawing.Point(14, 56);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(304, 52);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblCashCaption
            this.lblCashCaption.AutoSize = true;
            this.lblCashCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblCashCaption.Location = new System.Drawing.Point(14, 126);
            this.lblCashCaption.Name = "lblCashCaption";
            this.lblCashCaption.Size = new System.Drawing.Size(130, 17);
            this.lblCashCaption.TabIndex = 2;
            this.lblCashCaption.Text = "Tiền khách đưa (VNĐ):";

            // txtCashReceived
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.txtCashReceived.Location = new System.Drawing.Point(14, 150);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            this.txtCashReceived.Size = new System.Drawing.Size(304, 31);
            this.txtCashReceived.TabIndex = 3;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);

            // lblChangeCaption
            this.lblChangeCaption.AutoSize = true;
            this.lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblChangeCaption.Location = new System.Drawing.Point(14, 198);
            this.lblChangeCaption.Name = "lblChangeCaption";
            this.lblChangeCaption.Size = new System.Drawing.Size(140, 17);
            this.lblChangeCaption.TabIndex = 4;
            this.lblChangeCaption.Text = "Tiền thừa trả lại khách:";

            // lblChange
            this.lblChange.AutoSize = false;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.Black;
            this.lblChange.Location = new System.Drawing.Point(14, 222);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(304, 34);
            this.lblChange.TabIndex = 5;
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // btnCheckout
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 138, 70);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(14, 444);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(332, 52);
            this.btnCheckout.TabIndex = 2;
            this.btnCheckout.Text = "✅  THANH TOÁN HÓA ĐƠN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            // btnClearCart
            this.btnClearCart.BackColor = System.Drawing.Color.Crimson;
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(14, 508);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(332, 42);
            this.btnClearCart.TabIndex = 3;
            this.btnClearCart.Text = "🗑  HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            // panelLeft (65% khu vực trái - Quét mã vạch & Giỏ hàng)
            this.panelLeft.Controls.Add(this.dgvCart);
            this.panelLeft.Controls.Add(this.panelBarcodeTop);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(8, 8, 12, 8);
            this.panelLeft.Size = new System.Drawing.Size(674, 640);
            this.panelLeft.TabIndex = 0;

            // panelBarcodeTop
            this.panelBarcodeTop.BackColor = System.Drawing.Color.White;
            this.panelBarcodeTop.Controls.Add(this.lblBarcodeHint);
            this.panelBarcodeTop.Controls.Add(this.btnScanAdd);
            this.panelBarcodeTop.Controls.Add(this.txtBarcode);
            this.panelBarcodeTop.Controls.Add(this.lblBarcode);
            this.panelBarcodeTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarcodeTop.Location = new System.Drawing.Point(8, 8);
            this.panelBarcodeTop.Name = "panelBarcodeTop";
            this.panelBarcodeTop.Size = new System.Drawing.Size(654, 82);
            this.panelBarcodeTop.TabIndex = 0;

            // lblBarcode
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.Location = new System.Drawing.Point(14, 18);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(145, 19);
            this.lblBarcode.TabIndex = 0;
            this.lblBarcode.Text = "🔍 Quét mã Barcode:";

            // txtBarcode
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Regular);
            this.txtBarcode.Location = new System.Drawing.Point(168, 14);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PlaceholderText = "Nhập mã vạch sản phẩm rồi nhấn Enter...";
            this.txtBarcode.Size = new System.Drawing.Size(324, 28);
            this.txtBarcode.TabIndex = 1;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);

            // btnScanAdd
            this.btnScanAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnScanAdd.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnScanAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnScanAdd.FlatAppearance.BorderSize = 0;
            this.btnScanAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScanAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnScanAdd.ForeColor = System.Drawing.Color.White;
            this.btnScanAdd.Location = new System.Drawing.Point(502, 13);
            this.btnScanAdd.Name = "btnScanAdd";
            this.btnScanAdd.Size = new System.Drawing.Size(138, 30);
            this.btnScanAdd.TabIndex = 2;
            this.btnScanAdd.Text = "➕ Thêm vào giỏ";
            this.btnScanAdd.UseVisualStyleBackColor = false;
            this.btnScanAdd.Click += new System.EventHandler(this.btnScanAdd_Click);

            // lblBarcodeHint
            this.lblBarcodeHint.AutoSize = true;
            this.lblBarcodeHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblBarcodeHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblBarcodeHint.Location = new System.Drawing.Point(168, 52);
            this.lblBarcodeHint.Name = "lblBarcodeHint";
            this.lblBarcodeHint.Size = new System.Drawing.Size(445, 15);
            this.lblBarcodeHint.TabIndex = 3;
            this.lblBarcodeHint.Text = "Mã vạch mẫu: 8938501000001 (Xà lách), 8938501000005 (Dâu tây), 8938501000012 (Sữa Đà Lạt)";

            // dgvCart
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Location = new System.Drawing.Point(8, 90);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(654, 542);
            this.dgvCart.TabIndex = 1;

            // FormPOS
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1034, 640);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.KeyPreview = true;
            this.Name = "FormPOS";
            this.Text = "Quầy bán hàng POS - MiniSupermarket";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);
            this.panelRight.ResumeLayout(false);
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelBarcodeTop.ResumeLayout(false);
            this.panelBarcodeTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.Label lblPhoneCaption;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Button btnLookupCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.GroupBox grpPayment;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblCashCaption;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelBarcodeTop;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Button btnScanAdd;
        private System.Windows.Forms.Label lblBarcodeHint;
        private System.Windows.Forms.DataGridView dgvCart;
    }
}
