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
    }
}
