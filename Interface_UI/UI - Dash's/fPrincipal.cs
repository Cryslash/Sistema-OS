using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Updater.UI;
using Interface_UI.UI___Outros;

namespace Interface_UI
{
    public partial class fPrincipal : Form
    {
        fcaCliente instancia_cliente = new fcaCliente();
        //fcaCliente instancia_cliente = null;
        public fcaServico instancia_servico = new fcaServico();
        //public fcaServico instancia_servico = null;
        Home_Dash home = new Home_Dash();
        Cfg_Dash cfg = null;
        Relatorio_Dash relatorio = null;
        fSobre sobre = null;
        string Nivel;               

        public fPrincipal(Modelo_Login user)
        {            
            InitializeComponent();
            this.MouseDown += new MouseEventHandler(Form1_MouseDown);
            this.MouseMove += new MouseEventHandler(Form1_MouseMove);
            lblUser.Text = user.Nome;
            if (user.Nivel.ToString() == "A")
             user.Nivel = "administrador";
            if (user.Nivel.ToString() == "P")
             user.Nivel = "padrão";
            if (user.Nivel.ToString() == "T")
             user.Nivel = "técnico";
            lblNivel.Text = user.Nivel;
            Modelo_Dados_Empresa modelo = new Modelo_Dados_Empresa();
            Cfg_BLL cfg = new Cfg_BLL();
            modelo = cfg.Buscar_DadosDAL();
            lblNome_Empresa_1.Text = modelo.Nome;
            lblNome_Empresa_2.Text = modelo.Nome;
            Nivel = user.Nivel;
            Nivel_de_Acesso();
        }
        
        // --------- Variáveis --------- \\
        int X = 0;
        int Y = 0;

        // --------- Botões --------- \\
               
