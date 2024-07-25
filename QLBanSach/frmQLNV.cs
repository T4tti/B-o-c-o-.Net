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
    public partial class frmQLNV : Form
    {
        public frmQLNV()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void loadDataGridView()
        {
            LINQConnection conn = new LINQConnection();
            var query = from nv in conn.db.NHANVIENs
                        select new { nv.ID, nv.HOTEN, nv.EMAIL, nv.NGAYSINH, nv.NGAYVAOLAM, nv.GIOITINH, nv.SĐT, nv.CCCD, nv.DIACHI };

            dgvNhanvien.DataSource = query.ToList();
        }


        private void frmQLNV_Load(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            frmLogin f = new frmLogin();
            lbName.Text = f.currentUser;
            var query = from nv in conn.db.NHANVIENs
                        select new { nv.ID, nv.HOTEN, nv.EMAIL, nv.NGAYSINH, nv.NGAYVAOLAM, nv.GIOITINH, nv.SĐT, nv.CCCD, nv.DIACHI };

            dgvNhanvien.DataSource = query.ToList();

        }
        private void Reset()
        {
            foreach(Control c in this.Controls)
            {
                if (c is TextBox || c is DateTimePicker)
                    c.Enabled = true;
                if(c is TextBox || c is DateTimePicker)
                    c.ResetText();
            }
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Text = "Chỉnh sửa";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                LINQConnection conn = new LINQConnection();
                NHANVIEN old = conn.db.NHANVIENs.Where(o => o.ID == Convert.ToInt32(txtID.Text)).FirstOrDefault();
                if (old != null)
                {
                    NHANVIEN nv = new NHANVIEN();
                    nv.HOTEN = txthoten.Text;
                    nv.EMAIL = txtemail.Text;
                    nv.NGAYSINH = dtpngaysinh.Value;
                    nv.NGAYVAOLAM = dtpngayvaolam.Value;
                    nv.GIOITINH = txtgioitinh.Text;
                    nv.SĐT = txtsdt.Text;
                    nv.CCCD = txtcccd.Text;
                    nv.DIACHI = txtdiachi.Text;
                    conn.db.NHANVIENs.InsertOnSubmit(nv);
                    conn.db.SubmitChanges();
                    MessageBox.Show("Thêm thông tin nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadDataGridView();
                    Reset();
                }
                else
                {
                    MessageBox.Show("Mã số nhân viên đã có", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Không thê thêm thông tin nhân viên", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtsdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtcccd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimkiem.Text;

            // Kiểm tra từ khóa không rỗng
            if (!string.IsNullOrEmpty(keyword))
            {
                try
                {
                    CleadDGV();
                    // Tạo kết nối LINQ
                    LINQConnection conn = new LINQConnection();

                    // Tìm kiếm trong bảng NHANVIEN
                    var query = from nv in conn.db.NHANVIENs
                                where nv.HOTEN.Contains(keyword) ||
                                      nv.EMAIL.Contains(keyword) ||
                                      nv.DIACHI.Contains(keyword) ||
                                      nv.SĐT.Contains(keyword) ||
                                      nv.CCCD.Contains(keyword)
                                select new
                                {
                                    nv.HOTEN,
                                    nv.EMAIL,
                                    nv.NGAYSINH,
                                    nv.NGAYVAOLAM,
                                    nv.GIOITINH,
                                    nv.SĐT,
                                    nv.CCCD,
                                    nv.DIACHI
                                };

                    // Gán kết quả tìm kiếm vào DataGridView
                    dgvNhanvien.DataSource = query;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void CleadDGV()
        {
            dgvNhanvien.ClearSelection();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            loadDataGridView();
        }

        private void dgvNhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu không phải là tiêu đề cột và hàng không phải là hàng mới
            if (e.RowIndex >= 0 && e.RowIndex < dgvNhanvien.Rows.Count - 1)
            {
                // Lấy hàng được chọn
                DataGridViewRow row = dgvNhanvien.Rows[e.RowIndex];

                // Gán giá trị của các ô vào các TextBox tương ứng
                txthoten.Text = row.Cells["HOTEN"].Value.ToString();
                txtemail.Text = row.Cells["EMAIL"].Value.ToString();
                dtpngaysinh.Value = Convert.ToDateTime(row.Cells["NGAYSINH"].Value); 
                dtpngayvaolam.Value = Convert.ToDateTime(row.Cells["NGAYVAOLAM"].Value);
                txtgioitinh.Text = row.Cells["GIOITINH"].Value.ToString();
                txtsdt.Text = row.Cells["SĐT"].Value.ToString();
                txtcccd.Text = row.Cells["CCCD"].Value.ToString();
                txtdiachi.Text = row.Cells["DIACHI"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(btnSua.Text =="Chỉnh sửa")
            {
                foreach (Control c in Controls)
                    if (c is TextBox || c is DateTimePicker)
                        c.Enabled = true;
                btnXoa.Enabled = false;
                btnSua.Text = "Lưu";
            }
            else if(btnSua.Text == "Lưu")
            {
                LINQConnection conn = new LINQConnection();
                NHANVIEN nv = conn.db.NHANVIENs.Where(o => o.ID == Convert.ToInt32(txtID.Text)).FirstOrDefault();
                if (nv != null)
                {
                    nv.HOTEN = txthoten.Text;
                    nv.EMAIL = txtemail.Text;
                    nv.NGAYSINH = dtpngaysinh.Value;
                    nv.NGAYVAOLAM = dtpngayvaolam.Value;
                    nv.GIOITINH = txtgioitinh.Text;
                    nv.SĐT = txtsdt.Text;
                    nv.CCCD = txtcccd.Text;
                    nv.DIACHI = txtdiachi.Text;
                    conn.db.SubmitChanges();
                    MessageBox.Show("Chỉnh sửa thông tin thành công","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    loadDataGridView();
                    Reset();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên với MSNV là "+txtID.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn muốn xóa thông tin nhân viên với MSNV là " + txtID.Text + "?",
                                          "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                LINQConnection conn = new LINQConnection();
                NHANVIEN delnv = conn.db.NHANVIENs.Where(o => o.ID == Convert.ToInt32(txtID.Text)).FirstOrDefault();
                if (delnv != null)
                {
                    conn.db.NHANVIENs.DeleteOnSubmit(delnv);
                    conn.db.SubmitChanges();
                    MessageBox.Show("Xóa thông tin nhân viên thành ");
                    loadDataGridView();
                    Reset();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên với MSNV là " + txtID.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
