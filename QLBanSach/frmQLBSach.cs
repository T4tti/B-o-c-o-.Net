using QLBanSach;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanSach
{
    public partial class frmQLBSach : Form
    {
        public frmQLBSach()
        {
            InitializeComponent();
        }

        private void cbx1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {

        }
        private void loadDataGridView()
        {
            LINQConnection conn = new LINQConnection();
            // Lấy dữ liệu từ bảng SACH và LOAISACH
            var dsSach = conn.db.SACHes;
            var lSach = conn.db.LOAISACHes;

            // Thực hiện join giữa SACH và LOAISACH
            var query = from s in dsSach
                        join l in lSach on s.MALOAI equals l.MALOAI
                        select new
                        {
                            s.MASACH,
                            s.TENSACH,
                            l.TENLOAI,
                            s.NGAYXUATBAN,
                            s.NHAXUATBAN,
                            s.TACGIA,
                            s.GIA
                        };

            // Gán dữ liệu cho DataGridView
            dgvSach.DataSource = query.ToList();
        }

  

        private void CleadDGV()
        {
            dgvSach.ClearSelection();
        }
        private void Reset()
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox || c is DateTimePicker)
                    c.Enabled = true;
                if (c is TextBox || c is DateTimePicker)
                    c.ResetText();
            }
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Text = "Chỉnh sửa";
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void frmQLBSach_Load(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            frmLogin f = new frmLogin();
            label2.Text = f.currentUser;
            var dsSach = conn.db.SACHes;
            var lSach = conn.db.LOAISACHes;

            var query = from s in dsSach
                        join l in lSach on s.MALOAI equals l.MALOAI
                        select new
                        {
                            s.MASACH,
                            s.TENSACH,
                            l.TENLOAI,
                            s.NGAYXUATBAN,
                            s.NHAXUATBAN,
                            s.TACGIA,
                            s.GIA
                        };
            dgvSach.DataSource = query.ToList(); ;

            cbx1.Items.Add("Thể loại");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra tính hợp lệ của dữ liệu
            if (string.IsNullOrEmpty(txtMasach.Text))
            {
                MessageBox.Show("Mã sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTenSach.Text))
            {
                MessageBox.Show("Tên sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTL.Text))
            {
                MessageBox.Show("Thể loại không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtNhaXB.Text))
            {
                MessageBox.Show("Nhà xuất bản không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTacGia.Text))
            {
                MessageBox.Show("Tác giả không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtGia.Text) || !decimal.TryParse(txtGia.Text, out decimal gia))
            {
                MessageBox.Show("Giá không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tạo kết nối LINQ
                LINQConnection conn = new LINQConnection();

                // Kiểm tra mã loại sách
                var loaiSach = conn.db.LOAISACHes.FirstOrDefault(ls => ls.TENLOAI == txtTL.Text);
                if (loaiSach == null)
                {
                    MessageBox.Show("Thể loại không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng sách mới
                SACH newBook = new SACH
                {
                    MASACH = Convert.ToInt32(txtMasach.Text),
                    TENSACH = txtTenSach.Text,
                    MALOAI = loaiSach.MALOAI,
                    NGAYXUATBAN = dtpNgayXB.Value,
                    NHAXUATBAN = txtNhaXB.Text,
                    TACGIA = txtTacGia.Text,
                    GIA = Convert.ToInt32(txtGia.Text),
                };

                // Thêm sách mới vào cơ sở dữ liệu
                conn.db.SACHes.InsertOnSubmit(newBook);
                conn.db.SubmitChanges();

                // Thông báo thành công
                MessageBox.Show("Thêm sách thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa các trường nhập liệu
                txtMasach.Clear();
                txtTenSach.Clear();
                txtTL.Clear();
                txtNhaXB.Clear();
                txtTacGia.Clear();
                txtGia.Clear();
                dtpNgayXB.Value = DateTime.Now;
                txtMasach.Focus();
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            loadDataGridView();

        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
           
                // Kiểm tra tính hợp lệ của dữ liệu
                if (string.IsNullOrEmpty(txtMasach.Text))
                {
                    MessageBox.Show("Mã sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtTenSach.Text))
                {
                    MessageBox.Show("Tên sách không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtTL.Text))
                {
                    MessageBox.Show("Thể loại không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtNhaXB.Text))
                {
                    MessageBox.Show("Nhà xuất bản không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtTacGia.Text))
                {
                    MessageBox.Show("Tác giả không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtGia.Text) || !decimal.TryParse(txtGia.Text, out decimal gia))
                {
                    MessageBox.Show("Giá không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            try
            {
                // Tạo kết nối LINQ
                LINQConnection conn = new LINQConnection();

                // Tìm sách theo mã sách
                var sach = conn.db.SACHes.FirstOrDefault(s => s.MASACH == Convert.ToInt32(txtMasach.Text));
                if (sach == null)
                {
                    MessageBox.Show("Không tìm thấy sách", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra mã loại sách
                var loaiSach = conn.db.LOAISACHes.FirstOrDefault(ls => ls.TENLOAI == txtTL.Text);
                if (loaiSach == null)
                {
                    MessageBox.Show("Thể loại không tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Cập nhật thông tin sách
                sach.TENSACH = txtTenSach.Text;
                sach.MALOAI = loaiSach.MALOAI;
                sach.NGAYXUATBAN = dtpNgayXB.Value;
                sach.NHAXUATBAN = txtNhaXB.Text;
                sach.TACGIA = txtTacGia.Text;
                sach.GIA = Convert.ToInt32(txtGia.Text);

                // Lưu thay đổi vào cơ sở dữ liệu
                conn.db.SubmitChanges();

                // Thông báo thành công
                MessageBox.Show("Cập nhật sách thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa các trường nhập liệu
                txtMasach.Clear();
                txtTenSach.Clear();
                txtTL.Clear();
                txtNhaXB.Clear();
                txtTacGia.Clear();
                txtGia.Clear();
                dtpNgayXB.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            loadDataGridView();

        }
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu chỉ số hàng là hợp lệ
            if (e.RowIndex >= 0 && e.RowIndex < dgvSach.Rows.Count - 1)
            {
                // Lấy hàng hiện tại
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                // Hiển thị thông tin lên các điều khiển nhập liệu
                txtMasach.Text = row.Cells["MASACH"].Value.ToString();
                txtTenSach.Text = row.Cells["TENSACH"].Value.ToString();
                txtTL.Text = row.Cells["TENLOAI"].Value.ToString(); 
                dtpNgayXB.Value = Convert.ToDateTime(row.Cells["NGAYXUATBAN"].Value);
                txtNhaXB.Text = row.Cells["NHAXUATBAN"].Value.ToString();
                txtTacGia.Text = row.Cells["TACGIA"].Value.ToString();
                txtGia.Text = row.Cells["GIA"].Value.ToString();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn muốn xóa thông tin sách là " + txtMasach.Text + "?",
                                              "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                LINQConnection conn = new LINQConnection();
                SACH dels = conn.db.SACHes.Where(o => o.MASACH == Convert.ToInt32(txtMasach.Text)).FirstOrDefault();
                if (dels != null)
                {
                    conn.db.SACHes.DeleteOnSubmit(dels);
                    conn.db.SubmitChanges();
                    MessageBox.Show("Xóa thông tin nhân viên thành ");
                    loadDataGridView();
                    Reset();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên với MSNV là " + txtMasach.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}