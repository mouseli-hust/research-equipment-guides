using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 六维力数据读取并显示
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int t = 0;
        public das_control d_control = new das_control();
        //创建一个负责通信的Socket
        private static Socket socketSend;
        //绑定ip和端口号
        private void btnBind_Click(object sender, EventArgs e)
        {
            socketSend = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socketSend.Bind(new IPEndPoint(IPAddress.Parse("192.168.1.100"), 49152));
        }

        private void btnRcv_Click(object sender, EventArgs e)
        {
            Thread data_coll = new Thread(d_control.p_func);
            data_coll.IsBackground = true;
            data_coll.Start();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer.Enabled = true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Enabled = false;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            this.Force_chartX.Series[0].Points.AddXY(t, d_control.listx);
            this.Force_chartY.Series[0].Points.AddXY(t, d_control.listy);
            this.Force_chartZ.Series[0].Points.AddXY(t, d_control.listz);
            this.Torque_chartX.Series[0].Points.AddXY(t, d_control.lista);
            this.Torque_chartY.Series[0].Points.AddXY(t, d_control.listb);
            this.Torque_chartZ.Series[0].Points.AddXY(t, d_control.listc);
            t++;
        }
        public class das_control
        {
            public List<int> listx = new List<int>();

            public List<int> listy = new List<int>();

            public List<int> listz = new List<int>();

            public List<int> lista = new List<int>();

            public List<int> listb = new List<int>();

            public List<int> listc = new List<int>();

            public string[] stringArray = new string[6];

            public void p_func()
            {
                EndPoint point = new IPEndPoint(IPAddress.Parse("192.168.1.1"), 49152);
                byte[] buffer = new byte[8];
                byte[] HEAD = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)0x1234));
                byte[] COMMAND = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)2));
                byte[] NUM_SAMPLE = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(1));
                HEAD.CopyTo(buffer, 0);
                COMMAND.CopyTo(buffer, 2);
                NUM_SAMPLE.CopyTo(buffer, 4);

                while (true)
                {
                    socketSend.SendTo(buffer, point);
                    Thread th = new Thread(Receive);
                    th.IsBackground = true;
                    th.Start();
                }

                void Receive()
                {
                    string[] AXES = { "Fx", "Fy", "Fz", "Tx", "Ty", "Tz" };
                    EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = new byte[1024];
                    int r = socketSend.ReceiveFrom(data, ref remoteEndPoint);
                    int rdt_sequence_temp = BitConverter.ToInt32(data, 0);
                    int ft_sequence_temp = BitConverter.ToInt32(data, 4);
                    int status_temp = BitConverter.ToInt32(data, 8);
                    int status = IPAddress.NetworkToHostOrder(status_temp);
                    int[] FTData = new int[6];
                    for (int i = 0; i < 6; i++)
                    {
                        FTData[i] = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(data, 12 + i * 4));
                        //listx.Add(FTData[0]);
                        //listy.Add(FTData[1]);
                        //listz.Add(FTData[2]);
                        //lista.Add(FTData[3]);
                        //listb.Add(FTData[4]);
                        //listc.Add(FTData[5]);
                        for(int j=0; ;j++)
                        {
                            stringArray[i] = FTData[i].ToString();
                        }
                            
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;
        }
    }
}
