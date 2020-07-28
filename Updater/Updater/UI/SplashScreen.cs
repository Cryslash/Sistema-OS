using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;



namespace Updater.UI
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {            
            lbVersão.Text = "Versão: " + Assembly.GetEntryAssembly().GetName().Version.ToString();
            timer1.Start();
            timer1.Interval = 60000;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms.OfType<SplashScreen>())
            {

                f.Dispose();
                f.Close();
            }
        }
    }
}
