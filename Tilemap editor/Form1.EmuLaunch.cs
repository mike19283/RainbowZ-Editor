using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    partial class Form1
    {
        //string bizhawk = "SNES - test";
        string bizhawk = "null";

        #region DLLs
        // Import the necessary functions from the Windows API
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool IsWindowVisible(IntPtr hWnd);

        // Import the SendMessage function
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        // Import the SetWindowPos function
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        // Import the ShowWindow function
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        #endregion

        // Define constants for messages and parameters
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MOVE = 0xF010;
        private const int HTCAPTION = 0x0002;
        // Define constants
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;
        // Define constants for different window states
        private const int SW_SHOWNORMAL = 1;
        private const int SW_SHOWMINIMIZED = 2;
        private const int SW_SHOWMAXIMIZED = 3;

        // Define the RECT structure
        struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        IntPtr hWnd;
        Process emuLaunch;


        public static void MinimizeWindow(IntPtr windowHandle)
        {
            // Call ShowWindow with SW_SHOWMINIMIZED to minimize the window
            ShowWindow(windowHandle, SW_SHOWMINIMIZED);
        }

        public static void MaximizeWindow(IntPtr windowHandle)
        {
            // Call ShowWindow with SW_SHOWMAXIMIZED to maximize the window
            ShowWindow(windowHandle, SW_SHOWMAXIMIZED);
        }

        public static void RestoreWindow(IntPtr windowHandle)
        {
            // Call ShowWindow with SW_SHOWNORMAL to restore the window to its normal state
            ShowWindow(windowHandle, SW_SHOWNORMAL);
        }
        public static void MoveWindow(IntPtr windowHandle, int x, int y)
        {
            // Call SetWindowPos to change the window position
            SetWindowPos(windowHandle, IntPtr.Zero, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER);
        }

        // Method to undock a window by simulating a move operation
        public static void UndockWindow(IntPtr windowHandle)
        {
            // Send a message to the window to initiate a move operation
            SendMessage(windowHandle, WM_SYSCOMMAND, (IntPtr)SC_MOVE, IntPtr.Zero);
        }
        private void launchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //rom.AntiPiracySkip();
            if (saveBackupToolStripMenuItem.Checked)
                rom.WriteBackupOnLaunch();
            Global.DrawScreen = true;
            if (IsWindowOpenhWnd(bizhawk) == this.Handle)
                emuLaunch = null;

            Level_select_Click(0, new EventArgs());
            //rom.LaunchEmu();

            try
            {
                rom.SaveBackup((int)sender);
                LaunchGood();
                //LaunchBad();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



            Global.DrawScreen = true;
            DrawScreen();
        }

        private void LaunchGood()
        {
            if (emuLaunch == null)
            {
                emuLaunch = Process.Start(ROM.emuPath, ROM.testRomPath);
                Thread.Sleep(5000);
                hWnd = GetForegroundWindow();
                //MaximizeWindow(hWnd);
                SetForegroundWindow(hWnd);
            }
            else
            {
                SearchOpenEmu();
                //UndockWindow(hWnd);
                RestoreWindow(hWnd);
                //MoveWindow(hWnd, 0, 0);
                MaximizeWindow(hWnd);
                SetForegroundWindow(hWnd);
            }
        }
        private void LaunchBad()
        {
            System.Diagnostics.Process.Start(ROM.emuPath, ROM.testRomPath);
        }

        static bool IsWindowOpen(string targetWindowTitle)
        {
            bool isWindowOpen = false;
            EnumWindows((hWnd, lParam) =>
            {
                if (IsWindowVisible(hWnd))
                {
                    StringBuilder windowText = new StringBuilder(256);
                    GetWindowText(hWnd, windowText, windowText.Capacity);
                    if (windowText.ToString().Contains(targetWindowTitle) && !windowText.ToString().Contains("Emul"))
                    {
                        isWindowOpen = true;
                        return false; // Stop enumeration
                    }
                }
                return true; // Continue enumeration
            }, IntPtr.Zero);

            return isWindowOpen;
        }
        IntPtr IsWindowOpenhWnd(string targetWindowTitle)
        {
            IntPtr hWndEmu = this.Handle;
            EnumWindows((hWnd, lParam) =>
            {
                if (IsWindowVisible(hWnd))
                {
                    StringBuilder windowText = new StringBuilder(256);
                    GetWindowText(hWnd, windowText, windowText.Capacity);
                    if (windowText.ToString().Contains(targetWindowTitle))
                    {
                        hWndEmu = hWnd;
                        return false; // Stop enumeration
                    }
                }
                return true; // Continue enumeration
            }, IntPtr.Zero);

            return hWndEmu; 
        }
        private void SearchOpenEmu()
        {
            var temp = IsWindowOpenhWnd(bizhawk);
            if (temp == this.Handle)
            {
                emuLaunch = null;
            }
            else
            {
                emuLaunch = new Process();
                hWnd = temp; 

            }
        }
        private void emuNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string str = Prompt.ShowDialog("Enter in string", "Quick launch", bizhawk);
            if (str != "")
            {
                bizhawk = str;
                sd.Write("Emu", "exe", bizhawk);
                sd.SaveRbs();
            }
        }


    }
}
