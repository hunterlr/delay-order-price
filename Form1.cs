using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Media;
using System.IO;
using System.Xml;
using System.Collections;
//关闭登录
using WebSocketSharp;
using System.Threading;
using Newtonsoft.Json;
//using System.Timers;

namespace DelayOrderPrice
{
    public partial class Form1 : Form
    {

        //static string ptname;
        // static int baseAddress;
        private FrmShowRect m_frmRect;

        SimulateButton[] sb;
        SimulateButton[] fsb;

        SimulateButton[] cb;

        InvokerPrice invokerPrice;
        string soundfile = "\\sound.wav";
        string cancelfile = "\\cancel.wav";

        bool autocreate = false;
        private System.Timers.Timer _timer;

        Form2 dwform;

        bool flag = false;

        int istest = 0;

        int issecond = 0;
        int time = 0;

        bool candrag = true;

        int delaytime;

        int tmpnewpriceaddr;
        string ptname;

        private IntPtr m_hWndTemp;                          //临时句柄
        private IntPtr m_hWndSelect;                        //选中的句柄
        private byte[] m_byTextBuffer;                      //GetWindowText GetClassName 需要的缓存

        bool isautocreateing = false;


        public Form1()
        {
            InitializeComponent();
            InitializeConfig();

            InitializeWS();

            BackgroundWorker bgWorker = new BackgroundWorker();
            bgWorker.DoWork += new DoWorkEventHandler(bgWorker_DoWork);
            bgWorker.RunWorkerAsync("ping");

            m_frmRect = new FrmShowRect();
            m_byTextBuffer = new byte[256];
        }


        //初始化下拉菜单
        private void InitializeConfig()
        {

            
            //test 0:没有日志，1：监控后一直记录（去重）；2：关闭自动下单后，写入数组内数据
            try 
            {
                string xmlpath = Directory.GetCurrentDirectory() + "\\config.xml";

                DataSet xmlds = new DataSet();
                xmlds.ReadXml(xmlpath);
                //comboBox1.DisplayMember = "name";
                //comboBox1.ValueMember = "value";
                //comboBox1.DataSource = xmlds.Tables["pt"];
                //comboBox1.SelectedIndex = 0;

                comboBox2.DisplayMember = "name";
                comboBox2.ValueMember = "value";
                comboBox2.DataSource = xmlds.Tables["pt"];
                comboBox2.SelectedIndex = 0;

                DataTable dt = xmlds.Tables["button"];
                int col = dt.Rows.Count;
                fsb = new SimulateButton[col];
                for (int i = 0; i < col; i++)
                {
                    SimulateButton b = new SimulateButton();
                    b.PointX = int.Parse(dt.Rows[i]["pointx"].ToString());
                    b.PointY = int.Parse(dt.Rows[i]["pointy"].ToString());
                    b.Distance = int.Parse(dt.Rows[i]["distance"].ToString());
                    fsb[i] = b;
                }

                DataTable test = xmlds.Tables["Test"];
                istest = test == null?0:int.Parse(test.Rows[0]["test"].ToString());

                
                DataTable app = xmlds.Tables["App"];
                if (app != null)
                {
                    issecond = int.Parse(app.Rows[0]["second"].ToString());
                    time = int.Parse(app.Rows[0]["time"].ToString());
                }

                //DataTable delay = xmlds.Tables["Delay"];
                //if (delay != null)
                //{
                //    Global.delaytime = int.Parse(delay.Rows[0]["delaytime"].ToString());
                //}

                DataTable cbuttont = xmlds.Tables["cbutton"];
                int count = cbuttont.Rows.Count;
                cb = new SimulateButton[count];
                for (int i = 0; i < count; i++)
                {
                    SimulateButton b = new SimulateButton();
                    b.PointX = int.Parse(cbuttont.Rows[i]["pointx"].ToString());
                    b.PointY = int.Parse(cbuttont.Rows[i]["pointy"].ToString());
                    b.Delaytime = int.Parse(cbuttont.Rows[i]["delaytime"].ToString());
                    cb[i] = b;
                }
                sb = fsb;

                dwform = new Form2(sb,cb);

            }
            catch(Exception ex)
            {
                MessageBox.Show("can not find config file!");
                Application.Exit();
            }
            

        }


        private void InitializeWS()
        {
            //重复登录
            //Global.ws.Send("{\"type\":\"loginuid\",\"uid\":\"" + Global.uid + "\"}");

            //关闭登录
            #if SOCKET
                        Global.ws.OnMessage += (sender, e) =>
                        {
                            //e.Data
                            WSRequest wsr = JsonConvert.DeserializeObject<WSRequest>(e.Data);
                            switch (wsr.action)
                            {
                                case "exit":
                                    Global.isclose = true;
                                    MessageBox.Show(wsr.msg);
                                    System.Environment.Exit(0);
                                    break;
                                default:
                                    break;
                            }
                            //MessageBox.Show(e.Data);
                        };
            #endif
        }


