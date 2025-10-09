using System;
using System.Windows.Forms;

namespace ChatGPT
{
    public partial class Form1 : Form
    {
        bool isClose = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            sizebar.Width = 333;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (isClose)
            {
                ExpandSideBar.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sizebar.Width += 10;
            if (sizebar.Width >= 333)
            {
                ExpandSideBar.Stop();
                isClose = false;
            }
        }

        private void CloseSideBar_Click(object sender, EventArgs e)
        {
            if (!isClose)
            {
                DepandSideBar.Start();
            }
        }

        private void DepandSideBar_Tick(object sender, EventArgs e)
        {
            sizebar.Width -= 10;
            if (sizebar.Width <= 64)
            {
                DepandSideBar.Stop();
                isClose = true;
            }
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
        }
    }
}
