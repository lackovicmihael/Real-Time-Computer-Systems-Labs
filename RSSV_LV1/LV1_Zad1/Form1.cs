using System;
using System.IO;
using System.Windows.Forms;

namespace LV1_Zad1
{
    public partial class Form1 : Form
    {
        private System.Timers.Timer t;
        private StreamReader r;

        public Form1()
        {
            InitializeComponent();

            t = new System.Timers.Timer(1000);
            t.Elapsed += citaj;
            //change path
            string putanja = Path.Combine(Application.StartupPath, "D:\\visual-studio\\RSSV_LV1\\LV1_Zad1\\podaci.txt");
            r = new StreamReader(putanja);
        }

        private void citaj(object sender, System.Timers.ElapsedEventArgs e)
        {
            string linija = r.ReadLine();

            if (linija == null)
            {
                t.Stop();
                return;
            }

            Invoke((MethodInvoker)delegate
            {
                lbl_podaci.Text = linija;

                int broj = int.Parse(linija);
                int kriticna = 0;

                if (!int.TryParse(txt_kriticna.Text, out kriticna))
                    kriticna = 0;

                if (broj > kriticna)
                    lbl_status.Text = "PREKORAČENO!";
                else
                    lbl_status.Text = "";
            });
        }

        private void btn_start_stop_Click(object sender, EventArgs e)
        {
            if (!t.Enabled)
            {
                t.Start();
                btn_start_stop.Text = "Zaustavi";
            }
            else
            {
                t.Stop();
                btn_start_stop.Text = "Pokreni";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (r != null)
                r.Close();
        }
    }
}