        public void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            //关闭登录
#if SOCKET
            while (true)
            {
                if (Global.uid == "" || Global.ws == null)
                {
                    MessageBox.Show("error");
                    System.Environment.Exit(0);
                }
                Global.ws.Send("{\"type\":\"ping\"}");
                Console.WriteLine("ping");
                Thread.Sleep(10000);
            }
#endif
            
        }


        //msg 0 显示价格，1成功标识，2成功后弹框，3,4时间
        public void UpdateTxtMethod(string str)
        {
            string[] msg = str.Split('|');
         
           
            string[] prices = msg[0].Split(',');
            buypricelb.Text = prices[0];
            sellpricelb.Text = prices[1];
            newpricelb2.Text = prices[2];
            
            timelb.Text = msg[4];
            if (msg[1] != "")
            {
                SoundPlay(this.soundfile);
                resulttb.SelectionStart = resulttb.Text.Length;
                resulttb.AppendText(msg[1] + "\r\n");
                resulttb.ScrollToCaret();
               

                //关闭登陆
#if SOCKET
                string pmsg = "{\"type\":\"orderref\",\"uid\":\"" + Global.uid + "\",\"orderstring\":\"" + msg[1] + "\"}";
                Global.ws.Send(pmsg);
#endif

                if (Global.autocancel) {
                    if (checkBox3.Checked)
                    {
                        isautocreateing = true;
                    }
                    //点击取消
                    BackgroundWorker bgWorker = new BackgroundWorker();
                    bgWorker.DoWork += new DoWorkEventHandler(bgWorker_AutoCancel);
                    bgWorker.RunWorkerAsync(prices[2]);
                   
                }
                

                //string url = Global.url + "postmsg";
                //string postdata = "name=" + Global.uid + "&orderstring=" + msg[1];
                //string request = Httppost.request(url, postdata);

            }

            if (msg[2] != "")
            {
                MessageBox.Show(msg[2]);
                checkBox1.Checked = false;
            }

            if (msg[3] != "")
            {
                checkBox2.Checked = false;
            }


        }

        //自动取消逻辑
        public void bgWorker_AutoCancel(object sender, DoWorkEventArgs e)
        {
            double oldnewprice =  Convert.ToDouble(e.Argument);
            while (Global.autocancel)
            {
                int scantime = int.Parse(sleeptimetb.Text);
                Thread.Sleep(scantime);
                double newprice = Getmem.GetMem(this.ptname, tmpnewpriceaddr);
                bool playflag = true;
                if (oldnewprice != newprice)
                {
                    if (cb != null)
                    {
                        foreach (SimulateButton b in cb)
                        {
                            Thread.Sleep(b.Delaytime);
                            MouseHelper.SetCursorPos(b.PointX, b.PointY);
                            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_RIGHTDOWN | MouseHelper.MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
                            Thread.Sleep(200);
                            MouseHelper.SetCursorPos(b.PointX + 5, b.PointY + 35);
                            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                            Thread.Sleep(200);
                            KeyboardSimulator.SimulateEnter();
                            if (playflag) { 
                                SoundPlay(this.cancelfile);
                            }
                            playflag = false;
                        }
                    }
                    if (checkBox3.Checked == true)
                    {
                        _timer = new System.Timers.Timer(delaytime * 1000); // 10000毫秒=10秒
                        _timer.Elapsed += OnTimedEvent;
                        _timer.AutoReset = false; // 设置为false，触发一次之后停止
                        _timer.Enabled = true; // 启动计时器
                    }
                    isautocreateing = false;
                    return;
                }
            
            }
            isautocreateing = false;

        }



        public void AsynUpdateTxtMethod(string msg)
        {
            if (this.InvokeRequired)
            {
              
                this.BeginInvoke(new InvokerPrice.CallbackFunc(UpdateTxtMethod), msg);
                

            }
            else
            {
                UpdateTxtMethod(msg);
            }
        }


        private void clearbtn_Click(object sender, EventArgs e)
        {
            resulttb.Text = "";
        }

