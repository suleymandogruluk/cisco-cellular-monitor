using System;
using System.Windows.Forms;

namespace CiscoCellularMonitor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text;
            string user = txtUser.Text;
            string pass = txtPass.Text;

            logBox.AppendText("Connecting...\n");

            string cellular = RouterChecker.DetectCellular(ip,user,pass);

            logBox.AppendText("Interface: " + cellular + "\n");

            bool sla = RouterChecker.CheckSLA(ip,user,pass);

            if(!sla)
            {
                logBox.AppendText("SLA timeout → resetting cellular\n");

                RouterChecker.ResetCellular(ip,user,pass,cellular);
            }
        }
    }
}
