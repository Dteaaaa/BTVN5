using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab03_3
{
    public partial class QLSV : Form
    {
        public QLSV()
        {
            InitializeComponent();
            LoadTestData(); // Gọi dữ liệu test khi form khởi tạo
        }

        private void LoadTestData()
        {
            // Thêm dữ liệu test vào DataGridView
            AddStudentToGrid("SV001", "Nguyen Van A", "Nam", "8.5", "Công nghệ thông tin");
            AddStudentToGrid("SV002", "Tran Thi B", "Nữ", "7.2", "Ngôn ngữ Anh");
            AddStudentToGrid("SV003", "Le Van C", "Nam", "9.0", "Quản trị kinh doanh");
            AddStudentToGrid("SV004", "Pham Thi D", "Nữ", "6.8", "Công nghệ thông tin");
            AddStudentToGrid("SV005", "Hoang Van E", "Nam", "7.5", "Ngôn ngữ Anh");
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                addstudent addStudentFrm = new addstudent();
                // Gán delegate để nhận dữ liệu từ form addstudent
                addStudentFrm.OnAddStudent = new AddStudentDelegate(AddStudentToGrid);
                addStudentFrm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddStudentToGrid(string studentID, string fullName, string gender, string averageScore, string faculty)
        {
            int rowIndex = dataGridView1.Rows.Count ;
            dataGridView1.Rows.Add(rowIndex, studentID, fullName, faculty, averageScore);
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchValue = toolStripTextBox1.Text.ToLower(); // Chuẩn hóa chữ thường

            // Duyệt từng hàng của DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ qua hàng trống ở cuối

                string studentName = row.Cells[2].Value?.ToString().ToLower() ?? "";

                // Nếu tên chứa ký tự tìm kiếm thì hiển thị, ngược lại ẩn
                row.Visible = studentName.Contains(searchValue);
            }
        }
    }
}
