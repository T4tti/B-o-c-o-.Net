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
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // Kiểm tra tính hợp lệ của dữ liệu
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                MessageBox.Show("Email không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtPwd.Text) || string.IsNullOrEmpty(txtConfPwd.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPwd.Text != txtConfPwd.Text)
            {
                MessageBox.Show("Mật khẩu và xác nhận mật khẩu không khớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác định quyền tài khoản
            int loaiTaiKhoan = rdbAdmin.Checked ? 0 : 1;

            try
            {
                // Tạo kết nối LINQ
                LINQConnection conn = new LINQConnection();

                // Kiểm tra xem tên đăng nhập đã tồn tại chưa
                var existingUser = conn.db.TAIKHOANs.FirstOrDefault(tk => tk.TENDN == txtUserName.Text);
                if (existingUser != null)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo tài khoản mới
                TAIKHOAN newUser = new TAIKHOAN
                {
                    TENDN = txtUserName.Text,
                    EMAIL = txtEmail.Text,
                    MATKHAU = txtPwd.Text,
                    LOAITK = loaiTaiKhoan
                };

                // Thêm tài khoản vào cơ sở dữ liệu
                conn.db.TAIKHOANs.InsertOnSubmit(newUser);
                conn.db.SubmitChanges();

                // Thông báo thành công
                MessageBox.Show("Đăng ký thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa các trường nhập liệu
                txtUserName.Clear();
                txtEmail.Clear();
                txtPwd.Clear();
                txtConfPwd.Clear();
                rdbAdmin.Checked = false;
                rdbNV.Checked = true;
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
