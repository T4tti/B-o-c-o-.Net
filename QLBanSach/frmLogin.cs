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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        public string currentUser;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Kiểm tra nếu phím được nhấn là phím Esc
            if (keyData == Keys.Escape)
            {
                // Đóng form
                this.Close();
                return true; // Đã xử lý phím
            }

            // Gọi phương thức cơ bản để xử lý các phím khác
            return base.ProcessCmdKey(ref msg, keyData);
        }
        
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                LINQConnection conn = new LINQConnection();
                string user = txtUserName.Text;
                string pwd = txtPwd.Text;
                var account = conn.db.TAIKHOANs.FirstOrDefault(acc => acc.TENDN == user && acc.MATKHAU == pwd);
                int dem = 0;
                if (account != null)
                {
                    currentUser = user;
                    if (account.LOAITK == 0)
                    {
                        this.Hide();
                        frmAdmin adminForm = new frmAdmin();
                        adminForm.ShowDialog();
                        this.Show(); 
                    }
                    else if (account.LOAITK == 1)
                    {
                        this.Hide();
                        frmNhanVien userForm = new frmNhanVien(); 
                        userForm.ShowDialog();
                        this.Show(); 
                    }
                }
                else
                {

                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng. Hãy đăng nhập lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUserName.Clear();
                    txtPwd.Clear();
                    txtUserName.Focus();

                    dem++;
                    if (dem > 5)
                    {
                        MessageBox.Show("Hãy chọn quên mật khẩu để cài đặt mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch 
            {
                MessageBox.Show("Lỗi đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmForgotPassword f = new frmForgotPassword();
            f.ShowDialog();    
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbHIenPwd.Checked)
            {
                // Hiển thị mật khẩu
                txtPwd.PasswordChar = '\0';
            }
            else
            {
                // Ẩn mật khẩu
                txtPwd.PasswordChar = '●';
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
