using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN
{
    public partial class prm : Form
    {
        public prm()
        {
            InitializeComponent();
        }

        private void prm_Load(object sender, EventArgs e)
        {
            listBoxSanPham.Items.Add("Doraemon");
            listBoxSanPham.Items.Add("Kinh Van Hoa");
            listBoxSanPham.Items.Add("Harry Potter");
            comboThanhToan.Items.Add("ATM");
            comboThanhToan.Items.Add("Tiền mặt");
            comboThanhToan.Items.Add("Ví điện tử");
            comboThanhToan.SelectedIndex = 0;
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            string khachHang = txtKhachHang.Text;
            string dienThoai = txtDienThoai.Text;
            List<string> sanPhamChon = new List<string>();
            foreach (var item in listBoxSanPham.SelectedItems)
            {
                sanPhamChon.Add(item.ToString());
            }
            string thanhToan = comboThanhToan.SelectedItem?.ToString() ?? "Chưa chọn";
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Khách hàng: " + khachHang);
            sb.AppendLine("Điện thoại: " + dienThoai);
            sb.AppendLine("Sản phẩm đặt mua:");
            foreach (string sp in sanPhamChon)
            {
                sb.AppendLine("- " + sp);
            }
            sb.AppendLine("Cách thanh toán: " + thanhToan);
            lblDonHang.Text = sb.ToString();
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đặt hàng không?",
                "Xác nhận đơn hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show(" Chúc mừng! Đặt hàng thành công!", "Thông báo");
            }
            else
            {
                txtKhachHang.Clear();
                txtDienThoai.Clear();
                listBoxSanPham.ClearSelected();
                comboThanhToan.SelectedIndex = 0;
                lblDonHang.Text = "";
            }
        }
    }
}
