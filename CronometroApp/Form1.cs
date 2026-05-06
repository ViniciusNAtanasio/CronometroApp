using System.Diagnostics;

namespace CronometroApp
{
    public partial class Form1 : Form
    {
        Stopwatch cronometro = new Stopwatch();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            cronometro.Start();
            timer1.Start();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            cronometro.Stop();
            timer1.Stop();
        }

        private void btnResetar_Click(object sender, EventArgs e)
        {
            cronometro.Reset();
            lblTempo.Text = "00:00:00";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTempo.Text = cronometro.Elapsed.ToString(@"hh\:mm\:ss");
        }
    }
}