        private void btnCliente_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {                    
                    instancia_servico.Hide();
                    instancia_servico.Close();
                }
                catch { }
            }
            if (Application.OpenForms.OfType<Home_Dash>().Count() == 1)
            {                
                home.Hide();                
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {                
                relatorio.Hide();                
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {                
                cfg.Hide();
            }
            
            instancia_cliente = new fcaCliente();
            instancia_cliente.Owner = this;
            instancia_cliente.TopLevel = false;
            instancia_cliente.AutoScroll = true;            
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(instancia_cliente);
            instancia_cliente.Show();
            instancia_cliente.dtClientes.ClearSelection();
            instancia_cliente.Focus();
            Filtro_Pesquisa("cliente");
            lbMarcador.Top = btnCliente.Top;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (tbPesquisa.Visible == true ? tbPesquisa.Visible = false : tbPesquisa.Visible = true)
            { }

            if (pLeftBar.Width == 189)
            {
                lblNome_Empresa_1.Visible = false;
                lblNome_Empresa_2.Visible = true;
                while (pLeftBar.Width <= 189 && pLeftBar.Width > 46)  
                {
                    pLeftBar.Width = pLeftBar.Width - 3; // -1
                    pRightBar.Width = pRightBar.Width + 3; // +1                    
                }
            }
            else
            {
                if (pLeftBar.Width <= 46) // == 46
                {
                    lblNome_Empresa_1.Visible = true;
                    lblNome_Empresa_2.Visible = false;
                    btnInicio.Visible = false;
                    btnCliente.Visible = false;
                    btnOS.Visible = false;
                    btnRelatorio.Visible = false;
                    btnSobre.Visible = false;
                    while (pLeftBar.Width >= 44 && pLeftBar.Width < 189) // >= 46
                    {
                        pLeftBar.Width = pLeftBar.Width + 3; //+1
                        pRightBar.Width = pRightBar.Width - 3; // -1
                        if (pLeftBar.Width == 189)
                        {
                            btnInicio.Visible = true;
                            btnCliente.Visible = true;
                            btnOS.Visible = true;
                            btnRelatorio.Visible = true;
                            btnSobre.Visible = true;
                            break;
                        }
                    }
                }
            }
            Nivel_de_Acesso();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                try
                {
                    this.WindowState = FormWindowState.Maximized;
                    instancia_cliente.WindowState = FormWindowState.Maximized;
                    instancia_servico.WindowState = FormWindowState.Maximized;
                    cfg.WindowState = FormWindowState.Maximized;
                    relatorio.WindowState = FormWindowState.Maximized;
                    home.WindowState = FormWindowState.Maximized;
                }
                catch { }                
            }
            else
            {
                try
                {
                    this.WindowState = FormWindowState.Normal;
                    instancia_cliente.WindowState = FormWindowState.Normal;
                    instancia_servico.WindowState = FormWindowState.Normal;
                    cfg.WindowState = FormWindowState.Normal;
                    relatorio.WindowState = FormWindowState.Normal;
                    home.WindowState = FormWindowState.Normal;
                }
                catch { }                
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPesquisa_Click(object sender, EventArgs e)
        {
            btnMenu.PerformClick();
            tbPesquisa.Focus();
        }

        private void btnNotificacoes_Click(object sender, EventArgs e)
        {
            if (pLeftBar.Width == 189)
                btnMenu.PerformClick();
            fp.Controls.Clear();
            Notificar(not);
        }

        // --------- Notificações --------- \\

        string[][] not = new string[][] { new string[] {"",""}, new string[] { "", "" }, new string[] { "", "" }, new string[] { "", "" }};
        private void montarNot(string t, string m)
        {
            bool tTest = true;
            bool jTest = true;
            for (int i = 0; i <= not.Length-1; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    if (String.IsNullOrEmpty(not[i][j]))
                    {
                        if (jTest == true)
                        {
                            not[i][j] = j == 0 ? t : m;
                            jTest = tTest == false ? false : true;
                            tTest = false;
                        }                         
                    }
                }
            }
            Notificar(not);
        }

        //Retorna um tipo de Objeto.
        public static IList<T> GetAllControls<T>(Control control) where T : Control
        {
            var lst = new List<T>();
            foreach (Control item in control.Controls)
            {
                var ctr = item as T;
                if (ctr != null)
                    lst.Add(ctr);
                else
                    lst.AddRange(GetAllControls<T>(item));
            }
            return lst;
        }

        //Criando um FlowPanel
        FlowLayoutPanel fp = new FlowLayoutPanel();

        //Função Notificar.
        private void Notificar(string[][] not)
        {
            fp.FlowDirection = FlowDirection.TopDown;
            fp.Location = new Point(3, 227);
            fp.Size = new Size(183, 475);
            fp.BackColor = Color.FromArgb(237, 237, 237);
            
            int i = 0;
            foreach (string[] s in not)
            {                
                //Criando a caixa para a mensagem.
                Panel p = new Panel();
                p.Name = "p" + Convert.ToString(i); // s[0];
                p.BorderStyle = BorderStyle.None;
                p.Size = new Size(183, 48);
                p.Cursor = Cursors.Hand;
                //p.Location = new Point(3,227);
                p.MouseEnter += new System.EventHandler(pNotificacao_MouseEnter);
                p.MouseLeave += new System.EventHandler(pNotificacao_MouseLeave);
                p.BackColor = Color.Transparent;

                //Botão Fechar.
                Label lblClose = new Label();
                lblClose.Name = "c" + Convert.ToString(i);
                lblClose.Text = "X";
                lblClose.Font = new Font("Keep Calm Med", 8, FontStyle.Regular);
                lblClose.ForeColor = Color.Black;
                lblClose.Location = new Point(168, 5);
                lblClose.Cursor = Cursors.Hand;
                lblClose.Click += new System.EventHandler(btnFecharNotificacao_Click);                
                p.Controls.Add(lblClose);

                //Botão Expand/Collapse.
                Label lblExp = new Label();
                lblExp.Name = "e" + Convert.ToString(i);// s[0];
                lblExp.Text = "v";
                lblExp.Font = new Font("Calibri", 11, FontStyle.Regular);
                lblExp.ForeColor = Color.Black;
                lblExp.Location = new Point(169, 24);
                lblExp.Cursor = Cursors.Hand;
                lblExp.Click += new System.EventHandler(btnExpand_Click);                
                p.Controls.Add(lblExp);

                //Título
                Label lblT = new Label();
                lblT.Name = "t" + Convert.ToString(i); //s[0];
                lblT.Text = s[0];
                lblT.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
                lblT.ForeColor = Color.FromArgb(37, 55, 69);
                lblT.Location = new Point(42, 14);
                lblT.Cursor = Cursors.Hand;
                lblT.MouseEnter += new System.EventHandler(lNotificacao_MouseEnter);
                lblT.MouseLeave += new System.EventHandler(lNotificacao_MouseLeave);
                p.Controls.Add(lblT);

                //Mensagem      
                Label lblM = new Label();
                lblM.Name = "m" + Convert.ToString(i); //s[0];
                lblM.Text = s[1];
                lblM.Font = new Font("Century Gothic", 9, FontStyle.Regular);
                lblM.ForeColor = Color.FromArgb(51, 51, 51);
                lblM.AutoSize = true;
                lblM.Visible = false;
                lblM.Location = new Point(5, 38);
                lblM.Cursor = Cursors.Hand;
                lblM.MouseEnter += new System.EventHandler(lNotificacao_MouseEnter);
                lblM.MouseLeave += new System.EventHandler(lNotificacao_MouseLeave);
                p.Controls.Add(lblM);

                //Marcador
                Panel pMarquer = new Panel();                
                pMarquer.BackColor = Color.FromArgb(242, 82, 68);
                pMarquer.Size = new Size(5, 48);
                pMarquer.Cursor = Cursors.Hand;
                pMarquer.Dock = System.Windows.Forms.DockStyle.Left;
                p.Controls.Add(pMarquer);

                if (s[0] != string.Empty)
                fp.Controls.Add(p);

                i++;
            }
            pRightBar.Controls.Add(fp);
        }

        private void pNotificacao_MouseEnter(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;
            panel.BackColor = Color.White;
            string name = panel.Name.Remove(0, 1);

            var listLabels = GetAllControls<Label>(this);
            foreach (Label l in listLabels)
            {
                if (l.Name == "m" + name)
                    l.Font = new Font(l.Font, FontStyle.Underline);
            }
            //lblT.Font = new Font(lblT.Font, FontStyle.Underline | FontStyle.Bold);            
        }
        private void pNotificacao_MouseLeave(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;
            panel.BackColor = Color.Transparent;
            string name = panel.Name.Remove(0, 1);

            var listLabels = GetAllControls<Label>(this);
            foreach (Label l in listLabels)
            {
                if (l.Name == "m" + name)
                    l.Font = new Font(l.Font, FontStyle.Regular);
            }
        }
        private void lNotificacao_MouseEnter(object sender, EventArgs e)
        {
            Label label = sender as Label;
            string name = label.Name.Remove(0,1);
            
            var listLabels = GetAllControls<Label>(this);
            foreach (Label l in listLabels)
            {
                if (l.Name == "m" + name)
                    l.Font = new Font(l.Font, FontStyle.Underline);
            }

            var listPanels = GetAllControls<Panel>(fp);
            foreach (Panel p in listPanels)
            {
                if (p.Name == "p" + name)
                    p.BackColor = Color.White;
            }

        }
        private void lNotificacao_MouseLeave(object sender, EventArgs e)
        {
            Label label = sender as Label;
            string name = label.Name.Remove(0, 1);

            var listLabels = GetAllControls<Label>(this);
            foreach (Label l in listLabels)
            {
                if (l.Name == "m" + name)
                    l.Font = new Font(l.Font, FontStyle.Regular);
            }            
        }

        private void btnFecharNotificacao_Click(object sender, EventArgs e)
        {
            Label label = sender as Label;
            string name = label.Name.Remove(0, 1);

            var listPanels = GetAllControls<Panel>(fp);
            foreach (Panel p in listPanels)
            { 
            if (p.Name == "p" + name)
                   p.Visible = false;
                   if (p.Height > 48)
                   {
                       btnExpand_Click(sender, e);
                   }
            }
        }

        private void btnExpand_Click(object sender, EventArgs e)
        {
            Label exp = sender as Label;
            string name = exp.Name.Remove(0, 1);

            var listPanels = GetAllControls<Panel>(fp);
            
                if (exp.Text == "v")
                {
                  foreach (Panel p in listPanels)
                  {
                    if (p.Name == "p" + name)                    
                        p.Height = p.Height * 3;

                    exp.Text = "^";
                    exp.Top = 120;                    
                  }
                  var listLabels = GetAllControls<Label>(this);
                  foreach (Label l in listLabels)
                  {
                    if (l.Name == "m" + name)
                        l.Visible = true;
                  }
                }
                else
                {
                  foreach (Panel p in listPanels)
                  {
                    if (p.Name == "p" + name)
                        p.Height = p.Height / 3;
                    exp.Text = "v";                    
                    exp.Top = 24;
                  }
                  var listLabels = GetAllControls<Label>(this);
                  foreach (Label l in listLabels)
                  {
                    if (l.Name == "m" + name)
                        l.Visible = false;
                  }
                }             
        }
        // --------- Eventos --------- \\

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            X = this.Left - MousePosition.X;
            Y = this.Top - MousePosition.Y;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            this.Left = X + MousePosition.X;
            this.Top = Y + MousePosition.Y;
        }        

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            Form1_MouseDown(sender, e);
        }

        private void panel3_MouseMove(object sender, MouseEventArgs e)
        {
            Form1_MouseMove(sender, e);
        }

        private void btnInicio_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Início.  ctrl+f1";
        }

        private void btnCliente_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Clientes.  ctrl+f2";
        }

        private void btnOS_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Ordem de Serviço.  ctrl+f3";
        }

        private void btnRelatorio_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Métricas.  ctrl+f4";
        }

        private void btnLogin_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Fazer LogOff.  ctrl+f7";
        }

        private void btnConfig_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Configurações.  ctrl+f8";
        }

        private void btnSobre_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Sobre. ctrl+f9";
        }
        private void tbPesquisa_Enter(object sender, EventArgs e)
        {
            if (tbPesquisa.Text == "Pesquisar")
            {
                tbPesquisa.Text = "";
                tbPesquisa.ForeColor = Color.FromArgb(51,51,51);             
            }
                instancia_cliente.Desabilitar_Edicao();
                home.dtResumo.ClearSelection();
                home.desabilitar_botoes();
        }

        private void tbPesquisa_Leave(object sender, EventArgs e)
        {
            if (tbPesquisa.Text == "")
            {
                tbPesquisa.ForeColor = Color.LightGray;
                tbPesquisa.Text = "Pesquisar";                
            }
            if (tbPesquisa.Text == "Pesquisar")
            {
                instancia_cliente.Listar_Clientes();
                instancia_cliente.dtClientes.ClearSelection();
            }
            home.dtResumo.ClearSelection();
            home.desabilitar_botoes();
        }

        private void InicializarSistema()
        {
            btnInicio.PerformClick();
            //Sis_BLL sis = new Sis_BLL();
            Version versaoSistema = Assembly.GetEntryAssembly().GetName().Version;
            //Version versaoDB = Version.Parse(sis.Checar_VersaoDAL()); //
            XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");     //
            Version versaoDB = Version.Parse(xml.Version);            //
            if (versaoDB < versaoSistema)
            {
                //sis.Gravar_VersaoDAL(Assembly.GetEntryAssembly().GetName().Version.ToString());    //
                XML_DB_Info.EditVersion(Assembly.GetEntryAssembly().GetName().Version.ToString());  //

                montarNot("Atualização", String.Format("O sistema foi Atualizado para \na versão: {0}.", Assembly.GetEntryAssembly().GetName().Version.ToString()));
            }
            //versaoDB = Version.Parse(sis.Verificar_Alerta_VersaoDAL()); //
            versaoDB = Version.Parse(xml.NewVersion);                    //

            if (versaoDB > versaoSistema)
            {
                montarNot("Atualização", String.Format("A atualização {0} já \nesta disponível.", versaoDB.ToString()));
            }
        }
        private void fPrincipal_Load(object sender, EventArgs e)
        {
            pRightBar.Width = 46;
            Atualizador.AutoUpdate();
            Cfg_BLL cfg = new Cfg_BLL();
            Cryptography cry = new Cryptography();

            if (cfg.Ler_PeriodoDAL() != string.Empty)
            {
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    InicializarSistema();
                }
                else if ((cfg.Ler_RegistroDAL() != "" && Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <= Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())) 
                    && cfg.Ler_Data_AtivacaoDAL() < DateTime.Now))
                {
                    InicializarSistema();
                }
                else
                {
                    btnInicio.Enabled = false;
                    btnCliente.Enabled = false;
                    btnOS.Enabled = false;
                    btnRelatorio.Enabled = false;
                    btnConfig.PerformClick();

                     montarNot("Registro", "Verificamos que você não \npossui uma chave de licença\nválida. Contate o suporte\npara adquiri-la.");
                }
            }
            else
            {
                btnInicio.Enabled = false;
                btnCliente.Enabled = false;
                btnOS.Enabled = false;
                btnRelatorio.Enabled = false;
                btnConfig.PerformClick();

                montarNot("Registro", "Verificamos que você não \npossui uma chave de licença\nválida. Contate o suporte\npara adquiri-la.");
            }
        }

        public void Filtro_Pesquisa(string s)
        {
            cklbPesquisar.Items.Clear();
            if (s == "home")
            {              
                cklbPesquisar.Items.Add("OS",true);                
            }
            if (s == "cliente")
            {
                cklbPesquisar.Items.Add("CPF");
                cklbPesquisar.Items.Add("NOME", true);
                cklbPesquisar.Items.Add("CNPJ");                
            }
            if (s == "servico")
            {
                cklbPesquisar.Items.Add("CPF.");
                cklbPesquisar.Items.Add("NOME.", true);
                cklbPesquisar.Items.Add("CNPJ.");                
            }
            btnLimpar_Pesquisa.PerformClick();
        }

        public void tbPesquisa_TextChanged(object sender, EventArgs e)
        {
            string chkl = null;
            foreach (string s in cklbPesquisar.CheckedItems)
            {            
                    chkl = s;            
            }
            if (chkl == null)
            {
                chkl = "";
            }
            //Pesquisa na Home Dash
            if (chkl == "OS")
            {
                try
                {
                    int os;
                    if (int.TryParse(tbPesquisa.Text, out os))
                    {
                        Home_Dash_BLL homeBll = new Home_Dash_BLL();
                        DataTable tabela = homeBll.Pesquisar_OSDAL(os);
                        home.dtResumo.DataSource = tabela;
                        home.dtResumo.ClearSelection();
                    }
                    if (tbPesquisa.Text == "Pesquisar")
                    {
                        Home_Dash_BLL homeBll = new Home_Dash_BLL();
                        home.dtResumo.DataSource = homeBll.Encher_Tabela_Resumo_DAL();
                    }
                }
                catch
                { }                
            }

            //Pesquisa na Dashboard do Cliente            
            if (chkl == "NOME")
            {
                try
                {
                    string nome = tbPesquisa.Text;
                    Clientes_BLL ClienteBLL = new Clientes_BLL();
                    DataTable tabela = ClienteBLL.Pesquisar_ClienteDAL(nome);
                    instancia_cliente.dtClientes.DataSource = tabela;
                    instancia_cliente.dtClientes.ClearSelection();
                }
                catch
                { }                
            }
            if (chkl == "CPF")
            {
                try
                {
                    string cpf;                    
                    //if (long.TryParse(tbPesquisa.Text, out cpf))

                    if (tbPesquisa.Text.Length == 11)
                    {                        
                        tbPesquisa.Mask = "000,000,000-00";
                    }                  
                    if (tbPesquisa.Text.Length != 14)
                    {
                        tbPesquisa.Mask = "";
                    }

                    cpf = tbPesquisa.Text;
                    {
                        Clientes_BLL ClienteBLL = new Clientes_BLL();
                        DataTable tabela = ClienteBLL.Pesquisar_Cliente_CPFDAL(cpf);
                        instancia_cliente.dtClientes.DataSource = tabela;
                        instancia_cliente.dtClientes.ClearSelection();
                    }
                }
                catch
                { }
            }
            if (chkl == "CNPJ")
            {
                try
                {
                    string cnpj;
                    //if (long.TryParse(tbPesquisa.Text, out cpf))

                    if (tbPesquisa.Text.Length == 14)
                    {
                        tbPesquisa.Mask = "00,000,000/0000-00";
                    }
                    if (tbPesquisa.Text.Length != 18)
                    {
                        tbPesquisa.Mask = "";
                    }

                    cnpj = tbPesquisa.Text;
                    {
                        Clientes_BLL ClienteBLL = new Clientes_BLL();
                        DataTable tabela = ClienteBLL.Pesquisar_Cliente_CPFDAL(cnpj);
                        instancia_cliente.dtClientes.DataSource = tabela;
                        instancia_cliente.dtClientes.ClearSelection();
                    }
                }
                catch
                { }
            }
            //Pesquisa na Dashboard Servico
            if (chkl == "NOME.")
            {
                try
                {
                    OS_BLL osBLL = new OS_BLL();
                    DataTable dtCbCliente = osBLL.Pesquisar_ClientesDAL(tbPesquisa.Text);
                    instancia_servico.cbCliente.Items.Clear();
                    foreach (DataRow row in dtCbCliente.Rows)
                    {
                        string linha = null;
                        if (row["CPF"].ToString() != "")
                        { linha = " - "; }
                        else { linha = ""; }
                        instancia_servico.cbCliente.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Nome"] + linha + row["CPF"]);
                    }
                    if (tbPesquisa.Text == "Pesquisar")
                    {
                        instancia_servico.Encher_CbCliente();
                    }
                }
                catch 
                { }                
            }
            if (chkl == "CPF.")
            {
                try
                {
                    string cpf;
                    //if (long.TryParse(tbPesquisa.Text, out cpf))

                    //Adicionando a mascara do CPF para a TextBox.
                    if (tbPesquisa.Text.Length == 11)
                    {
                        tbPesquisa.Mask = "000,000,000-00";
                    }
                    if (tbPesquisa.Text.Length != 14)
                    {
                        tbPesquisa.Mask = "";
                    }

                    cpf = tbPesquisa.Text;                    
                        Clientes_BLL osBLL = new Clientes_BLL();
                        DataTable tabela = osBLL.Pesquisar_Cliente_CPFDAL(cpf);
                        instancia_servico.cbCliente.Items.Clear();
                        foreach (DataRow row in tabela.Rows)
                        {
                            instancia_servico.cbCliente.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Nome"] + " - " + row["CPF"]);
                        }                    
                }
                catch
                { }                
            }
            if (chkl == "CNPJ.")
            {
                try
                {
                    string cnpj;
                    //if (long.TryParse(tbPesquisa.Text, out cpf))

                    //Adicionando a mascara do CPF para a TextBox.
                    if (tbPesquisa.Text.Length == 14)
                    {
                        tbPesquisa.Mask = "00,000,000/0000-00";
                    }
                    if (tbPesquisa.Text.Length != 18)
                    {
                        tbPesquisa.Mask = "";
                    }

                    cnpj = tbPesquisa.Text;
                    Clientes_BLL osBLL = new Clientes_BLL();
                    DataTable tabela = osBLL.Pesquisar_Cliente_CPFDAL(cnpj);
                    instancia_servico.cbCliente.Items.Clear();
                    foreach (DataRow row in tabela.Rows)
                    {
                        instancia_servico.cbCliente.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Nome"] + " - " + row["CPF"]);
                    }
                }
                catch
                { }
            }

            if ((tbPesquisa.Text != "") && (tbPesquisa.Text != "Pesquisar"))
            {
                btnLimpar_Pesquisa.Visible = true;
            }
            else
            {
                btnLimpar_Pesquisa.Visible = false;
            }            
        }

        private void btnLimpar_Pesquisa_Click(object sender, EventArgs e)
        {
            tbPesquisa.Text = "";
            tbPesquisa.Mask = "";
            tbPesquisa_Leave(sender, e);
            instancia_cliente.dtClientes.ClearSelection();
            home.dtResumo.ClearSelection();
        }

        private void pRightBar_Click(object sender, EventArgs e)
        {
            pictureBox1.Focus();
        }

        private void btnOS_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaCliente>().Count() == 1)
            {                
                instancia_cliente.Hide();                
            }
            if (Application.OpenForms.OfType<Home_Dash>().Count() == 1)
            {
                home.Hide();                
            }
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {
                    instancia_servico.Close();
                    pDashArea.Controls.Clear();                    
                }
                catch { }
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {
                relatorio.Hide();                
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {
                cfg.Hide();                
            }
            
            instancia_servico = new fcaServico();
            instancia_servico.fcaServico_Load(sender, e);
            instancia_servico.Owner = this;
            instancia_servico.TopLevel = false;
            instancia_servico.AutoScroll = true;
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(instancia_servico);
            instancia_servico.Show();
            instancia_servico.Focus();
            instancia_servico.cbCliente.Items.Clear();
            instancia_servico.tbAtendente.Text = lblUser.Text;
            instancia_servico.Encher_CbCliente();
            instancia_servico.cbServicos.Items.Clear();
            instancia_servico.cbCategoria.Items.Clear();
            instancia_servico.Encher_CbCategoria();
            instancia_servico.checkedListBoxEqp.Items.Clear();
            instancia_servico.Encher_CbServicos();          
            instancia_servico.tabPage.SelectTab(0);
            Filtro_Pesquisa("servico");
            lbMarcador.Top = btnOS.Top;
            instancia_servico.fprincipal = this;
            instancia_servico.home = home;
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaCliente>().Count() == 1)
            {
                instancia_cliente.Hide();              
            }
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {
                    instancia_servico.Hide();
                    instancia_servico.Close();                
                }
                catch { }                
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {
                cfg.Hide();             
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {
                relatorio.Hide();             
            }

            home.Dispose();
            home = new Home_Dash();
            home.fprincipal = this;
            home.Owner = this;
            home.TopLevel = false;
            home.AutoScroll = true;
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(home);
            home.Show();
            home.Focus();          
            Filtro_Pesquisa("home");
            lbMarcador.Top = btnInicio.Top;
            home.fprincipal = this;
            home.dtResumo.ClearSelection();
            home.desabilitar_botoes();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja Realizar Logoff?", "Mensagem do Sistema", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                fLogin login = new fLogin();
                login.Show();
                Application.Restart();
                Environment.Exit(0);
            }
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaCliente>().Count() == 1)
            {
                instancia_cliente.Hide();
            }
            if (Application.OpenForms.OfType<Home_Dash>().Count() == 1)
            {
                home.Hide();
            }
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {
                    instancia_servico.Close();
                    instancia_servico.Hide();
                }
                catch { }
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {
                relatorio.Hide();
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {
                cfg.Close();
            }
            
            cfg = new Cfg_Dash(lblUser.Text, Nivel);            
            cfg.Owner = this;
            cfg.TopLevel = false;
            cfg.AutoScroll = true;
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(cfg);
            cfg.Show();
            cfg.Focus();
            lbMarcador.Top = btnConfig.Top;
        }
        public void Abrir_Orcamento()
        {
            home.Hide();           
            instancia_servico.Owner = this;
            instancia_servico.TopLevel = false;
            instancia_servico.AutoScroll = true;
            pDashArea.Controls.Add(instancia_servico);
            instancia_servico.Show();
            instancia_servico.cbCliente.Items.Clear();
            instancia_servico.Encher_CbServicos();
        }

        private void cklbPesquisar_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < cklbPesquisar.Items.Count; ++ix)
                if (ix != e.Index) cklbPesquisar.SetItemChecked(ix, false);
        }

        private void cklbPesquisar_SelectedIndexChanged(object sender, EventArgs e)
        {
            cklbPesquisar.ClearSelected();
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaCliente>().Count() == 1)
            {
                instancia_cliente.Hide();
            }
            if (Application.OpenForms.OfType<Home_Dash>().Count() == 1)
            {
                home.Hide();
            }
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {
                    instancia_servico.Hide();
                    instancia_servico.Close();
                }
                catch { }           
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {
                cfg.Hide();
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {
                relatorio.Close();
            }

            relatorio = new Relatorio_Dash();
            relatorio.Owner = this;
            relatorio.TopLevel = false;
            relatorio.AutoScroll = true;
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(relatorio);
            relatorio.Show();
            relatorio.Focus();
            lbMarcador.Top = btnRelatorio.Top;
        }

        private void Nivel_de_Acesso ()
        {            
            //if (lblNivel.Text != "administrador")
            if (Nivel != "administrador")
            {
                btnRelatorio.Visible = false;                   
            }
        }

        private void fPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                if (MessageBox.Show("Deseja abrir a página de ajuda?", "Mensagem do sistema.", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    fAjuda ajuda = new fAjuda();
                    ajuda.Owner = this;
                    ajuda.TopLevel = false;
                    ajuda.AutoScroll = true;

                    this.Controls.Add(ajuda);
                    ajuda.Show();
                    ajuda.BringToFront();
                    ajuda.Focus();
                }
            }
            if (e.Control && e.KeyCode == Keys.F1)
            {
                btnInicio.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F2)
            {
                btnCliente.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F3)
            {
                btnOS.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F4)
            {
                btnRelatorio.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F7)
            {
                btnLogin.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F8)
            {
                btnConfig.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F9)
            {
                btnSobre.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.F)
            {
                btnPesquisa.PerformClick();
            }
        }

        private void btnSobre_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fcaCliente>().Count() == 1)
            {
                instancia_cliente.Hide();
            }
            if (Application.OpenForms.OfType<Home_Dash>().Count() == 1)
            {
                home.Hide();
            }
            if (Application.OpenForms.OfType<fcaServico>().Count() == 1)
            {
                try
                {
                    instancia_servico.Close();
                    instancia_servico.Hide();
                }
                catch { }
            }
            if (Application.OpenForms.OfType<Relatorio_Dash>().Count() == 1)
            {
                relatorio.Hide();
            }
            if (Application.OpenForms.OfType<Cfg_Dash>().Count() == 1)
            {
                cfg.Close();
            }
            if (Application.OpenForms.OfType<fSobre>().Count() == 1)
            {
                sobre.Close();
            }

            sobre = new fSobre();
                        
            sobre.Owner = this;
            sobre.TopLevel = false;
            sobre.AutoScroll = true;
            pDashArea.Controls.Clear();
            pDashArea.Controls.Add(sobre);
            sobre.Show();
            sobre.Focus();
            lbMarcador.Top = btnSobre.Top;
        }
    }
}
