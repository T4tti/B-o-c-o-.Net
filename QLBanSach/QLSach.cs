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
    public partial class frmQLSach : Form
    {
        public frmQLSach()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LINQConnection conn = new LINQConnection();
                var lSach = conn.db.LOAISACHes;

                // Kiểm tra nếu combobox1 chọn "Thể loại"
                if (cbx1.SelectedItem.ToString() == "Thể loại")
                {
                    // Truy vấn và lấy danh sách các thể loại sách
                    var query = lSach.Select(l => new { l.TENLOAI }).ToList();

                    // Gán dữ liệu cho combobox2
                    cbx2.DataSource = query;
                    cbx2.DisplayMember = "TENLOAI";

                }
            }
            catch { }
        }

        private void label2_TextAlignChanged(object sender, EventArgs e)
        {
        }

        private void QLSach_Load(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            frmLogin f = new frmLogin();
            label2.Text = f.currentUser;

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
            dgvSach.DataSource = query.ToList(); ;

            cbx1.Items.Add("Thể loại");

            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimkiem.Text;

                // Kiểm tra từ khóa không rỗng
                if (!string.IsNullOrEmpty(keyword))
                {
                    CleadDGV();
                    LINQConnection conn = new LINQConnection();
                    
                    // Tìm kiếm trong bảng SACH và kết hợp với bảng LOAISACH
                    var query = from s in conn.db.SACHes
                                join l in conn.db.LOAISACHes on s.MALOAI equals l.MALOAI
                                where s.TENSACH.Contains(keyword) ||
                                      s.TACGIA.Contains(keyword) ||
                                      s.NHAXUATBAN.Contains(keyword)
                                select new
                                {
                                    s.TENSACH,
                                    TENLOAI = l.TENLOAI,
                                    s.NGAYXUATBAN,
                                    s.NHAXUATBAN,
                                    s.TACGIA,
                                    s.GIA
                                };

                    // Gán kết quả tìm kiếm vào DataGridView
                    dgvSach.DataSource = query.ToList();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cbx2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void CleadDGV()
        {
            dgvSach.ClearSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedLoaiSach = cbx2.SelectedItem.ToString();

            // Kiểm tra giá trị không rỗng
            if (!string.IsNullOrEmpty(selectedLoaiSach))
            {
                try
                {
                    // Tạo kết nối LINQ
                    CleadDGV();
                    LINQConnection conn = new LINQConnection();

                    // Tìm kiếm trong bảng SACH và kết hợp với bảng LOAISACH
                    var query = from s in conn.db.SACHes
                                join l in conn.db.LOAISACHes on s.MALOAI equals l.MALOAI
                                where l.TENLOAI == selectedLoaiSach
                                select new
                                {
                                    s.TENSACH,
                                    TENLOAI = l.TENLOAI,
                                    s.NGAYXUATBAN,
                                    s.NHAXUATBAN,
                                    s.TACGIA,
                                    s.GIA
                                };

                    // Gán kết quả tìm kiếm vào DataGridView
                    dgvSach.DataSource = query.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn loại sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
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
                            s.TENSACH,
                            l.TENLOAI,
                            s.NGAYXUATBAN,
                            s.NHAXUATBAN,
                            s.TACGIA,
                            s.GIA
                        };

            // Gán dữ liệu cho DataGridView
            dgvSach.DataSource = query.ToList(); ;
        }

        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
