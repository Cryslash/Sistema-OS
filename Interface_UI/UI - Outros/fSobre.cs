using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interface_UI.UI___Outros
{
    public partial class fSobre : Form
    {
        public fSobre()
        {
            InitializeComponent();
        }

        private void picWhatsapp_Click(object sender, EventArgs e)
        {
            VisitLink("whatsapp");
        }

        private void picDiscord_Click(object sender, EventArgs e)
        {
            VisitLink("discord");
        }

        private void fSobre_MouseEnter(object sender, EventArgs e)
        {
            picFacebook.Image = imgListMedias.Images[0];
            picInstagram.Image = imgListMedias.Images[1];
            picWhatsapp.Image = imgListMedias.Images[2];
            picDiscord.Image = imgListMedias.Images[3];
        }

        private void ChangeColor(Object t)
        {
            PictureBox pic = t as PictureBox;
            var name = pic.Name.Remove(0, 3);

            if (name == "Facebook")
                picFacebook.Image = imgListMedias.Images[4];
            if (name == "Instagram")
                picInstagram.Image = imgListMedias.Images[5];
            if (name == "Whatsapp")
                picWhatsapp.Image = imgListMedias.Images[6];
            if (name == "Discord")
                picDiscord.Image = imgListMedias.Images[7];
        }

        private void picFacebook_MouseEnter(object sender, EventArgs e)
        {
            ChangeColor(sender);
        }

        private void picInstagram_MouseEnter(object sender, EventArgs e)
        {
            ChangeColor(sender);
        }
        private void picWhatsapp_MouseEnter(object sender, EventArgs e)
        {
            ChangeColor(sender);
        }

        private void picDiscord_MouseEnter(object sender, EventArgs e)
        {
            ChangeColor(sender);
        }

        private void VisitLink(string media)
        {
            if (media == "whatsapp")
                System.Diagnostics.Process.Start("http://web.whatsapp.com/send?phone=5585986052592");

            if (media == "discord")
                System.Diagnostics.Process.Start("https://discord.gg/smVyFFf");
        }

        private void fSobre_Load(object sender, EventArgs e)
        {
            XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");
            Cfg_BLL cfg = new Cfg_BLL();
            Cryptography cry = new Cryptography();
            string periodo = cry.Decrypt(cfg.Ler_PeriodoDAL());

            lblVersao.Text = String.Format("Versão: {0}",Assembly.GetEntryAssembly().GetName().Version.ToString());
            lblVersao2.Text = String.Format("Versão: {0}.", Assembly.GetEntryAssembly().GetName().Version.ToString());
            lblData.Text = String.Format("Data da Atualização: {0}.", xml.Date);
            lblServer.Text = String.Format("Endereço do Servidor: {0}.", xml.Server);
            lblTipo.Text = periodo.Length == 5 ? "Tipo de ativação: Permanete." : "Tipo de ativação: Temporária.";
            lblPeriodo.Text = periodo.Length == 5 ? "O sistema está ativado até: Permanete." : String.Format("O sistema está ativo até: {0}.", periodo);
            lblHardwareID.Text = String.Format("HardwareID da Maquina Primária: \n{0}", cfg.Ler_HardwareIDDAL());
        }
    }
}
