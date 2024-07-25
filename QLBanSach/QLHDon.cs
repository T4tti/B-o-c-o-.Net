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
    public partial class frmQLHDon : Form
    {
        public frmQLHDon()
        {
            InitializeComponent();
        }

        private void QLHDon_Load(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            var hd = conn.db.HOADONs;
            var cthd = conn.db.CHITIETHOADONs;
            var query = from s in hd
                        join l in cthd on s.MAHD equals l.MAHD
                        select new
                        {
                            s.MAHD,
                            s.NGAYHD,
                            s.TENKH,
                            l.TENSACH,
                            l.SOLUONG,
                            l.TONGTIEN
                        };
            dgvHoaDon.DataSource = query.ToList();
            cbx1.Items.Add("Số lượng");
            cbx1.Items.Add("Tông tiền");
        }
        private void CleadDGV()
        {
            dgvHoaDon.ClearSelection();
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
                    var query = from s in conn.db.HOADONs
                                join l in conn.db.CHITIETHOADONs on s.MAHD equals l.MAHD
                                where s.MAHD.ToString().Contains(keyword) ||
                                       l.TENSACH.Contains(keyword) ||
                                     s.TENKH.Contains(keyword)
                                select new
                                {
                                    s.MAHD,
                                    s.NGAYHD,
                                    s.TENKH,
                                    l.TENSACH,
                                    l.SOLUONG,
                                    l.TONGTIEN
                                };

                    // Gán kết quả tìm kiếm vào DataGridView
                    dgvHoaDon.DataSource = query.ToList();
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

        private void button2_Click(object sender, EventArgs e)
        {
            LINQConnection conn = new LINQConnection();
            var hd = conn.db.HOADONs;
            var cthd = conn.db.CHITIETHOADONs;
            var query = from s in hd
                        join l in cthd on s.MAHD equals l.MAHD
                        select new
                        {
                            s.MAHD,
                            s.NGAYHD,
                            s.TENKH,
                            l.TENSACH,
                            l.SOLUONG,
                            l.TONGTIEN
                        };
            dgvHoaDon.DataSource = query.ToList();
        }

        private void cbx1_SelectedIndexChanged(object sender, EventArgs e)
        {
       
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void cbx1_SelectedIndexChanged_1(object sender, EventArgs e)
        {


        }
    }
 
}
