using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace DelayOrderPrice
{
    public class InvokerPrice
    {

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int PostMessage(int hwnd, uint wMsg, int wParam, int lParam);


        private Thread t;
        private int wrongnum = 15;
        //private int timelimit = 10;

        private string ptname;
        private int buyAddress;
        private int sellAddress;
        private int newAddress;
        private int istest;

        private bool isequal;
        private double pricediffrence;
        private int sleeptime;


        private int buyaddr;
        private int selladdr;

        SimulateButton[] sb;

        private const int BM_CLICK = 0xF5;

        private const int WM_LBUTTONDOWN = 0x0201;

        private const int WM_LBUTTONUP = 0x0202;

        //Form2 dwform;

        /*
         * msg[0]最新价,msg[1]成功提示,msg[2]失败提示,msg[3]线程停止标记
         */

        public delegate void CallbackFunc(string msg);
        public CallbackFunc AsynCallback;


        public InvokerPrice(string ptname, int buyAddress, int sellAddress, int newAddress, SimulateButton[] sb,bool isequal, double pricediffrence,int sleeptime, int istest, CallbackFunc callback)
        {
            this.ptname = ptname;
            this.buyAddress = buyAddress;
            this.sellAddress = sellAddress;
            this.newAddress = newAddress;
            this.istest = istest;
            this.isequal = isequal;
            this.pricediffrence = pricediffrence;
            this.sleeptime = sleeptime;
            this.sb = sb;
            
            AsynCallback = callback;
        }



        public void TheadMethod()
        {
            string[] msg = { "", "", "", "","" };
            string str;

            int i = 0;

            Int64 timeold;
            Int64 timenew;


            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            Int64 time = Convert.ToInt64(ts.TotalMilliseconds);

            timeold = time;
            double oldbuyprice = 0;
            double oldsellprice = 0;
            double oldnewprice = 0;

            while (i < wrongnum)
            {

                

                try
                {
                    double buyprice = Getmem.GetMem(ptname,buyAddress);
                    double sellprice = Getmem.GetMem(ptname,sellAddress);
                    double newprice = Getmem.GetMem(ptname,newAddress);

                 
                    

                    msg[0] = buyprice + "," + sellprice + "," + newprice;


 


                    if (istest != 0) 
                    {
                        using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"logprice" + time + ".txt", true))
                        {
                            file.WriteLine("buyprice:" + buyprice + ",sellprice:" + sellprice + ",newprice:" + newprice + ",time:" + time);
                            file.Close();
                        }
                    }


                    //不勾选auto不判断
                    if (Global.isauto)
                    {
                        if (oldbuyprice != buyprice && oldsellprice != sellprice && oldnewprice == newprice)
                        {
                            if (this.isequal)
                            {
                                if (sellprice - newprice + 0.00001 >= pricediffrence && buyprice == newprice)
                                {
                                    AutoClick(true);
                                    string s = "{0:yyyy/MM/dd HH:mm:ss} buy,sellprice:{1} buyprice:{2} newprice:{3}";
                                    msg[1] = string.Format(s, DateTime.Now, sellprice, buyprice, newprice);
                                    msg[3] = "1";
                                    str = string.Join("|", msg);
                                    AsynCallback(str);
                                    Global.isauto = false;

                                    continue;
                                }

                                if (newprice - buyprice + 0.00001 >= pricediffrence && sellprice == newprice)
                                {
                                    AutoClick(false);
                                    string s = "{0:yyyy/MM/dd HH:mm:ss} sell,sellprice:{1} buyprice:{2} newprice:{3}";
                                    msg[1] = string.Format(s, DateTime.Now, sellprice, buyprice, newprice);
                                    msg[3] = "1";
                                    str = string.Join("|", msg);
                                    AsynCallback(str);
                                    Global.isauto = false;

                                    continue;
                                }


                            }
                            else 
                            {
                                if (buyprice >= newprice && sellprice - newprice + 0.00001 >= pricediffrence)
                                {
                                    AutoClick(true);
                                    string s = "{0:yyyy/MM/dd HH:mm:ss} buy,sellprice:{1} buyprice:{2} newprice:{3}";
                                    msg[1] = string.Format(s, DateTime.Now, sellprice, buyprice, newprice);
                                    msg[3] = "1";
                                    str = string.Join("|", msg);
                                    AsynCallback(str);
                                    Global.isauto = false;

                                    continue;
                                }

                                if (sellprice <= newprice && newprice - buyprice + 0.00001 >= pricediffrence)
                                {
                                    AutoClick(false);
                                    string s = "{0:yyyy/MM/dd HH:mm:ss} sell,sellprice:{1} buyprice:{2} newprice:{3}";
                                    msg[1] = string.Format(s, DateTime.Now, sellprice, buyprice, newprice);
                                    msg[3] = "1";
                                    str = string.Join("|", msg);
                                    AsynCallback(str);
                                    Global.isauto = false;

                                    continue;
                                }
                            }
                            
                        }
                        
                    }

                    var tsnew = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    timenew = Convert.ToInt64(tsnew.TotalMilliseconds);

                    
                    Int64 t = timenew - timeold;

                    
                    if (t <= sleeptime) { continue; }

                    timeold = timenew;
                    oldbuyprice = buyprice;
                    oldsellprice = sellprice;
                    oldnewprice = newprice;

                    msg[4] = t.ToString();

                    msg[1] = msg[2] = msg[3] = "";
                    str = string.Join("|", msg);
                    AsynCallback(str);
                
                }
                catch (Exception ex)
                {

                    string wrongcode = ex.Message;
                    if (wrongcode == "-1")
                    {
                        i++;
                    }
                    else if (wrongcode == "-99")
                    {
                        msg[2] = "can not find the window!";
                        msg[3] = "1";
                        str = string.Join("|", msg);
                        AsynCallback(str);
                        return;
                    }
                }
            }

            msg[2] = "failed to read data!";
            msg[3] = "1";
            str = string.Join("|", msg);
            AsynCallback(str);
        }


        //private void AutoClick(bool isbuy)
        //{
        //    if (isbuy)
        //    {
        //        //PostMessage(buyaddr, BM_CLICK, 0, 0);
        //        PostMessage(buyaddr, WM_LBUTTONDOWN, 0, 0);
        //        PostMessage(buyaddr, WM_LBUTTONUP, 0, 0);


        //    }
        //    else
        //    {
        //        //PostMessage(selladdr, BM_CLICK, 0, 0);
        //        PostMessage(selladdr, WM_LBUTTONDOWN, 0, 0);
        //        PostMessage(selladdr, WM_LBUTTONUP, 0, 0);
        //    }

        //}

        private void AutoClick(bool isbuy)
        {
            if (isbuy)
            {
                foreach (SimulateButton button in sb)
                {
                    MouseHelper.SetCursorPos(button.PointX, button.PointY);
                    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //if (issecond != 0)
                    //{
                    //    Thread.Sleep(time);
                    //    MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
                    //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);                        
                    //}
                }

            }
            else
            {
                foreach (SimulateButton button in sb)
                {
                    MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
                    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //if (issecond != 0)
                    //{
                    //    Thread.Sleep(time);
                    //    MouseHelper.SetCursorPos(button.PointX, button.PointY);
                    //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //}
                }
            }

        }


        



        public void DoThread()
        {
            t = new Thread(new ThreadStart(delegate
            {
                TheadMethod();
            }));
            t.IsBackground = true;

            t.Start();
        }

        public void Stop()
        {
            t.Abort();
        }
    }
}
