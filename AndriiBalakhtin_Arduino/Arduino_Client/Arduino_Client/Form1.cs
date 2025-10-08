//By Andrii Balakhtin

using System.Net.Sockets;
using System.Text;

namespace Arduino_Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnOn_Click(object sender, EventArgs e)
        {
            Send(1);
        }

        private void BtnOff_Click(object sender, EventArgs e)
        {
            Send(0);
        }

        void Send(int val)
        {
            try
            {
                TcpClient c = new TcpClient("192.168.1.112", 5000);
                byte[] data = Encoding.ASCII.GetBytes($"Andrii Balakhtin,{val}");
                c.GetStream().Write(data, 0, data.Length);
                c.Close();
            }
            catch { MessageBox.Show("Error"); }
        }
    }
}