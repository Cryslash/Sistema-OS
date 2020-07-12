using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interface_UI
{
    public partial class fAjuda : Form
    {
        public fAjuda()
        {
            InitializeComponent();            
        }
        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void fAjuda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
