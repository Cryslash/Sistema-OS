namespace Interface_UI
{
    partial class fPrincipal
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fPrincipal));
            this.pLeftBar = new System.Windows.Forms.Panel();
            this.lbMarcador = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblNivel = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnInicio = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblNome_Empresa_1 = new System.Windows.Forms.Label();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnRelatorio = new System.Windows.Forms.Button();
            this.btnOS = new System.Windows.Forms.Button();
            this.btnCliente = new System.Windows.Forms.Button();
            this.pDashArea = new System.Windows.Forms.Panel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnMaximizar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.btnMinimizar = new System.Windows.Forms.Button();
            this.lblNome_Empresa_2 = new System.Windows.Forms.Label();
            this.pRightBar = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tbPesquisa = new System.Windows.Forms.MaskedTextBox();
            this.pNotificacao = new System.Windows.Forms.Panel();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnExpand = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnFecharNotificacao = new System.Windows.Forms.Button();
            this.cklbPesquisar = new System.Windows.Forms.CheckedListBox();
            this.btnLimpar_Pesquisa = new System.Windows.Forms.Button();
            this.btnNotificacoes = new System.Windows.Forms.Button();
            this.btnPesquisa = new System.Windows.Forms.Button();
            this.Atualizador = new Updater.Updater();
            this.pLeftBar.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pRightBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pNotificacao.SuspendLayout();
            this.SuspendLayout();
            // 
            // pLeftBar
            // 
            this.pLeftBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.pLeftBar.Controls.Add(this.lbMarcador);
            this.pLeftBar.Controls.Add(this.btnLogin);
            this.pLeftBar.Controls.Add(this.lblNivel);
            this.pLeftBar.Controls.Add(this.lblUser);
            this.pLeftBar.Controls.Add(this.btnInicio);
            this.pLeftBar.Controls.Add(this.panel4);
            this.pLeftBar.Controls.Add(this.btnConfig);
            this.pLeftBar.Controls.Add(this.btnRelatorio);
            this.pLeftBar.Controls.Add(this.btnOS);
            this.pLeftBar.Controls.Add(this.btnCliente);
            this.pLeftBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pLeftBar.Location = new System.Drawing.Point(0, 0);
            this.pLeftBar.Name = "pLeftBar";
            this.pLeftBar.Size = new System.Drawing.Size(189, 768);
            this.pLeftBar.TabIndex = 0;
            // 
            // lbMarcador
            // 
            this.lbMarcador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(82)))), ((int)(((byte)(68)))));
            this.lbMarcador.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.lbMarcador.Location = new System.Drawing.Point(0, 109);
            this.lbMarcador.Name = "lbMarcador";
            this.lbMarcador.Size = new System.Drawing.Size(5, 48);
            this.lbMarcador.TabIndex = 17;
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Constantia", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Image = ((System.Drawing.Image)(resources.GetObject("btnLogin.Image")));
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.Location = new System.Drawing.Point(0, 650);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(46, 48);
            this.btnLogin.TabIndex = 16;
            this.toolTip1.SetToolTip(this.btnLogin, "Fazer LogOff, Trocar usuário.");
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseHover += new System.EventHandler(this.btnLogin_MouseHover);
            // 
            // lblNivel
            // 
            this.lblNivel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNivel.AutoSize = true;
            this.lblNivel.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivel.ForeColor = System.Drawing.Color.Transparent;
            this.lblNivel.Location = new System.Drawing.Point(54, 680);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(98, 17);
            this.lblNivel.TabIndex = 11;
            this.lblNivel.Text = "administrador";
            // 
            // lblUser
            // 
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.Color.Transparent;
            this.lblUser.Location = new System.Drawing.Point(52, 657);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(75, 22);
            this.lblUser.TabIndex = 10;
            this.lblUser.Text = "Usuário";
            // 
            // btnInicio
            // 
            this.btnInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnInicio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.Color.White;
            this.btnInicio.Image = ((System.Drawing.Image)(resources.GetObject("btnInicio.Image")));
            this.btnInicio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.Location = new System.Drawing.Point(0, 109);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(189, 48);
            this.btnInicio.TabIndex = 8;
            this.btnInicio.Text = "          Início";
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip1.SetToolTip(this.btnInicio, "Painel, resumo, lista de O.S.");
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            this.btnInicio.MouseHover += new System.EventHandler(this.btnInicio_MouseHover);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(82)))), ((int)(((byte)(68)))));
            this.panel4.Controls.Add(this.btnMenu);
            this.panel4.Controls.Add(this.lblNome_Empresa_1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(189, 62);
            this.panel4.TabIndex = 7;
            // 
            // btnMenu
            // 
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Image = ((System.Drawing.Image)(resources.GetObject("btnMenu.Image")));
            this.btnMenu.Location = new System.Drawing.Point(143, 10);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(46, 42);
            this.btnMenu.TabIndex = 6;
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblNome_Empresa_1
            // 
            this.lblNome_Empresa_1.AutoSize = true;
            this.lblNome_Empresa_1.BackColor = System.Drawing.Color.Transparent;
            this.lblNome_Empresa_1.Font = new System.Drawing.Font("Mistral", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome_Empresa_1.ForeColor = System.Drawing.Color.White;
            this.lblNome_Empresa_1.Location = new System.Drawing.Point(5, 15);
            this.lblNome_Empresa_1.Name = "lblNome_Empresa_1";
            this.lblNome_Empresa_1.Size = new System.Drawing.Size(147, 33);
            this.lblNome_Empresa_1.TabIndex = 5;
            this.lblNome_Empresa_1.Text = "CL Informática";
            // 
            // btnConfig
            // 
            this.btnConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnConfig.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfig.FlatAppearance.BorderSize = 0;
            this.btnConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfig.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfig.ForeColor = System.Drawing.Color.White;
            this.btnConfig.Image = ((System.Drawing.Image)(resources.GetObject("btnConfig.Image")));
            this.btnConfig.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfig.Location = new System.Drawing.Point(-1, 704);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(190, 48);
            this.btnConfig.TabIndex = 4;
            this.btnConfig.Text = "       Configurações";
            this.btnConfig.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip1.SetToolTip(this.btnConfig, "Configurações gerais do sistema.");
            this.btnConfig.UseVisualStyleBackColor = false;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            this.btnConfig.MouseHover += new System.EventHandler(this.btnConfig_MouseHover);
            // 
            // btnRelatorio
            // 
            this.btnRelatorio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnRelatorio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRelatorio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRelatorio.FlatAppearance.BorderSize = 0;
            this.btnRelatorio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelatorio.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRelatorio.ForeColor = System.Drawing.Color.White;
            this.btnRelatorio.Image = ((System.Drawing.Image)(resources.GetObject("btnRelatorio.Image")));
            this.btnRelatorio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRelatorio.Location = new System.Drawing.Point(-1, 306);
            this.btnRelatorio.Name = "btnRelatorio";
            this.btnRelatorio.Size = new System.Drawing.Size(189, 48);
            this.btnRelatorio.TabIndex = 3;
            this.btnRelatorio.Text = "  Relatórios";
            this.toolTip1.SetToolTip(this.btnRelatorio, "Análizes e relatórios.");
            this.btnRelatorio.UseVisualStyleBackColor = false;
            this.btnRelatorio.Click += new System.EventHandler(this.btnRelatorio_Click);
            this.btnRelatorio.MouseHover += new System.EventHandler(this.btnRelatorio_MouseHover);
            // 
            // btnOS
            // 
            this.btnOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnOS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOS.FlatAppearance.BorderSize = 0;
            this.btnOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOS.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOS.ForeColor = System.Drawing.Color.White;
            this.btnOS.Image = ((System.Drawing.Image)(resources.GetObject("btnOS.Image")));
            this.btnOS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOS.Location = new System.Drawing.Point(-1, 239);
            this.btnOS.Name = "btnOS";
            this.btnOS.Size = new System.Drawing.Size(189, 48);
            this.btnOS.TabIndex = 2;
            this.btnOS.Text = "Abrir OS";
            this.toolTip1.SetToolTip(this.btnOS, "Emitir Ordens de Serviços.");
            this.btnOS.UseVisualStyleBackColor = false;
            this.btnOS.Click += new System.EventHandler(this.btnOS_Click);
            this.btnOS.MouseHover += new System.EventHandler(this.btnOS_MouseHover);
            // 
            // btnCliente
            // 
            this.btnCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(69)))));
            this.btnCliente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCliente.FlatAppearance.BorderSize = 0;
            this.btnCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCliente.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCliente.ForeColor = System.Drawing.Color.White;
            this.btnCliente.Image = ((System.Drawing.Image)(resources.GetObject("btnCliente.Image")));
            this.btnCliente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCliente.Location = new System.Drawing.Point(-1, 174);
            this.btnCliente.Name = "btnCliente";
            this.btnCliente.Size = new System.Drawing.Size(189, 48);
            this.btnCliente.TabIndex = 1;
            this.btnCliente.Text = "Clientes";
            this.toolTip1.SetToolTip(this.btnCliente, "Cadastrar, buscar ou editar clientes.");
            this.btnCliente.UseVisualStyleBackColor = false;
            this.btnCliente.Click += new System.EventHandler(this.btnCliente_Click);
            this.btnCliente.MouseHover += new System.EventHandler(this.btnCliente_MouseHover);
            // 
            // pDashArea
            // 
            this.pDashArea.AutoSize = true;
            this.pDashArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pDashArea.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pDashArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pDashArea.Location = new System.Drawing.Point(189, 0);
            this.pDashArea.Name = "pDashArea";
            this.pDashArea.Size = new System.Drawing.Size(1171, 768);
            this.pDashArea.TabIndex = 1;
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "Info.";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.panel3.Controls.Add(this.btnMaximizar);
            this.panel3.Controls.Add(this.btnFechar);
            this.panel3.Controls.Add(this.btnMinimizar);
            this.panel3.Controls.Add(this.lblNome_Empresa_2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(189, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1171, 62);
            this.panel3.TabIndex = 2;
            this.panel3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel3_MouseDown);
            this.panel3.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel3_MouseMove);
            // 
            // btnMaximizar
            // 
            this.btnMaximizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnMaximizar.FlatAppearance.BorderSize = 0;
            this.btnMaximizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximizar.Image = ((System.Drawing.Image)(resources.GetObject("btnMaximizar.Image")));
            this.btnMaximizar.Location = new System.Drawing.Point(1084, 23);
            this.btnMaximizar.Name = "btnMaximizar";
            this.btnMaximizar.Size = new System.Drawing.Size(17, 17);
            this.btnMaximizar.TabIndex = 4;
            this.btnMaximizar.UseVisualStyleBackColor = false;
            this.btnMaximizar.Visible = false;
            this.btnMaximizar.Click += new System.EventHandler(this.btnMaximizar_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Image = ((System.Drawing.Image)(resources.GetObject("btnFechar.Image")));
            this.btnFechar.Location = new System.Drawing.Point(1143, 23);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(17, 17);
            this.btnFechar.TabIndex = 3;
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // btnMinimizar
            // 
            this.btnMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnMinimizar.FlatAppearance.BorderSize = 0;
            this.btnMinimizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("btnMinimizar.Image")));
            this.btnMinimizar.Location = new System.Drawing.Point(1115, 23);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(17, 17);
            this.btnMinimizar.TabIndex = 2;
            this.btnMinimizar.UseVisualStyleBackColor = false;
            this.btnMinimizar.Click += new System.EventHandler(this.btnMinimizar_Click);
            // 
            // lblNome_Empresa_2
            // 
            this.lblNome_Empresa_2.AutoSize = true;
            this.lblNome_Empresa_2.Font = new System.Drawing.Font("Mistral", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome_Empresa_2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblNome_Empresa_2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNome_Empresa_2.Location = new System.Drawing.Point(16, 11);
            this.lblNome_Empresa_2.Name = "lblNome_Empresa_2";
            this.lblNome_Empresa_2.Size = new System.Drawing.Size(189, 42);
            this.lblNome_Empresa_2.TabIndex = 0;
            this.lblNome_Empresa_2.Text = "CL Informática";
            this.lblNome_Empresa_2.Visible = false;
            // 
            // pRightBar
            // 
            this.pRightBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pRightBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pRightBar.Controls.Add(this.pictureBox1);
            this.pRightBar.Controls.Add(this.tbPesquisa);
            this.pRightBar.Controls.Add(this.pNotificacao);
            this.pRightBar.Controls.Add(this.cklbPesquisar);
            this.pRightBar.Controls.Add(this.btnLimpar_Pesquisa);
            this.pRightBar.Controls.Add(this.btnNotificacoes);
            this.pRightBar.Controls.Add(this.btnPesquisa);
            this.pRightBar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pRightBar.Location = new System.Drawing.Point(1171, 62);
            this.pRightBar.Name = "pRightBar";
            this.pRightBar.Size = new System.Drawing.Size(189, 706);
            this.pRightBar.TabIndex = 3;
            this.pRightBar.Click += new System.EventHandler(this.pRightBar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(120, 83);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 24);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // tbPesquisa
            // 
            this.tbPesquisa.BackColor = System.Drawing.Color.White;
            this.tbPesquisa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPesquisa.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPesquisa.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbPesquisa.Location = new System.Drawing.Point(11, 120);
            this.tbPesquisa.Name = "tbPesquisa";
            this.tbPesquisa.Size = new System.Drawing.Size(158, 24);
            this.tbPesquisa.TabIndex = 26;
            this.tbPesquisa.Text = "Pesquisar";
            this.tbPesquisa.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbPesquisa.Visible = false;
            this.tbPesquisa.TextChanged += new System.EventHandler(this.tbPesquisa_TextChanged);
            this.tbPesquisa.Enter += new System.EventHandler(this.tbPesquisa_Enter);
            this.tbPesquisa.Leave += new System.EventHandler(this.tbPesquisa_Leave);
            // 
            // pNotificacao
            // 
            this.pNotificacao.BackColor = System.Drawing.Color.Transparent;
            this.pNotificacao.Controls.Add(this.lblMensagem);
            this.pNotificacao.Controls.Add(this.lblTitulo);
            this.pNotificacao.Controls.Add(this.btnExpand);
            this.pNotificacao.Controls.Add(this.panel7);
            this.pNotificacao.Controls.Add(this.btnFecharNotificacao);
            this.pNotificacao.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pNotificacao.Location = new System.Drawing.Point(3, 227);
            this.pNotificacao.Name = "pNotificacao";
            this.pNotificacao.Size = new System.Drawing.Size(183, 48);
            this.pNotificacao.TabIndex = 25;
            this.pNotificacao.Visible = false;
            this.pNotificacao.MouseEnter += new System.EventHandler(this.pNotificacao_MouseEnter);
            this.pNotificacao.MouseLeave += new System.EventHandler(this.pNotificacao_MouseLeave);
            // 
            // lblMensagem
            // 
            this.lblMensagem.AutoSize = true;
            this.lblMensagem.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensagem.Location = new System.Drawing.Point(10, 33);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(152, 17);
            this.lblMensagem.TabIndex = 28;
            this.lblMensagem.Text = "O Sistema foi atualizado";
            this.lblMensagem.Visible = false;
            this.lblMensagem.MouseEnter += new System.EventHandler(this.pNotificacao_MouseEnter);
            this.lblMensagem.MouseLeave += new System.EventHandler(this.pNotificacao_MouseLeave);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Keep Calm Med", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(38, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(94, 19);
            this.lblTitulo.TabIndex = 27;
            this.lblTitulo.Text = "Atualização";
            this.lblTitulo.MouseEnter += new System.EventHandler(this.pNotificacao_MouseEnter);
            this.lblTitulo.MouseLeave += new System.EventHandler(this.pNotificacao_MouseLeave);
            // 
            // btnExpand
            // 
            this.btnExpand.AutoSize = true;
            this.btnExpand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExpand.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExpand.Location = new System.Drawing.Point(166, 26);
            this.btnExpand.Name = "btnExpand";
            this.btnExpand.Size = new System.Drawing.Size(15, 18);
            this.btnExpand.TabIndex = 26;
            this.btnExpand.Text = "v";
            this.btnExpand.Click += new System.EventHandler(this.btnExpand_Click);
            this.btnExpand.MouseEnter += new System.EventHandler(this.pNotificacao_MouseEnter);
            this.btnExpand.MouseLeave += new System.EventHandler(this.pNotificacao_MouseLeave);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(82)))), ((int)(((byte)(68)))));
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(6, 48);
            this.panel7.TabIndex = 25;
            // 
            // btnFecharNotificacao
            // 
            this.btnFecharNotificacao.BackColor = System.Drawing.Color.Transparent;
            this.btnFecharNotificacao.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFecharNotificacao.BackgroundImage")));
            this.btnFecharNotificacao.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFecharNotificacao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFecharNotificacao.FlatAppearance.BorderSize = 0;
            this.btnFecharNotificacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFecharNotificacao.Location = new System.Drawing.Point(166, 2);
            this.btnFecharNotificacao.Name = "btnFecharNotificacao";
            this.btnFecharNotificacao.Size = new System.Drawing.Size(15, 15);
            this.btnFecharNotificacao.TabIndex = 24;
            this.btnFecharNotificacao.UseVisualStyleBackColor = false;
            this.btnFecharNotificacao.Click += new System.EventHandler(this.btnFecharNotificacao_Click);
            this.btnFecharNotificacao.MouseEnter += new System.EventHandler(this.pNotificacao_MouseEnter);
            this.btnFecharNotificacao.MouseLeave += new System.EventHandler(this.pNotificacao_MouseLeave);
            // 
            // cklbPesquisar
            // 
            this.cklbPesquisar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.cklbPesquisar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cklbPesquisar.CheckOnClick = true;
            this.cklbPesquisar.ColumnWidth = 51;
            this.cklbPesquisar.Font = new System.Drawing.Font("Century Gothic", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cklbPesquisar.FormattingEnabled = true;
            this.cklbPesquisar.Items.AddRange(new object[] {
            "OS"});
            this.cklbPesquisar.Location = new System.Drawing.Point(52, 67);
            this.cklbPesquisar.MultiColumn = true;
            this.cklbPesquisar.Name = "cklbPesquisar";
            this.cklbPesquisar.Size = new System.Drawing.Size(132, 32);
            this.cklbPesquisar.TabIndex = 24;
            this.cklbPesquisar.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.cklbPesquisar_ItemCheck);
            this.cklbPesquisar.SelectedIndexChanged += new System.EventHandler(this.cklbPesquisar_SelectedIndexChanged);
            // 
            // btnLimpar_Pesquisa
            // 
            this.btnLimpar_Pesquisa.BackColor = System.Drawing.Color.Transparent;
            this.btnLimpar_Pesquisa.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLimpar_Pesquisa.BackgroundImage")));
            this.btnLimpar_Pesquisa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLimpar_Pesquisa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar_Pesquisa.FlatAppearance.BorderSize = 0;
            this.btnLimpar_Pesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar_Pesquisa.Location = new System.Drawing.Point(169, 126);
            this.btnLimpar_Pesquisa.Name = "btnLimpar_Pesquisa";
            this.btnLimpar_Pesquisa.Size = new System.Drawing.Size(15, 15);
            this.btnLimpar_Pesquisa.TabIndex = 23;
            this.btnLimpar_Pesquisa.UseVisualStyleBackColor = false;
            this.btnLimpar_Pesquisa.Visible = false;
            this.btnLimpar_Pesquisa.Click += new System.EventHandler(this.btnLimpar_Pesquisa_Click);
            // 
            // btnNotificacoes
            // 
            this.btnNotificacoes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(82)))), ((int)(((byte)(68)))));
            this.btnNotificacoes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNotificacoes.FlatAppearance.BorderSize = 0;
            this.btnNotificacoes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotificacoes.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotificacoes.ForeColor = System.Drawing.Color.White;
            this.btnNotificacoes.Image = ((System.Drawing.Image)(resources.GetObject("btnNotificacoes.Image")));
            this.btnNotificacoes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNotificacoes.Location = new System.Drawing.Point(0, 157);
            this.btnNotificacoes.Name = "btnNotificacoes";
            this.btnNotificacoes.Size = new System.Drawing.Size(189, 48);
            this.btnNotificacoes.TabIndex = 16;
            this.btnNotificacoes.Text = " Notificações";
            this.btnNotificacoes.UseVisualStyleBackColor = false;
            this.btnNotificacoes.Click += new System.EventHandler(this.btnNotificacoes_Click);
            // 
            // btnPesquisa
            // 
            this.btnPesquisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(82)))), ((int)(((byte)(68)))));
            this.btnPesquisa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPesquisa.FlatAppearance.BorderSize = 0;
            this.btnPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisa.Font = new System.Drawing.Font("Constantia", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPesquisa.ForeColor = System.Drawing.Color.White;
            this.btnPesquisa.Image = ((System.Drawing.Image)(resources.GetObject("btnPesquisa.Image")));
            this.btnPesquisa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisa.Location = new System.Drawing.Point(0, 59);
            this.btnPesquisa.Name = "btnPesquisa";
            this.btnPesquisa.Size = new System.Drawing.Size(46, 48);
            this.btnPesquisa.TabIndex = 15;
            this.btnPesquisa.UseVisualStyleBackColor = false;
            this.btnPesquisa.Click += new System.EventHandler(this.btnPesquisa_Click);
            // 
            // Atualizador
            // 
            this.Atualizador.UpdateUrl = "https://sisos-atualizacao.000webhostapp.com/Atualização/UpdateInfo.dat";
            // 
            // fPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.ClientSize = new System.Drawing.Size(1360, 768);
            this.Controls.Add(this.pRightBar);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pDashArea);
            this.Controls.Add(this.pLeftBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "fPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CL Informática";
            this.Load += new System.EventHandler(this.fPrincipal_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fPrincipal_KeyDown);
            this.pLeftBar.ResumeLayout(false);
            this.pLeftBar.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pRightBar.ResumeLayout(false);
            this.pRightBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pNotificacao.ResumeLayout(false);
            this.pNotificacao.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pLeftBar;
        private System.Windows.Forms.Button btnCliente;
        private System.Windows.Forms.Button btnRelatorio;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Label lblNome_Empresa_1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnMaximizar;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.Button btnMinimizar;
        private System.Windows.Forms.Label lblNome_Empresa_2;
        private System.Windows.Forms.Panel pRightBar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnNotificacoes;
        private System.Windows.Forms.Button btnPesquisa;
        private System.Windows.Forms.Button btnLimpar_Pesquisa;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.Button btnLogin;
        public System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.CheckedListBox cklbPesquisar;
        public System.Windows.Forms.Button btnOS;
        public System.Windows.Forms.Panel lbMarcador;
        public System.Windows.Forms.Button btnInicio;
        public System.Windows.Forms.Panel pDashArea;
        private System.Windows.Forms.Panel pNotificacao;
        private System.Windows.Forms.Label btnExpand;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btnFecharNotificacao;
        private System.Windows.Forms.Label lblMensagem;
        private System.Windows.Forms.Label lblTitulo;
        private Updater.Updater Atualizador;
        private System.Windows.Forms.MaskedTextBox tbPesquisa;
    }
}