        private void shbtn_Click(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void Tabttb()
        {
            if (flag)
            {
                flag = !flag;
                shbtn.Text = "show";
                dwform.Hide();

                
            }
            else
            {
                flag = !flag;
                shbtn.Text = "hide";
                dwform.Show();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void SoundPlay(string soundfile)
        {
            string soundfileall = Directory.GetCurrentDirectory() + soundfile;
            if (File.Exists(soundfileall))
            {
                SoundPlayer player = new SoundPlayer();
                player.SoundLocation = soundfileall;
                player.Play();
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
            if (((CheckBox)sender).Checked == true)
            {
                differencetb.Enabled = false;
                pdcb2.Enabled = false;
                comboBox2.Enabled = false;
                checkBox2.Enabled = true;
                sleeptimetb.Enabled = false;
                candrag = false;

                try
                {
                    string ptname = comboBox2.SelectedValue.ToString();
                    int buyAddress = Convert.ToInt32(buytb.Text, 16);
                    int sellAddress = Convert.ToInt32(selltb.Text, 16);
                    int newAddress = Convert.ToInt32(newtb.Text, 16);
                    tmpnewpriceaddr = newAddress;
                    this.ptname = ptname;
                    bool isequal = pdcb2.Checked;
                    double pricediffrence = Convert.ToDouble(differencetb.Text);
                    int buyaddr = 0;
                    int selladdr = 0;
                    if (!IsMouseCB.Checked) {
                        buyaddr = Convert.ToInt32(buyaddrtb.Text, 16);
                        selladdr = Convert.ToInt32(selladdrtb.Text, 16);
                    }
 
                    int sleeptime = Convert.ToInt32(sleeptimetb.Text);

                    invokerPrice = new InvokerPrice(ptname, buyAddress, sellAddress, newAddress, this.sb, isequal, pricediffrence, sleeptime, istest, AsynUpdateTxtMethod);
                    invokerPrice.DoThread();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("please refill these configurations");
                    ((CheckBox)sender).Checked = false;
                }
            }
            else 
            {
                differencetb.Enabled = true;

                pdcb2.Enabled = true;
                comboBox2.Enabled = true;
                checkBox2.Checked = false;
                checkBox2.Enabled = false;
                sleeptimetb.Enabled = true;
                candrag = true;

                if (invokerPrice != null)
                {
                    invokerPrice.Stop();

                }
            }
            
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Global.isauto = ((CheckBox)sender).Checked;
            if (!((CheckBox)sender).Checked)
            {
                if (!isautocreateing) {
                    checkBox3.Checked = false;
                }
                Global.flag = true;

            }
            else
            {
                string urlext = "postimage";
                string postdata = "imagetype=clickauto&uid=" + Global.uid + "&image=" + GetScreen.getScreen();
                BackgroundPost bgPost = new BackgroundPost(urlext, postdata);
                bgPost.DoPost();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void autocancelcb_CheckedChanged(object sender, EventArgs e)
        {
            Global.autocancel = autocancelcb.Checked;
            if (!((CheckBox)sender).Checked) {
                checkBox3.Checked = false;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag) {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
           
        }



        private void buypb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag) { 
                m_frmRect.Show();
                timer1.Enabled = true;
            }
            
        }

        private void buypb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag) {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buyaddrtb.Text = m_hWndTemp.ToString("X8");
            }
            
        }

        private void sellpb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void sellpb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.selladdrtb.Text = m_hWndTemp.ToString("X8");
            }
            
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            Win32API.POINT pt = new Win32API.POINT();
            pt.X = MousePosition.X;
            pt.Y = MousePosition.Y;
            IntPtr hWnd = Win32API.WindowFromPoint(pt);
            if (hWnd == m_hWndTemp) return;
            Console.WriteLine(hWnd + "\t" + MousePosition.ToString());
            m_hWndTemp = hWnd;
            WindowInfo wi = this.GetWindowInfo(hWnd);
            //ucWindowInfo1.SetShow(wi, true);
            m_frmRect.AnimateSelect(wi.WndInfo.rcWindow.ToRectangle());
        }

        private WindowInfo GetWindowInfo(IntPtr hWnd)
        {
            WindowInfo windowInfo = new WindowInfo(hWnd);
            Win32API.WINDOWINFO wi = new Win32API.WINDOWINFO();
            Win32API.GetWindowInfo(hWnd, ref wi);
            //GetWindowInfo返回的ExStyle貌似有些问题
            wi.dwExStyle = (uint)Win32API.GetWindowLong(hWnd, Win32API.GWL_EXSTYLE);
            int len = Win32API.GetClassName(hWnd, m_byTextBuffer, m_byTextBuffer.Length);
            windowInfo.ClassName = Encoding.Default.GetString(m_byTextBuffer, 0, len);
            len = Win32API.GetWindowText(hWnd, m_byTextBuffer, m_byTextBuffer.Length);
            windowInfo.WindowText = Encoding.Default.GetString(m_byTextBuffer, 0, len);
            windowInfo.WndInfo = wi;
            return windowInfo;
        }


        private void IsMouseCB_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == false)
            {
                sb = null;
                dwform.repaint(sb,cb);
                ButtonBox.Show();
            }
            else
            {
                sb = fsb;
                dwform.repaint(sb,cb);
                ButtonBox.Hide();
            }
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }



        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    // 更新Form上的控件
                    checkBox2.Checked = true;

                }));
            }
            else
            {
                // 更新Form上的控件
                checkBox2.Checked = true;

            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == true) {
                //this.autocreate = false;
                try
                {
                    delaytime = Convert.ToInt32(timetb.Text);
                    timetb.Enabled = false;
                }
                catch {
                    MessageBox.Show("please refill these configurations");
                    ((CheckBox)sender).Checked = false;
                }
            }
            else
            {
                timetb.Enabled = true;
                if (_timer != null) {
                    _timer.Stop();
                    _timer.Dispose();
                }
                
            }
        }

        private void nppb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void nppb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.newtb.Text = m_hWndTemp.ToString("X8");
            }
        }

        private void sppb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void sppb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.selltb.Text = m_hWndTemp.ToString("X8");
            }
        }

        private void bppb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void bppb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buytb.Text = m_hWndTemp.ToString("X8");
            }
        }
    }

    class WSRequest
    {
        public string action { get; set; }
        public string status { get; set; }
        public string msg { get; set; }

    }

}
