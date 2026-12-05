using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace DelayOrderPrice
{
    

    class Getmem
    {

        //得到窗体句柄的函数,FindWindow函数用来返回符合指定的类名( ClassName )和窗口名( WindowTitle )的窗口句柄
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(
        string lpClassName, // pointer to class name
        string lpWindowName // pointer to window name
        );


        [DllImport("User32.dll", CharSet = CharSet.Auto)]
        public static extern int GetWindowThreadProcessId(IntPtr hwnd, out int ID);


        //从指定内存中读取字节集数据
        [DllImportAttribute("kernel32.dll", EntryPoint = "ReadProcessMemory")]

        public static extern bool ReadProcessMemory(int hProcess, int lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesRead);

        //打开一个已存在的进程对象，并返回进程的句柄
        [DllImportAttribute("kernel32.dll", EntryPoint = "OpenProcess")]
        public static extern int OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);


        [DllImport("user32.dll ", CharSet = CharSet.Auto, ExactSpelling = true)]
        public static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll", EntryPoint = "GetDCEx", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern IntPtr GetDCEx(IntPtr hWnd, IntPtr hrgnClip, int flags);

        [DllImport("user32.dll")]
        public static extern uint GetLastError();

        [DllImport("user32.dll", EntryPoint = "GetWindowText")]
        public static extern int GetWindowText(int hwnd, StringBuilder lpString, int cch);
        public static double GetMem(string ptname,int address)
        {
            if (ptname.Equals("极星"))
            {
                StringBuilder s = new StringBuilder(512);
                int h = GetWindowText(address, s, s.Capacity);
                double d = Convert.ToDouble(s.ToString());
                return d;
            }

            IntPtr hwnd = FindWindow(null, ptname);
            if (hwnd != IntPtr.Zero)
            {

                const int PROCESS_ALL_ACCESS = 0x1F0FFF;
                //const int PROCESS_VM_READ = 0x0010;
                //const int PROCESS_VM_WRITE = 0x0020;
                int calcID;
                int calcProcess;

                int readByte;
                byte[] buffer1 = new byte[8];
                byte[] buffer2 = new byte[8];


                GetWindowThreadProcessId(hwnd, out calcID);
                calcProcess = OpenProcess(PROCESS_ALL_ACCESS, false, calcID);

                if (calcProcess == 0)
                {
                    Console.WriteLine(GetLastError());
                }

                //var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                //string time = Convert.ToInt64(ts.TotalMilliseconds).ToString();

                bool flag1 = ReadProcessMemory(calcProcess, address, buffer1, sizeof(double), out readByte);

                //test
                //bool flag2 = ReadProcessMemory(calcProcess, baseAddress + 8, buffer2, sizeof(double), out readByte);
                bool flag2 = true;

                if (flag1 && flag2)
                {
                    return BitConverter.ToDouble(buffer1, 0);
                }
                else
                {


                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"error.txt", true))
                    {
                        file.WriteLine(calcID + "," + calcProcess + "," + address + "," + BitConverter.ToDouble(buffer1, 0));
                        file.Close();
                    }
                    throw (new Exception("-1"));
                }
            }
            else
            {
                throw (new Exception("-99"));
            }
        }
    }
}
