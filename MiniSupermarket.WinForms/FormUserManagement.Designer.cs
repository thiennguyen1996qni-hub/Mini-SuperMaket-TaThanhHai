namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            this.grpUserForm = new System.Windows.Forms.GroupBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnToggleLock = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.grpUserForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            // grpUserForm
            this.grpUserForm.BackColor = System.Drawing.Color.White;
            this.grpUserForm.Controls.Add(this.btnReload);
            this.grpUserForm.Controls.Add(this.btnToggleLock);
            this.grpUserForm.Controls.Add(this.btnResetPassword);
            this.grpUserForm.Controls.Add(this.btnAddUser);
            this.grpUserForm.Controls.Add(this.cboRole);
            this.grpUserForm.Controls.Add(this.lblRole);
            this.grpUserForm.Controls.Add(this.txtPassword);
            this.grpUserForm.Controls.Add(this.lblPassword);
            this.grpUserForm.Controls.Add(this.txtFullName);
            this.grpUserForm.Controls.Add(this.lblFullName);
            this.grpUserForm.Controls.Add(this.txtUsername);
            this.grpUserForm.Controls.Add(this.lblUsername);
            this.grpUserForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpUserForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpUserForm.Location = new System.Drawing.Point(8, 8);
            this.grpUserForm.Name = "grpUserForm";
            this.grpUserForm.Size = new System.Drawing.Size(1018, 165);
            this.grpUserForm.TabIndex = 0;
            this.grpUserForm.TabStop = false;
            this.grpUserForm.Text = "Thông tin Tài khoản Nhân viên & Phân quyền Vai trò (Admin / Cashier / Warehouse)";

            // lblUsername & txtUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUsername.Location = new System.Drawing.Point(20, 35);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(105, 17);
            this.lblUsername.Text = "Tên đăng nhập:";

            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(132, 32);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "VD: cashier07";
            this.txtUsername.Size = new System.Drawing.Size(210, 24);

            // lblFullName & txtFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFullName.Location = new System.Drawing.Point(366, 35);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(120, 17);
            this.lblFullName.Text = "Họ tên nhân viên:";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(492, 32);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Nhập họ và tên...";
            this.txtFullName.Size = new System.Drawing.Size(250, 24);

            // lblRole & cboRole
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRole.Location = new System.Drawing.Point(766, 35);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(58, 17);
            this.lblRole.Text = "Vai trò:";

            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Location = new System.Drawing.Point(828, 31);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(165, 25);

            // lblPassword & txtPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassword.Location = new System.Drawing.Point(20, 74);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(100, 17);
            this.lblPassword.Text = "Mật khẩu mới:";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(132, 71);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Nhập mật khẩu (mặc định reset: 123456)";
            this.txtPassword.Size = new System.Drawing.Size(280, 24);

            // Các nút thao tác
            this.btnAddUser.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(132, 114);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(185, 36);
            this.btnAddUser.Text = "➕ Tạo Tài Khoản Mới";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.btnResetPassword.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPassword.FlatAppearance.BorderSize = 0;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(335, 114);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(195, 36);
            this.btnResetPassword.Text = "🔑 Đặt Lại Mật Khẩu";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            this.btnToggleLock.BackColor = System.Drawing.Color.Crimson;
            this.btnToggleLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleLock.FlatAppearance.BorderSize = 0;
            this.btnToggleLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleLock.ForeColor = System.Drawing.Color.White;
            this.btnToggleLock.Location = new System.Drawing.Point(548, 114);
            this.btnToggleLock.Name = "btnToggleLock";
            this.btnToggleLock.Size = new System.Drawing.Size(220, 36);
            this.btnToggleLock.Text = "🔒 Khóa / Mở Khóa TK";
            this.btnToggleLock.UseVisualStyleBackColor = false;
            this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);

            this.btnReload.BackColor = System.Drawing.Color.SlateGray;
            this.btnReload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReload.FlatAppearance.BorderSize = 0;
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.ForeColor = System.Drawing.Color.White;
            this.btnReload.Location = new System.Drawing.Point(786, 114);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(140, 36);
            this.btnReload.Text = "🔄 Tải lại DS";
            this.btnReload.UseVisualStyleBackColor = false;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Location = new System.Drawing.Point(8, 173);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(1018, 459);
            this.dgvUsers.TabIndex = 1;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);

            // FormUserManagement
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1034, 640);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.grpUserForm);
            this.Name = "FormUserManagement";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Text = "Quản trị Tài khoản & Phân quyền";
            this.Load += new System.EventHandler(this.FormUserManagement_Load);
            this.grpUserForm.ResumeLayout(false);
            this.grpUserForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpUserForm;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnToggleLock;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.DataGridView dgvUsers;
    }
}
