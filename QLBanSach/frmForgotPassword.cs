using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanSach
{
    public partial class frmForgotPassword : Form
    {
        public frmForgotPassword()
        {
            InitializeComponent();
        }

        private void frmForgotPassword_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                frmLogin f = new frmLogin();
                f.ShowDialog() ;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            string mail = txtEmail.Text;
            string newpwd = txtNewPwd.Text;
            string confirmpwd = txtPwd2.Text;
            if (newpwd != confirmpwd)
            {
                MessageBox.Show("Mật khẩu không trùng khớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Clear();
                txtNewPwd.Clear();
                txtPwd2.Clear();
                txtEmail.Focus();
            }
            var account = conn.db.TAIKHOANs.FirstOrDefault(acc => acc.EMAIL == mail);
            if (account == null)
            {
                MessageBox.Show("Email không đúng, Hãy đăng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Clear();
                txtNewPwd.Clear();
                txtPwd2.Clear();
                txtEmail.Focus();
            }
            else
            {
                account.MATKHAU = newpwd;
                conn.db.SubmitChanges();

                MessageBox.Show("Mật khẩu đã được cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
                this.Hide();
                frmLogin loginForm = new frmLogin();
                loginForm.ShowDialog();
                this.Close();
            }



        }
    }
}
