namespace Interface_UI
{
    partial class fcaCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fcaCliente));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnGravar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.tbCel = new System.Windows.Forms.TextBox();
            this.tbFone = new System.Windows.Forms.TextBox();
            this.dtClientes = new System.Windows.Forms.DataGridView();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.tbCep = new System.Windows.Forms.TextBox();
            this.tbCidade = new System.Windows.Forms.TextBox();
            this.tbCpf = new System.Windows.Forms.TextBox();
            this.tbBairro = new System.Windows.Forms.TextBox();
            this.tbEndereco = new System.Windows.Forms.TextBox();
            this.tbNome = new System.Windows.Forms.TextBox();
            this.tbId = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dtOS = new System.Windows.Forms.DataGridView();
            this.lbNomeCliente = new System.Windows.Forms.Label();
            this.btnImpOrcamento = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.rtbCheckList = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.rtbParecer = new System.Windows.Forms.RichTextBox();
            this.rtbObsInicial = new System.Windows.Forms.RichTextBox();
            this.lbNomeDescricao = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtDescricaoOS = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNumSerie = new System.Windows.Forms.TextBox();
            this.tbMarca = new System.Windows.Forms.TextBox();
            this.tbModelo = new System.Windows.Forms.TextBox();
            this.tbEquipamento = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtClientes)).BeginInit();
            this.panel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtOS)).BeginInit();
            this.btnImpOrcamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtDescricaoOS)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExcluir
            // 
            this.btnExcluir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.Enabled = false;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Image = ((System.Drawing.Image)(resources.GetObject("btnExcluir.Image")));
            this.btnExcluir.Location = new System.Drawing.Point(331, 6);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(55, 39);
            this.btnExcluir.TabIndex = 15;
            this.toolTip1.SetToolTip(this.btnExcluir, "Excluir");
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.Enabled = false;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Image = ((System.Drawing.Image)(resources.GetObject("btnEditar.Image")));
            this.btnEditar.Location = new System.Drawing.Point(270, 6);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(55, 39);
            this.btnEditar.TabIndex = 14;
            this.toolTip1.SetToolTip(this.btnEditar, "Editar");
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGravar.Enabled = false;
            this.btnGravar.FlatAppearance.BorderSize = 0;
            this.btnGravar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGravar.Image = ((System.Drawing.Image)(resources.GetObject("btnGravar.Image")));
            this.btnGravar.Location = new System.Drawing.Point(97, 6);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(55, 39);
            this.btnGravar.TabIndex = 12;
            this.toolTip1.SetToolTip(this.btnGravar, "Confirmar");
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.BtnGravar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Enabled = false;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.Location = new System.Drawing.Point(160, 6);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(55, 39);
            this.btnCancelar.TabIndex = 13;
            this.toolTip1.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.Image = ((System.Drawing.Image)(resources.GetObject("btnNovo.Image")));
            this.btnNovo.Location = new System.Drawing.Point(15, 6);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(55, 39);
            this.btnNovo.TabIndex = 11;
            this.toolTip1.SetToolTip(this.btnNovo, "Novo");
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(791, 60);
            this.panel2.TabIndex = 17;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.btnImpOrcamento);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(791, 540);
            this.tabControl1.TabIndex = 18;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.tbEmail);
            this.tabPage1.Controls.Add(this.tbCel);
            this.tabPage1.Controls.Add(this.tbFone);
            this.tabPage1.Controls.Add(this.dtClientes);
            this.tabPage1.Controls.Add(this.cbEstado);
            this.tabPage1.Controls.Add(this.tbCep);
            this.tabPage1.Controls.Add(this.tbCidade);
            this.tabPage1.Controls.Add(this.tbCpf);
            this.tabPage1.Controls.Add(this.tbBairro);
            this.tabPage1.Controls.Add(this.tbEndereco);
            this.tabPage1.Controls.Add(this.tbNome);
            this.tabPage1.Controls.Add(this.tbId);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(783, 512);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cadastrar/Editar";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabPage1_MouseClick);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Schoolbook", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(625, 454);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 15);
            this.label1.TabIndex = 29;
            this.label1.Text = "* Campos Obrigatórios.";
            // 
            // tbEmail
            // 
            this.tbEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbEmail.BackColor = System.Drawing.Color.Ivory;
            this.tbEmail.Enabled = false;
            this.tbEmail.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEmail.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbEmail.Location = new System.Drawing.Point(380, 158);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(372, 28);
            this.tbEmail.TabIndex = 26;
            this.tbEmail.Text = " e-mail";
            this.tbEmail.Enter += new System.EventHandler(this.TbEmail_Enter);
            this.tbEmail.Leave += new System.EventHandler(this.TbEmail_Leave);
            // 
            // tbCel
            // 
            this.tbCel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCel.BackColor = System.Drawing.Color.Ivory;
            this.tbCel.Enabled = false;
            this.tbCel.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCel.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCel.Location = new System.Drawing.Point(207, 158);
            this.tbCel.Name = "tbCel";
            this.tbCel.Size = new System.Drawing.Size(173, 28);
            this.tbCel.TabIndex = 25;
            this.tbCel.Text = " cel.";
            this.tbCel.Enter += new System.EventHandler(this.TbCel_Enter);
            this.tbCel.Leave += new System.EventHandler(this.TbCel_Leave);
            // 
            // tbFone
            // 
            this.tbFone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbFone.BackColor = System.Drawing.Color.Ivory;
            this.tbFone.Enabled = false;
            this.tbFone.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFone.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbFone.Location = new System.Drawing.Point(32, 158);
            this.tbFone.Name = "tbFone";
            this.tbFone.Size = new System.Drawing.Size(175, 28);
            this.tbFone.TabIndex = 24;
            this.tbFone.Text = " fone*";
            this.tbFone.Enter += new System.EventHandler(this.TbFone_Enter);
            this.tbFone.Leave += new System.EventHandler(this.TbFone_Leave);
            // 
            // dtClientes
            // 
            this.dtClientes.AllowUserToAddRows = false;
            this.dtClientes.AllowUserToDeleteRows = false;
            this.dtClientes.AllowUserToResizeRows = false;
            this.dtClientes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtClientes.BackgroundColor = System.Drawing.Color.White;
            this.dtClientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtClientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dtClientes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtClientes.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtClientes.Location = new System.Drawing.Point(32, 192);
            this.dtClientes.MultiSelect = false;
            this.dtClientes.Name = "dtClientes";
            this.dtClientes.ReadOnly = true;
            this.dtClientes.RowHeadersVisible = false;
            this.dtClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtClientes.Size = new System.Drawing.Size(720, 259);
            this.dtClientes.StandardTab = true;
            this.dtClientes.TabIndex = 27;
            this.dtClientes.Click += new System.EventHandler(this.dtClientes_Click);
            this.dtClientes.DoubleClick += new System.EventHandler(this.dtClientes_DoubleClick);
            // 
            // cbEstado
            // 
            this.cbEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbEstado.BackColor = System.Drawing.Color.Ivory;
            this.cbEstado.Enabled = false;
            this.cbEstado.Font = new System.Drawing.Font("Century", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbEstado.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.cbEstado.FormattingEnabled = true;
            this.cbEstado.Items.AddRange(new object[] {
            "AC",
            "AL",
            "AP",
            "AM",
            "BA",
            "CE",
            "DF",
            "ES",
            "GO",
            "MA",
            "MT",
            "MS",
            "MG",
            "PR",
            "PB",
            "PA",
            "PE",
            "PI",
            "RJ",
            "RN",
            "RS",
            "RO",
            "RR",
            "SC",
            "SE",
            "SP",
            "TO"});
            this.cbEstado.Location = new System.Drawing.Point(648, 128);
            this.cbEstado.MaxLength = 2;
            this.cbEstado.Name = "cbEstado";
            this.cbEstado.Size = new System.Drawing.Size(104, 28);
            this.cbEstado.TabIndex = 23;
            this.cbEstado.Text = " uf";
            this.cbEstado.Enter += new System.EventHandler(this.cbEstado_Enter);
            this.cbEstado.Leave += new System.EventHandler(this.cbEstado_Leave);
            // 
            // tbCep
            // 
            this.tbCep.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCep.BackColor = System.Drawing.Color.Ivory;
            this.tbCep.Enabled = false;
            this.tbCep.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCep.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCep.Location = new System.Drawing.Point(499, 128);
            this.tbCep.Name = "tbCep";
            this.tbCep.Size = new System.Drawing.Size(147, 28);
            this.tbCep.TabIndex = 22;
            this.tbCep.Text = " cep";
            this.tbCep.Enter += new System.EventHandler(this.TbCep_Enter);
            this.tbCep.Leave += new System.EventHandler(this.TbCep_Leave);
            // 
            // tbCidade
            // 
            this.tbCidade.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCidade.BackColor = System.Drawing.Color.Ivory;
            this.tbCidade.Enabled = false;
            this.tbCidade.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCidade.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCidade.Location = new System.Drawing.Point(32, 128);
            this.tbCidade.Name = "tbCidade";
            this.tbCidade.Size = new System.Drawing.Size(465, 28);
            this.tbCidade.TabIndex = 21;
            this.tbCidade.Text = " cidade";
            this.tbCidade.Enter += new System.EventHandler(this.TbCidade_Enter);
            this.tbCidade.Leave += new System.EventHandler(this.TbCidade_Leave);
            // 
            // tbCpf
            // 
            this.tbCpf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCpf.BackColor = System.Drawing.Color.Ivory;
            this.tbCpf.Enabled = false;
            this.tbCpf.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCpf.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCpf.Location = new System.Drawing.Point(546, 68);
            this.tbCpf.Name = "tbCpf";
            this.tbCpf.Size = new System.Drawing.Size(206, 28);
            this.tbCpf.TabIndex = 18;
            this.tbCpf.Text = " cpf /cnpj";
            this.tbCpf.Enter += new System.EventHandler(this.TbCpf_Enter);
            this.tbCpf.Leave += new System.EventHandler(this.TbCpf_Leave);
            // 
            // tbBairro
            // 
            this.tbBairro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbBairro.BackColor = System.Drawing.Color.Ivory;
            this.tbBairro.Enabled = false;
            this.tbBairro.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBairro.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbBairro.Location = new System.Drawing.Point(499, 98);
            this.tbBairro.Name = "tbBairro";
            this.tbBairro.Size = new System.Drawing.Size(253, 28);
            this.tbBairro.TabIndex = 20;
            this.tbBairro.Text = " bairro";
            this.tbBairro.Enter += new System.EventHandler(this.TbBairro_Enter);
            this.tbBairro.Leave += new System.EventHandler(this.TbBairro_Leave);
            // 
            // tbEndereco
            // 
            this.tbEndereco.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbEndereco.BackColor = System.Drawing.Color.Ivory;
            this.tbEndereco.Enabled = false;
            this.tbEndereco.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEndereco.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbEndereco.Location = new System.Drawing.Point(32, 98);
            this.tbEndereco.Name = "tbEndereco";
            this.tbEndereco.Size = new System.Drawing.Size(465, 28);
            this.tbEndereco.TabIndex = 19;
            this.tbEndereco.Text = " rua, nº";
            this.tbEndereco.Enter += new System.EventHandler(this.TbEndereco_Enter);
            this.tbEndereco.Leave += new System.EventHandler(this.TbEndereco_Leave);
            // 
            // tbNome
            // 
            this.tbNome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbNome.BackColor = System.Drawing.Color.Ivory;
            this.tbNome.Enabled = false;
            this.tbNome.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNome.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbNome.Location = new System.Drawing.Point(101, 68);
            this.tbNome.Name = "tbNome";
            this.tbNome.Size = new System.Drawing.Size(443, 28);
            this.tbNome.TabIndex = 17;
            this.tbNome.Text = " nome*";
            this.tbNome.Enter += new System.EventHandler(this.TbNome_Enter);
            this.tbNome.Leave += new System.EventHandler(this.TbNome_Leave);
            // 
            // tbId
            // 
            this.tbId.BackColor = System.Drawing.Color.Ivory;
            this.tbId.Enabled = false;
            this.tbId.Font = new System.Drawing.Font("Century Schoolbook", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbId.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbId.Location = new System.Drawing.Point(32, 68);
            this.tbId.Name = "tbId";
            this.tbId.Size = new System.Drawing.Size(67, 28);
            this.tbId.TabIndex = 16;
            this.tbId.Text = " id";
            this.tbId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbId.Enter += new System.EventHandler(this.TbId_Enter);
            this.tbId.Leave += new System.EventHandler(this.TbId_Leave);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.btnExcluir);
            this.panel1.Controls.Add(this.btnEditar);
            this.panel1.Controls.Add(this.btnGravar);
            this.panel1.Controls.Add(this.btnCancelar);
            this.panel1.Controls.Add(this.btnNovo);
            this.panel1.Location = new System.Drawing.Point(101, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(398, 56);
            this.panel1.TabIndex = 28;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dtOS);
            this.tabPage2.Controls.Add(this.lbNomeCliente);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(783, 512);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "OS/Cliente";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabPage2_MouseClick);
            // 
            // dtOS
            // 
            this.dtOS.AllowUserToAddRows = false;
            this.dtOS.AllowUserToDeleteRows = false;
            this.dtOS.AllowUserToResizeRows = false;
            this.dtOS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtOS.BackgroundColor = System.Drawing.Color.Ivory;
            this.dtOS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtOS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dtOS.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtOS.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtOS.Location = new System.Drawing.Point(34, 69);
            this.dtOS.MultiSelect = false;
            this.dtOS.Name = "dtOS";
            this.dtOS.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtOS.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtOS.RowHeadersVisible = false;
            this.dtOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtOS.Size = new System.Drawing.Size(681, 398);
            this.dtOS.StandardTab = true;
            this.dtOS.TabIndex = 30;
            this.dtOS.Click += new System.EventHandler(this.dtOS_Click);
            this.dtOS.DoubleClick += new System.EventHandler(this.dtOS_DoubleClick);
            // 
            // lbNomeCliente
            // 
            this.lbNomeCliente.AutoSize = true;
            this.lbNomeCliente.Location = new System.Drawing.Point(31, 27);
            this.lbNomeCliente.Name = "lbNomeCliente";
            this.lbNomeCliente.Size = new System.Drawing.Size(20, 17);
            this.lbNomeCliente.TabIndex = 29;
            this.lbNomeCliente.Text = "...";
            // 
            // btnImpOrcamento
            // 
            this.btnImpOrcamento.Controls.Add(this.label9);
            this.btnImpOrcamento.Controls.Add(this.rtbCheckList);
            this.btnImpOrcamento.Controls.Add(this.label8);
            this.btnImpOrcamento.Controls.Add(this.label7);
            this.btnImpOrcamento.Controls.Add(this.rtbParecer);
            this.btnImpOrcamento.Controls.Add(this.rtbObsInicial);
            this.btnImpOrcamento.Controls.Add(this.lbNomeDescricao);
            this.btnImpOrcamento.Controls.Add(this.label2);
            this.btnImpOrcamento.Controls.Add(this.dtDescricaoOS);
            this.btnImpOrcamento.Controls.Add(this.groupBox1);
            this.btnImpOrcamento.Location = new System.Drawing.Point(4, 24);
            this.btnImpOrcamento.Name = "btnImpOrcamento";
            this.btnImpOrcamento.Padding = new System.Windows.Forms.Padding(3);
            this.btnImpOrcamento.Size = new System.Drawing.Size(783, 512);
            this.btnImpOrcamento.TabIndex = 2;
            this.btnImpOrcamento.Text = "Descrição/OS";
            this.btnImpOrcamento.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(42, 187);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 17);
            this.label9.TabIndex = 39;
            this.label9.Text = "Check List";
            // 
            // rtbCheckList
            // 
            this.rtbCheckList.Enabled = false;
            this.rtbCheckList.Location = new System.Drawing.Point(44, 204);
            this.rtbCheckList.Name = "rtbCheckList";
            this.rtbCheckList.Size = new System.Drawing.Size(665, 38);
            this.rtbCheckList.TabIndex = 38;
            this.rtbCheckList.Text = "";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(42, 446);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(104, 17);
            this.label8.TabIndex = 37;
            this.label8.Text = "Parecer Técnico";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(61, 383);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 17);
            this.label7.TabIndex = 36;
            this.label7.Text = "Obs. Iniciais";
            // 
            // rtbParecer
            // 
            this.rtbParecer.Enabled = false;
            this.rtbParecer.Location = new System.Drawing.Point(152, 427);
            this.rtbParecer.Name = "rtbParecer";
            this.rtbParecer.Size = new System.Drawing.Size(565, 59);
            this.rtbParecer.TabIndex = 35;
            this.rtbParecer.Text = "";
            // 
            // rtbObsInicial
            // 
            this.rtbObsInicial.Enabled = false;
            this.rtbObsInicial.Location = new System.Drawing.Point(152, 363);
            this.rtbObsInicial.Name = "rtbObsInicial";
            this.rtbObsInicial.Size = new System.Drawing.Size(565, 59);
            this.rtbObsInicial.TabIndex = 34;
            this.rtbObsInicial.Text = "";
            // 
            // lbNomeDescricao
            // 
            this.lbNomeDescricao.AutoSize = true;
            this.lbNomeDescricao.Location = new System.Drawing.Point(31, 27);
            this.lbNomeDescricao.Name = "lbNomeDescricao";
            this.lbNomeDescricao.Size = new System.Drawing.Size(20, 17);
            this.lbNomeDescricao.TabIndex = 33;
            this.lbNomeDescricao.Text = "...";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(42, 243);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 17);
            this.label2.TabIndex = 32;
            this.label2.Text = "Serviços/Itens";
            // 
            // dtDescricaoOS
            // 
            this.dtDescricaoOS.AllowUserToAddRows = false;
            this.dtDescricaoOS.AllowUserToDeleteRows = false;
            this.dtDescricaoOS.AllowUserToResizeRows = false;
            this.dtDescricaoOS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtDescricaoOS.BackgroundColor = System.Drawing.Color.Ivory;
            this.dtDescricaoOS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtDescricaoOS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dtDescricaoOS.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtDescricaoOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtDescricaoOS.DefaultCellStyle = dataGridViewCellStyle5;
            this.dtDescricaoOS.Location = new System.Drawing.Point(34, 263);
            this.dtDescricaoOS.MultiSelect = false;
            this.dtDescricaoOS.Name = "dtDescricaoOS";
            this.dtDescricaoOS.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtDescricaoOS.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dtDescricaoOS.RowHeadersVisible = false;
            this.dtDescricaoOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtDescricaoOS.Size = new System.Drawing.Size(683, 93);
            this.dtDescricaoOS.StandardTab = true;
            this.dtDescricaoOS.TabIndex = 31;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbNumSerie);
            this.groupBox1.Controls.Add(this.tbMarca);
            this.groupBox1.Controls.Add(this.tbModelo);
            this.groupBox1.Controls.Add(this.tbEquipamento);
            this.groupBox1.Location = new System.Drawing.Point(34, 69);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(683, 116);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 17);
            this.label5.TabIndex = 1;
            this.label5.Text = "Equipamento";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 17);
            this.label4.TabIndex = 1;
            this.label4.Text = "Num. de Série";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(478, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Modelo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Constantia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(276, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "Marca";
            // 
            // tbNumSerie
            // 
            this.tbNumSerie.Enabled = false;
            this.tbNumSerie.Location = new System.Drawing.Point(10, 82);
            this.tbNumSerie.Name = "tbNumSerie";
            this.tbNumSerie.Size = new System.Drawing.Size(263, 24);
            this.tbNumSerie.TabIndex = 0;
            // 
            // tbMarca
            // 
            this.tbMarca.Enabled = false;
            this.tbMarca.Location = new System.Drawing.Point(279, 38);
            this.tbMarca.Name = "tbMarca";
            this.tbMarca.Size = new System.Drawing.Size(196, 24);
            this.tbMarca.TabIndex = 0;
            // 
            // tbModelo
            // 
            this.tbModelo.Enabled = false;
            this.tbModelo.Location = new System.Drawing.Point(481, 38);
            this.tbModelo.Name = "tbModelo";
            this.tbModelo.Size = new System.Drawing.Size(194, 24);
            this.tbModelo.TabIndex = 0;
            // 
            // tbEquipamento
            // 
            this.tbEquipamento.Enabled = false;
            this.tbEquipamento.Location = new System.Drawing.Point(10, 38);
            this.tbEquipamento.Name = "tbEquipamento";
            this.tbEquipamento.Size = new System.Drawing.Size(263, 24);
            this.tbEquipamento.TabIndex = 0;
            // 
            // fcaCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(791, 600);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fcaCliente";
            this.Load += new System.EventHandler(this.fcaCliente_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtClientes)).EndInit();
            this.panel1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtOS)).EndInit();
            this.btnImpOrcamento.ResumeLayout(false);
            this.btnImpOrcamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtDescricaoOS)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.TextBox tbCel;
        private System.Windows.Forms.TextBox tbFone;
        public System.Windows.Forms.DataGridView dtClientes;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.TextBox tbCep;
        private System.Windows.Forms.TextBox tbCidade;
        private System.Windows.Forms.TextBox tbCpf;
        private System.Windows.Forms.TextBox tbBairro;
        private System.Windows.Forms.TextBox tbEndereco;
        private System.Windows.Forms.TextBox tbNome;
        private System.Windows.Forms.TextBox tbId;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button btnExcluir;
        public System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGravar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dtOS;
        private System.Windows.Forms.Label lbNomeCliente;
        private System.Windows.Forms.TabPage btnImpOrcamento;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RichTextBox rtbCheckList;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox rtbParecer;
        private System.Windows.Forms.RichTextBox rtbObsInicial;
        private System.Windows.Forms.Label lbNomeDescricao;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dtDescricaoOS;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbNumSerie;
        private System.Windows.Forms.TextBox tbMarca;
        private System.Windows.Forms.TextBox tbModelo;
        private System.Windows.Forms.TextBox tbEquipamento;
    }
}