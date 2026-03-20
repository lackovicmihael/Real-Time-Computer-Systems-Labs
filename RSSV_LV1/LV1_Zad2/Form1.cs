using System;
using System.Windows.Forms;

namespace LV1_Zad2
{
    public partial class Form1 : Form
    {
        private System.Timers.Timer t;

        public Form1()
        {
            InitializeComponent();

            t = new System.Timers.Timer(1000);
            t.Elapsed += provjeri;
        }

        private void provjeri(object sender, System.Timers.ElapsedEventArgs e)
        {
            Invoke((MethodInvoker)delegate
            {
                string trenutno = DateTime.Now.ToString("HH:mm");
                string alarm = txt_alarm.Text;

                lbl_vrijeme.Text = trenutno;

                if (trenutno == alarm)
                {
                    Console.Beep();
                }
            });
        }

        private void btn_start_Click(object sender, EventArgs e)
        {
            t.Start();
        }
    }
}