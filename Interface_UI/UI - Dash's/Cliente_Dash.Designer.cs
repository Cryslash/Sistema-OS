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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.tbCep = new System.Windows.Forms.MaskedTextBox();
            this.tbCpf = new System.Windows.Forms.MaskedTextBox();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGravar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbCad = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.tbFone2 = new System.Windows.Forms.MaskedTextBox();
            this.tbFone = new System.Windows.Forms.MaskedTextBox();
            this.tbNumero = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.dtClientes = new System.Windows.Forms.DataGridView();
            this.cbEstado = new System.Windows.Forms.ComboBox();
            this.tbCidade = new System.Windows.Forms.TextBox();
            this.tbBairro = new System.Windows.Forms.TextBox();
            this.tbEndereco = new System.Windows.Forms.TextBox();
            this.tbNome = new System.Windows.Forms.TextBox();
            this.tbId = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbOS = new System.Windows.Forms.TabPage();
            this.dtOS = new System.Windows.Forms.DataGridView();
            this.lbNomeCliente = new System.Windows.Forms.Label();
            this.tbDesc = new System.Windows.Forms.TabPage();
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
            this.tbCad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtClientes)).BeginInit();
            this.panel1.SuspendLayout();
            this.tbOS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtOS)).BeginInit();
            this.tbDesc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtDescricaoOS)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbCep
            // 
            this.tbCep.BackColor = System.Drawing.Color.LightYellow;
            this.tbCep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbCep.Enabled = false;
            this.tbCep.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCep.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCep.Location = new System.Drawing.Point(32, 138);
            this.tbCep.Name = "tbCep";
            this.tbCep.Size = new System.Drawing.Size(261, 24);
            this.tbCep.TabIndex = 19;
            this.tbCep.Text = " cep";
            this.toolTip1.SetToolTip(this.tbCep, "cep");
            this.tbCep.Enter += new System.EventHandler(this.TbCep_Enter);
            this.tbCep.Leave += new System.EventHandler(this.TbCep_Leave);
            // 
            // tbCpf
            // 
            this.tbCpf.BackColor = System.Drawing.Color.LightYellow;
            this.tbCpf.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbCpf.Enabled = false;
            this.tbCpf.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCpf.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCpf.Location = new System.Drawing.Point(896, 108);
            this.tbCpf.Name = "tbCpf";
            this.tbCpf.Size = new System.Drawing.Size(206, 24);
            this.tbCpf.TabIndex = 18;
            this.tbCpf.Text = " cpf /cnpj";
            this.toolTip1.SetToolTip(this.tbCpf, "cpf/cnpj");
            this.tbCpf.Enter += new System.EventHandler(this.TbCpf_Enter);
            this.tbCpf.Leave += new System.EventHandler(this.TbCpf_Leave);
            // 
            // btnNovo
            // 
            this.btnNovo.BackColor = System.Drawing.Color.Crimson;
            this.btnNovo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.ForeColor = System.Drawing.Color.White;
            this.btnNovo.Image = ((System.Drawing.Image)(resources.GetObject("btnNovo.Image")));
            this.btnNovo.Location = new System.Drawing.Point(15, 3);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(76, 52);
            this.btnNovo.TabIndex = 11;
            this.toolTip1.SetToolTip(this.btnNovo, "Novo");
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Crimson;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Enabled = false;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.Location = new System.Drawing.Point(234, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(76, 52);
            this.btnCancelar.TabIndex = 13;
            this.toolTip1.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.BackColor = System.Drawing.Color.Crimson;
            this.btnGravar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGravar.Enabled = false;
            this.btnGravar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnGravar.FlatAppearance.BorderSize = 0;
            this.btnGravar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnGravar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGravar.Image = ((System.Drawing.Image)(resources.GetObject("btnGravar.Image")));
            this.btnGravar.Location = new System.Drawing.Point(137, 2);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(76, 52);
            this.btnGravar.TabIndex = 12;
            this.toolTip1.SetToolTip(this.btnGravar, "Confirmar");
            this.btnGravar.UseVisualStyleBackColor = false;
            this.btnGravar.Click += new System.EventHandler(this.BtnGravar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditar.BackColor = System.Drawing.Color.Crimson;
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.Enabled = false;
            this.btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Image = ((System.Drawing.Image)(resources.GetObject("btnEditar.Image")));
            this.btnEditar.Location = new System.Drawing.Point(423, 3);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(76, 52);
            this.btnEditar.TabIndex = 14;
            this.toolTip1.SetToolTip(this.btnEditar, "Editar");
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcluir.BackColor = System.Drawing.Color.Crimson;
            this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.Enabled = false;
            this.btnExcluir.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Image = ((System.Drawing.Image)(resources.GetObject("btnExcluir.Image")));
            this.btnExcluir.Location = new System.Drawing.Point(515, 2);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(76, 52);
            this.btnExcluir.TabIndex = 15;
            this.toolTip1.SetToolTip(this.btnExcluir, "Excluir");
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1171, 60);
            this.panel2.TabIndex = 17;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbCad);
            this.tabControl1.Controls.Add(this.tbOS);
            this.tabControl1.Controls.Add(this.tbDesc);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1171, 708);
            this.tabControl1.TabIndex = 18;
            // 
            // tbCad
            // 
            this.tbCad.Controls.Add(this.label10);
            this.tbCad.Controls.Add(this.tbFone2);
            this.tbCad.Controls.Add(this.tbFone);
            this.tbCad.Controls.Add(this.tbCpf);
            this.tbCad.Controls.Add(this.tbCep);
            this.tbCad.Controls.Add(this.tbNumero);
            this.tbCad.Controls.Add(this.label1);
            this.tbCad.Controls.Add(this.tbEmail);
            this.tbCad.Controls.Add(this.dtClientes);
            this.tbCad.Controls.Add(this.cbEstado);
            this.tbCad.Controls.Add(this.tbCidade);
            this.tbCad.Controls.Add(this.tbBairro);
            this.tbCad.Controls.Add(this.tbEndereco);
            this.tbCad.Controls.Add(this.tbNome);
            this.tbCad.Controls.Add(this.tbId);
            this.tbCad.Controls.Add(this.panel1);
            this.tbCad.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.tbCad.Location = new System.Drawing.Point(4, 28);
            this.tbCad.Name = "tbCad";
            this.tbCad.Padding = new System.Windows.Forms.Padding(3);
            this.tbCad.Size = new System.Drawing.Size(1163, 676);
            this.tbCad.TabIndex = 0;
            this.tbCad.Text = "Cadastrar/Editar";
            this.tbCad.UseVisualStyleBackColor = true;
            this.tbCad.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabPage1_MouseClick);
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(98, 600);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(450, 19);
            this.label10.TabIndex = 30;
            this.label10.Text = "F2 - Novo     F3 - Confirmar     F4 - Cancelar     F5 - Editar     F6 - Excluir";
            // 
            // tbFone2
            // 
            this.tbFone2.BackColor = System.Drawing.Color.LightYellow;
            this.tbFone2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbFone2.Enabled = false;
            this.tbFone2.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFone2.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbFone2.Location = new System.Drawing.Point(211, 198);
            this.tbFone2.Name = "tbFone2";
            this.tbFone2.Size = new System.Drawing.Size(172, 24);
            this.tbFone2.TabIndex = 26;
            this.tbFone2.Text = " fone 2";
            this.tbFone2.Enter += new System.EventHandler(this.TbFone2_Enter);
            this.tbFone2.Leave += new System.EventHandler(this.TbFone2_Leave);
            // 
            // tbFone
            // 
            this.tbFone.BackColor = System.Drawing.Color.LightYellow;
            this.tbFone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbFone.Enabled = false;
            this.tbFone.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFone.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbFone.Location = new System.Drawing.Point(32, 198);
            this.tbFone.Name = "tbFone";
            this.tbFone.Size = new System.Drawing.Size(172, 24);
            this.tbFone.TabIndex = 25;
            this.tbFone.Text = " fone*";
            this.tbFone.Enter += new System.EventHandler(this.TbFone_Enter);
            this.tbFone.Leave += new System.EventHandler(this.TbFone_Leave);
            // 
            // tbNumero
            // 
            this.tbNumero.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbNumero.BackColor = System.Drawing.Color.LightYellow;
            this.tbNumero.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNumero.Enabled = false;
            this.tbNumero.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNumero.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbNumero.Location = new System.Drawing.Point(998, 138);
            this.tbNumero.Name = "tbNumero";
            this.tbNumero.Size = new System.Drawing.Size(104, 24);
            this.tbNumero.TabIndex = 21;
            this.tbNumero.Text = " nº";
            this.tbNumero.Enter += new System.EventHandler(this.TbNumero_Enter);
            this.tbNumero.Leave += new System.EventHandler(this.TbNumero_Leave);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(955, 600);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 19);
            this.label1.TabIndex = 29;
            this.label1.Text = "* Campos Obrigatórios.";
            // 
            // tbEmail
            // 
            this.tbEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbEmail.BackColor = System.Drawing.Color.LightYellow;
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbEmail.Enabled = false;
            this.tbEmail.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEmail.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbEmail.Location = new System.Drawing.Point(390, 198);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(712, 24);
            this.tbEmail.TabIndex = 27;
            this.tbEmail.Text = " e-mail";
            this.tbEmail.Enter += new System.EventHandler(this.TbEmail_Enter);
            this.tbEmail.Leave += new System.EventHandler(this.TbEmail_Leave);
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtClientes.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtClientes.EnableHeadersVisualStyles = false;
            this.dtClientes.Location = new System.Drawing.Point(32, 246);
            this.dtClientes.MultiSelect = false;
            this.dtClientes.Name = "dtClientes";
            this.dtClientes.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtClientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtClientes.RowHeadersVisible = false;
            this.dtClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtClientes.Size = new System.Drawing.Size(1070, 342);
            this.dtClientes.StandardTab = true;
            this.dtClientes.TabIndex = 28;
            this.dtClientes.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtClientes_RowEnter);
            this.dtClientes.Click += new System.EventHandler(this.dtClientes_Click);
            this.dtClientes.DoubleClick += new System.EventHandler(this.dtClientes_DoubleClick);
            // 
            // cbEstado
            // 
            this.cbEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbEstado.BackColor = System.Drawing.Color.LightYellow;
            this.cbEstado.Enabled = false;
            this.cbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbEstado.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.cbEstado.Location = new System.Drawing.Point(998, 166);
            this.cbEstado.MaxLength = 2;
            this.cbEstado.Name = "cbEstado";
            this.cbEstado.Size = new System.Drawing.Size(104, 27);
            this.cbEstado.TabIndex = 24;
            this.cbEstado.Text = " uf";
            this.cbEstado.Enter += new System.EventHandler(this.cbEstado_Enter);
            this.cbEstado.Leave += new System.EventHandler(this.cbEstado_Leave);
            // 
            // tbCidade
            // 
            this.tbCidade.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCidade.BackColor = System.Drawing.Color.LightYellow;
            this.tbCidade.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbCidade.Enabled = false;
            this.tbCidade.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCidade.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbCidade.Location = new System.Drawing.Point(411, 168);
            this.tbCidade.Name = "tbCidade";
            this.tbCidade.Size = new System.Drawing.Size(581, 24);
            this.tbCidade.TabIndex = 23;
            this.tbCidade.Text = " cidade";
            this.tbCidade.Enter += new System.EventHandler(this.TbCidade_Enter);
            this.tbCidade.Leave += new System.EventHandler(this.TbCidade_Leave);
            // 
            // tbBairro
            // 
            this.tbBairro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbBairro.BackColor = System.Drawing.Color.LightYellow;
            this.tbBairro.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbBairro.Enabled = false;
            this.tbBairro.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBairro.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbBairro.Location = new System.Drawing.Point(32, 168);
            this.tbBairro.Name = "tbBairro";
            this.tbBairro.Size = new System.Drawing.Size(373, 24);
            this.tbBairro.TabIndex = 22;
            this.tbBairro.Text = " bairro";
            this.tbBairro.Enter += new System.EventHandler(this.TbBairro_Enter);
            this.tbBairro.Leave += new System.EventHandler(this.TbBairro_Leave);
            // 
            // tbEndereco
            // 
            this.tbEndereco.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbEndereco.BackColor = System.Drawing.Color.LightYellow;
            this.tbEndereco.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbEndereco.Enabled = false;
            this.tbEndereco.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEndereco.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbEndereco.Location = new System.Drawing.Point(299, 138);
            this.tbEndereco.Name = "tbEndereco";
            this.tbEndereco.Size = new System.Drawing.Size(693, 24);
            this.tbEndereco.TabIndex = 20;
            this.tbEndereco.Text = " rua";
            this.tbEndereco.Enter += new System.EventHandler(this.TbEndereco_Enter);
            this.tbEndereco.Leave += new System.EventHandler(this.TbEndereco_Leave);
            // 
            // tbNome
            // 
            this.tbNome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbNome.BackColor = System.Drawing.Color.LightYellow;
            this.tbNome.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbNome.Enabled = false;
            this.tbNome.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNome.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbNome.Location = new System.Drawing.Point(105, 108);
            this.tbNome.Name = "tbNome";
            this.tbNome.Size = new System.Drawing.Size(785, 24);
            this.tbNome.TabIndex = 17;
            this.tbNome.Text = " nome*";
            this.tbNome.Enter += new System.EventHandler(this.TbNome_Enter);
            this.tbNome.Leave += new System.EventHandler(this.TbNome_Leave);
            // 
            // tbId
            // 
            this.tbId.BackColor = System.Drawing.Color.LightYellow;
            this.tbId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbId.Enabled = false;
            this.tbId.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbId.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbId.Location = new System.Drawing.Point(32, 108);
            this.tbId.Name = "tbId";
            this.tbId.Size = new System.Drawing.Size(67, 24);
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
            this.panel1.Location = new System.Drawing.Point(101, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(609, 56);
            this.panel1.TabIndex = 28;
            // 
            // tbOS
            // 
            this.tbOS.Controls.Add(this.dtOS);
            this.tbOS.Controls.Add(this.lbNomeCliente);
            this.tbOS.Location = new System.Drawing.Point(4, 28);
            this.tbOS.Name = "tbOS";
            this.tbOS.Padding = new System.Windows.Forms.Padding(3);
            this.tbOS.Size = new System.Drawing.Size(1163, 676);
            this.tbOS.TabIndex = 1;
            this.tbOS.Text = "OS/Cliente";
            this.tbOS.UseVisualStyleBackColor = true;
            this.tbOS.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabPage2_MouseClick);
            // 
            // dtOS
            // 
            this.dtOS.AllowUserToAddRows = false;
            this.dtOS.AllowUserToDeleteRows = false;
            this.dtOS.AllowUserToResizeRows = false;
            this.dtOS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtOS.BackgroundColor = System.Drawing.Color.White;
            this.dtOS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtOS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dtOS.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtOS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtOS.DefaultCellStyle = dataGridViewCellStyle5;
            this.dtOS.EnableHeadersVisualStyles = false;
            this.dtOS.Location = new System.Drawing.Point(34, 95);
            this.dtOS.MultiSelect = false;
            this.dtOS.Name = "dtOS";
            this.dtOS.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtOS.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dtOS.RowHeadersVisible = false;
            this.dtOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtOS.Size = new System.Drawing.Size(1061, 532);
            this.dtOS.StandardTab = true;
            this.dtOS.TabIndex = 30;
            this.dtOS.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtOS_RowEnter);
            this.dtOS.Click += new System.EventHandler(this.dtOS_Click);
            this.dtOS.DoubleClick += new System.EventHandler(this.dtOS_DoubleClick);
            // 
            // lbNomeCliente
            // 
            this.lbNomeCliente.AutoSize = true;
            this.lbNomeCliente.Font = new System.Drawing.Font("Candara", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomeCliente.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbNomeCliente.Location = new System.Drawing.Point(31, 33);
            this.lbNomeCliente.Name = "lbNomeCliente";
            this.lbNomeCliente.Size = new System.Drawing.Size(36, 36);
            this.lbNomeCliente.TabIndex = 29;
            this.lbNomeCliente.Text = "...";
            // 
            // tbDesc
            // 
            this.tbDesc.Controls.Add(this.label9);
            this.tbDesc.Controls.Add(this.rtbCheckList);
            this.tbDesc.Controls.Add(this.label8);
            this.tbDesc.Controls.Add(this.label7);
            this.tbDesc.Controls.Add(this.rtbParecer);
            this.tbDesc.Controls.Add(this.rtbObsInicial);
            this.tbDesc.Controls.Add(this.lbNomeDescricao);
            this.tbDesc.Controls.Add(this.label2);
            this.tbDesc.Controls.Add(this.dtDescricaoOS);
            this.tbDesc.Controls.Add(this.groupBox1);
            this.tbDesc.Location = new System.Drawing.Point(4, 28);
            this.tbDesc.Name = "tbDesc";
            this.tbDesc.Padding = new System.Windows.Forms.Padding(3);
            this.tbDesc.Size = new System.Drawing.Size(1163, 676);
            this.tbDesc.TabIndex = 2;
            this.tbDesc.Text = "Descrição/OS";
            this.tbDesc.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(42, 241);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 19);
            this.label9.TabIndex = 39;
            this.label9.Text = "Check List";
            // 
            // rtbCheckList
            // 
            this.rtbCheckList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbCheckList.Enabled = false;
            this.rtbCheckList.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbCheckList.Location = new System.Drawing.Point(44, 260);
            this.rtbCheckList.Name = "rtbCheckList";
            this.rtbCheckList.Size = new System.Drawing.Size(665, 66);
            this.rtbCheckList.TabIndex = 38;
            this.rtbCheckList.Text = "";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label8.Location = new System.Drawing.Point(42, 591);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(114, 19);
            this.label8.TabIndex = 37;
            this.label8.Text = "Parecer Técnico";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Location = new System.Drawing.Point(62, 529);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 19);
            this.label7.TabIndex = 36;
            this.label7.Text = "Obs. Iniciais";
            // 
            // rtbParecer
            // 
            this.rtbParecer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbParecer.Enabled = false;
            this.rtbParecer.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbParecer.Location = new System.Drawing.Point(163, 572);
            this.rtbParecer.Name = "rtbParecer";
            this.rtbParecer.Size = new System.Drawing.Size(565, 59);
            this.rtbParecer.TabIndex = 35;
            this.rtbParecer.Text = "";
            // 
            // rtbObsInicial
            // 
            this.rtbObsInicial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbObsInicial.Enabled = false;
            this.rtbObsInicial.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbObsInicial.Location = new System.Drawing.Point(163, 508);
            this.rtbObsInicial.Name = "rtbObsInicial";
            this.rtbObsInicial.Size = new System.Drawing.Size(565, 59);
            this.rtbObsInicial.TabIndex = 34;
            this.rtbObsInicial.Text = "";
            // 
            // lbNomeDescricao
            // 
            this.lbNomeDescricao.AutoSize = true;
            this.lbNomeDescricao.Font = new System.Drawing.Font("Candara", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomeDescricao.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbNomeDescricao.Location = new System.Drawing.Point(31, 33);
            this.lbNomeDescricao.Name = "lbNomeDescricao";
            this.lbNomeDescricao.Size = new System.Drawing.Size(36, 36);
            this.lbNomeDescricao.TabIndex = 33;
            this.lbNomeDescricao.Text = "...";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(42, 337);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 19);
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
            this.dtDescricaoOS.BackgroundColor = System.Drawing.Color.White;
            this.dtDescricaoOS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtDescricaoOS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dtDescricaoOS.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtDescricaoOS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dtDescricaoOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.ControlDarkDark;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtDescricaoOS.DefaultCellStyle = dataGridViewCellStyle8;
            this.dtDescricaoOS.EnableHeadersVisualStyles = false;
            this.dtDescricaoOS.Location = new System.Drawing.Point(34, 357);
            this.dtDescricaoOS.MultiSelect = false;
            this.dtDescricaoOS.Name = "dtDescricaoOS";
            this.dtDescricaoOS.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtDescricaoOS.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dtDescricaoOS.RowHeadersVisible = false;
            this.dtDescricaoOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtDescricaoOS.Size = new System.Drawing.Size(1063, 144);
            this.dtDescricaoOS.StandardTab = true;
            this.dtDescricaoOS.TabIndex = 31;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbNumSerie);
            this.groupBox1.Controls.Add(this.tbMarca);
            this.groupBox1.Controls.Add(this.tbModelo);
            this.groupBox1.Controls.Add(this.tbEquipamento);
            this.groupBox1.Location = new System.Drawing.Point(34, 86);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(683, 152);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(7, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 19);
            this.label5.TabIndex = 1;
            this.label5.Text = "Equipamento";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(7, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 19);
            this.label4.TabIndex = 1;
            this.label4.Text = "Num. de Série";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(478, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 19);
            this.label6.TabIndex = 1;
            this.label6.Text = "Modelo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(276, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Marca";
            // 
            // tbNumSerie
            // 
            this.tbNumSerie.Enabled = false;
            this.tbNumSerie.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNumSerie.Location = new System.Drawing.Point(10, 104);
            this.tbNumSerie.Name = "tbNumSerie";
            this.tbNumSerie.Size = new System.Drawing.Size(263, 31);
            this.tbNumSerie.TabIndex = 0;
            // 
            // tbMarca
            // 
            this.tbMarca.Enabled = false;
            this.tbMarca.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMarca.Location = new System.Drawing.Point(279, 46);
            this.tbMarca.Name = "tbMarca";
            this.tbMarca.Size = new System.Drawing.Size(196, 31);
            this.tbMarca.TabIndex = 0;
            // 
            // tbModelo
            // 
            this.tbModelo.Enabled = false;
            this.tbModelo.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbModelo.Location = new System.Drawing.Point(481, 46);
            this.tbModelo.Name = "tbModelo";
            this.tbModelo.Size = new System.Drawing.Size(194, 31);
            this.tbModelo.TabIndex = 0;
            // 
            // tbEquipamento
            // 
            this.tbEquipamento.Enabled = false;
            this.tbEquipamento.Font = new System.Drawing.Font("Candara", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEquipamento.Location = new System.Drawing.Point(10, 46);
            this.tbEquipamento.Name = "tbEquipamento";
            this.tbEquipamento.Size = new System.Drawing.Size(263, 31);
            this.tbEquipamento.TabIndex = 0;
            // 
            // fcaCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1171, 768);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "fcaCliente";
            this.Load += new System.EventHandler(this.fcaCliente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.fcaCliente_KeyDown);
            this.tabControl1.ResumeLayout(false);
            this.tbCad.ResumeLayout(false);
            this.tbCad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtClientes)).EndInit();
            this.panel1.ResumeLayout(false);
            this.tbOS.ResumeLayout(false);
            this.tbOS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtOS)).EndInit();
            this.tbDesc.ResumeLayout(false);
            this.tbDesc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtDescricaoOS)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbCad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbEmail;
        public System.Windows.Forms.DataGridView dtClientes;
        private System.Windows.Forms.ComboBox cbEstado;
        private System.Windows.Forms.TextBox tbCidade;
        private System.Windows.Forms.TextBox tbBairro;
        private System.Windows.Forms.TextBox tbEndereco;
        private System.Windows.Forms.TextBox tbNome;
        private System.Windows.Forms.TextBox tbId;
        private System.Windows.Forms.TabPage tbOS;
        private System.Windows.Forms.DataGridView dtOS;
        private System.Windows.Forms.Label lbNomeCliente;
        private System.Windows.Forms.TabPage tbDesc;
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
        private System.Windows.Forms.TextBox tbNumero;
        private System.Windows.Forms.MaskedTextBox tbCep;
        private System.Windows.Forms.MaskedTextBox tbCpf;
        private System.Windows.Forms.MaskedTextBox tbFone;
        private System.Windows.Forms.MaskedTextBox tbFone2;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button btnExcluir;
        public System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGravar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnNovo;
    }
}