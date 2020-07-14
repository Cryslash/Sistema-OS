using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Interface_UI
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);            
            fLogin logar = new fLogin();
            if (logar.ShowDialog() == DialogResult.OK)
            {
                Modelo_Login user = new Modelo_Login();
                Login_DAL acesso = new Login_DAL();
                user = acesso.Acesso_Login(logar.tbNome.Text);
                Application.Run(new fPrincipal(user));                
            }
        }
    }
}
