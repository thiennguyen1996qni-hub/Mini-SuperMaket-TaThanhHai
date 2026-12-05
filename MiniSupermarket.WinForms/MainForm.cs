using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            string user = string.IsNullOrEmpty(SessionManager.CurrentUsername) ? "Chưa đăng nhập" : SessionManager.CurrentUsername;
            string role = string.IsNullOrEmpty(SessionManager.CurrentRole) ? "Không xác định" : SessionManager.CurrentRole;
            lblSessionInfo.Text = $"Phiên đăng nhập: {user}  |  Quyền hiện tại: {role}";
            this.Text = $"MiniSupermarket - Bảng điều khiển chính ({role})";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            var form = new FormCategoryManagement();
            form.Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            var form = new FormCustomerManagement();
            form.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có muốn đăng xuất để đổi tài khoản không?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }
}
