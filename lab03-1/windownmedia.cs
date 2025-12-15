using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab03_1
{
    public partial class windownmedia : Form
    {
        public windownmedia()
        {
            InitializeComponent();
        }

        private void ìnormationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
                var date = DateTime.Now.ToString("dd/MM/yyyy");
                var time = DateTime.Now.ToString("hh:mm:sstt");
                this.toolStripStatusLabel1.Text = string.Format($"Hôm nay là ngày: {date} Bây giờ là {time}");
            
        }
        // Xử lý menu Open Sử dụng OpenFileDialog
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {


            // Tạo hộp thoại mở file
            OpenFileDialog openFileDialog = new OpenFileDialog();
            //Lọc hiện thị các loại file
            openFileDialog.Filter = "Video Files |*.mp4;*.avi;*.mkv;*.wmv";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Mở video với Windows Media Player
                axWindowsMediaPlayer1.URL = openFileDialog.FileName; //Lấy tên file cần mở
                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
        }   
        
    }
}
