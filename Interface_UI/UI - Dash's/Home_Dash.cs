using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Interface_UI
{
    public partial class Home_Dash : Form
    {
        public fPrincipal fprincipal = null;

        public Home_Dash()
        {            
            InitializeComponent();            
        }
        //Carrega o valor do painel.
        public string Painel_Resumo_Aberto()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_AbertoDAL());
            return s;
        }
        //Carrega o valor do painel.
        public string Painel_Aguardando_Aprovacao()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Aguardando_AprovacaoDAL());
            return s;
        }
        //Carrega o valor do painel.
        public string Painel_Orcamento_Aprovado()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Orcamento_AprovadoDAL());
            return s;
        }
        //Carrega o valor do painel.
        public string Painel_Em_Conserto()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Em_ConsertoDAL());
            return s;
        }
        public string Painel_A_Retirar()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_A_RetirarDAL());
            return s;
        }
        //Carrega os valores dos paineis.
        public void Atualizar_Paineis()
        {
            lblAberto.Text = Painel_Resumo_Aberto();
            lblOrcamentoAprovado.Text = Painel_Orcamento_Aprovado();
            lblEm_Conserto.Text = Painel_Em_Conserto();
            lblAprovacao.Text = Painel_Aguardando_Aprovacao();
            lblRetirar.Text = Painel_A_Retirar();
        }
        //Função para coletar os paineis.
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
        //Função para Mudar as cores dos paineis.
        private void changeColor(Object sender)
        {
            Panel pn = sender as Panel;
            TurnOffColors();

            var listPanels = GetAllControls<Panel>(this);
            foreach (Panel p in listPanels)
            {
                if (p.Name == pn.Name)
                {
                    if (pn.Name == "pRed")
                    {
                        p.BackColor = Color.FromArgb(242,82,68);
                        lblNomeAberto.ForeColor = Color.White;
                        lblAberto.ForeColor = Color.White;
                        picAberto.Image = imgsBrancas.Images[0];
                    }
                    if (pn.Name == "pOrange")
                    {
                        p.BackColor = Color.FromArgb(250,151,75);
                        lblNomeAprovacao.ForeColor = Color.White;
                        lblAprovacao.ForeColor = Color.White;
                        picAguardando.Image = imgsBrancas.Images[1];
                    }
                    if (pn.Name == "pYellow")
                    {
                        p.BackColor = Color.FromArgb(250,218,75);
                        lblNomeOrcamento.ForeColor = Color.White;
                        lblOrcamentoAprovado.ForeColor = Color.White;
                        picAprovado.Image = imgsBrancas.Images[2];
                    }
                    if (pn.Name == "pGreen")
                    {
                        p.BackColor = Color.FromArgb(101,199,142);
                        lblNomeExecucao.ForeColor = Color.White;
                        lblEm_Conserto.ForeColor = Color.White;
                        picServico.Image = imgsBrancas.Images[3];
                    }
                    if (pn.Name == "pGray")
                    {
                        p.BackColor = Color.FromArgb(147,147,147);
                        lblNomeRetirar.ForeColor = Color.White;
                        lblRetirar.ForeColor = Color.White;
                        picRetirar.Image = imgsBrancas.Images[4];
                    }
                }
            }
        }
        //Função para "Apagar" as cores dos paineis.
        private void TurnOffColors()
        {
            pRed.BackColor = Color.FromArgb(237, 237, 237);
            lblNomeAberto.ForeColor = Color.FromArgb(242,82,68);
            lblAberto.ForeColor = Color.FromArgb(242, 82, 68);
            picAberto.Image = imgsCores.Images[0];

            pOrange.BackColor = Color.FromArgb(237, 237, 237);
            lblNomeAprovacao.ForeColor = Color.FromArgb(250, 151, 75);
            lblAprovacao.ForeColor = Color.FromArgb(250, 151, 75);
            picAguardando.Image = imgsCores.Images[1];

            pYellow.BackColor = Color.FromArgb(237, 237, 237);
            lblNomeOrcamento.ForeColor = Color.FromArgb(250, 218, 75);
            lblOrcamentoAprovado.ForeColor = Color.FromArgb(250, 218, 75);
            picAprovado.Image = imgsCores.Images[2];

            pGreen.BackColor = Color.FromArgb(237, 237, 237);
            lblNomeExecucao.ForeColor = Color.FromArgb(111, 199, 142);
            lblEm_Conserto.ForeColor = Color.FromArgb(111, 199, 142);
            picServico.Image = imgsCores.Images[3];

            pGray.BackColor = Color.FromArgb(237, 237, 237);
            lblNomeRetirar.ForeColor = Color.FromArgb(147, 147, 147);
            lblRetirar.ForeColor = Color.FromArgb(147, 147, 147);
            picRetirar.Image = imgsCores.Images[4];
        }
        //Função para "Ascender" as cores dos paineis.
        private void TurnOnColors()
        {
            pRed.BackColor = Color.FromArgb(242, 82, 68);
            lblNomeAberto.ForeColor = Color.FromArgb(237, 237, 237);
            lblAberto.ForeColor = Color.FromArgb(237, 237, 237);
            picAberto.Image = imgsBrancas.Images[0];

            pOrange.BackColor = Color.FromArgb(250, 151, 75);
            lblNomeAprovacao.ForeColor = Color.FromArgb(237, 237, 237);
            lblAprovacao.ForeColor = Color.FromArgb(237, 237, 237);
            picAguardando.Image = imgsBrancas.Images[1];

            pYellow.BackColor = Color.FromArgb(250, 218, 75);
            lblNomeOrcamento.ForeColor = Color.FromArgb(237, 237, 237);
            lblOrcamentoAprovado.ForeColor = Color.FromArgb(237, 237, 237);
            picAprovado.Image = imgsBrancas.Images[2];

            pGreen.BackColor = Color.FromArgb(111, 199, 142);
            lblNomeExecucao.ForeColor = Color.FromArgb(237, 237, 237);
            lblEm_Conserto.ForeColor = Color.FromArgb(237, 237, 237);
            picServico.Image = imgsBrancas.Images[3];            
        }

        private void ckbPaineis_CheckedChanged(object sender, EventArgs e)
        {
            if (fprincipal.lblNivel.Text == "padrão")
            { 
                if (ckbPaineis.Checked == true)
                    MostrarTodosPaineis();                             
                if (ckbPaineis.Checked == false)
                    MostrarPaineisBalcao();
            }
            if (fprincipal.lblNivel.Text == "técnico")
            {
                if (ckbPaineis.Checked == true)
                    MostrarTodosPaineis();
                if (ckbPaineis.Checked == false)
                    MostrarPaineisLab();
            }
        }

        //Mostrar os paineis do Balcão.
        //Nível padrão.
        private void MostrarPaineisBalcao()
        {
            panel1.Visible = false;
            pRed.Visible = false;

            panel4.Visible = true;
            pOrange.Visible = true;

            panel2.Visible = false;
            pYellow.Visible = false;

            panel3.Visible = true;
            pGreen.Visible = true;
            panel3.Location = new Point(499, 81);
            pGreen.Location = new Point(503, 85);

            panel5.Visible = true;
            pGray.Visible = true;
            panel5.Location = new Point(686, 81);
            pGray.Location = new Point(690, 85);
        }
        //Mostrar os paineis do Laboratório tecnico.
        //Nível = técnico.
        private void MostrarPaineisLab()
        {
            panel1.Visible = true;
            pRed.Visible = true;
            panel1.Location = new Point(313, 81);
            pRed.Location = new Point(317, 85);

            panel4.Visible = false;
            pOrange.Visible = false;

            panel2.Visible = true;
            pYellow.Visible = true;
            panel2.Location = new Point(499, 81);
            pYellow.Location = new Point(503, 85);

            panel3.Visible = true;
            pGreen.Visible = true;
            panel3.Location = new Point(686, 81);
            pGreen.Location = new Point(690, 85);

            panel5.Visible = false;
            pGray.Visible = false;
        }
        //Mostrar todos os paineis.
        private void MostrarTodosPaineis()
        {
            panel1.Visible = true;
            pRed.Visible = true;
            panel1.Location = new Point(128, 81);
            pRed.Location = new Point(132, 85);

            panel4.Visible = true;
            pOrange.Visible = true;
            panel4.Location = new Point(313, 81);
            pOrange.Location = new Point(317, 85);

            panel2.Visible = true;
            pYellow.Visible = true;
            panel2.Location = new Point(499, 81);
            pYellow.Location = new Point(503, 85);

            panel3.Visible = true;
            pGreen.Visible = true;
            panel3.Location = new Point(686, 81);
            pGreen.Location = new Point(690, 85);

            panel5.Visible = true;
            pGray.Visible = true;
            panel5.Location = new Point(870, 81);
            pGray.Location = new Point(874, 85);
        }

        private void Home_Dash_Load(object sender, EventArgs e)
        {
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            //Carrega os valores dos paineis.
            Atualizar_Paineis();
            //Preenche a datatable Resumo com as informações do banco de dados.
            dtResumo.DataSource = hdBLL.Encher_Tabela_Resumo_DAL();
            //dtResumo.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dtResumo.Columns[0].Width = 75; // id
            dtResumo.Columns[1].Width = 130; // data/hora            
            dtResumo.Columns[2].Width = 210; // nome
            dtResumo.Columns[3].Width = 130; // equipamento
            dtResumo.Columns[4].Width = 375; // observações
            dtResumo.Columns[5].Width = 165; // situação
            dtResumo.ClearSelection();

            if (fprincipal.lblNivel.Text == "padrão")
            {
                MostrarPaineisBalcao();
                ckbPaineis.Visible = true;
            }
            if (fprincipal.lblNivel.Text == "técnico")
            {
                MostrarPaineisLab();
                ckbPaineis.Visible = true;
            }
        }

        public void desabilitar_botoes()
        {
            btnFazer_Orcamento.Enabled = false;
            btnAtualizar_Orcamento.Enabled = false;
            btnFazer_Orcamento.BackColor = Color.FromArgb(147,147,147);
            btnAtualizar_Orcamento.BackColor = Color.FromArgb(147, 147, 147);
            btnFazer_Orcamento.Image = imgsButton.Images[0];
            btnAtualizar_Orcamento.Image = imgsButton.Images[1];
        }
        //Testa se o sexto campo da datatable é "Aberto".
        //Caso seja, abilita o botaão fazer orçamento.
        //Caso não, abilita o botão atualizar.
        private void dtResumo_Click(object sender, EventArgs e)
        {
            if (dtResumo.SelectedRows.Count == 1)
            {
                if (Convert.ToString(dtResumo.SelectedRows[0].Cells[5].Value) == "Aberto")
                {
                    desabilitar_botoes();
                    btnFazer_Orcamento.Enabled = true;
                    btnFazer_Orcamento.BackColor = Color.FromArgb(242,82,68);
                    btnFazer_Orcamento.Image = imgsButton.Images[2];
                }
                if (Convert.ToString(dtResumo.SelectedRows[0].Cells[5].Value) != "Aberto")
                {
                    desabilitar_botoes();
                    btnAtualizar_Orcamento.Enabled = true;
                    btnAtualizar_Orcamento.BackColor = Color.FromArgb(242, 82, 68);
                    btnAtualizar_Orcamento.Image = imgsButton.Images[3];
                }              
            }
        }

        private void Home_Dash_Click(object sender, EventArgs e)
        {
            desabilitar_botoes();
            dtResumo.ClearSelection();
        }

        //Protege contra alteração na data
        private void block()
        {
            SerialKey SK = new SerialKey();

            if (SK.Validator() == false)
            {
                SK.block();
                fprincipal.montarNot("Registro", "Verificamos que você não \npossui uma chave de licen-\nça válida. Contate o supor-\nte para adquiri-la.");
            }
        }

    private void btnFazer_Orcamento_Click(object sender, EventArgs e)
        {
            if (fprincipal.lblUser.Text == "admin")
            {
                MessageBox.Show("O usuário admin não pode ser utilizado para abrir O.S ou orçamentos. Utilize outro usuário para realizar a operação.",
                    "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //Criando e instanciando as classes que serão utilizadas.
                fcaServico instancia_servico = new fcaServico();
                Modelo_Dados_Orcamento orcamento = new Modelo_Dados_Orcamento();
                OS_BLL osBLL = new OS_BLL();

                //Passa os atributos da instancia serviço, que foi criada.
                instancia_servico.Owner = this;
                instancia_servico.TopLevel = false;
                instancia_servico.AutoScroll = true;

                //Esconde a instancia atual da Home Dash.
                this.Hide();

                //Passa a instancia serviço criada para a instancia serviço do formulário principal.
                fprincipal.instancia_servico = instancia_servico;

                //Mostra a instancia serviço na dasharea.
                fprincipal.pDashArea.Controls.Add(instancia_servico);
                instancia_servico.Show();

                //Limpa os itens do combobox cliente.
                instancia_servico.cbCliente.Items.Clear();

                //Carrega os itens do combobox serviços.
                instancia_servico.Encher_CbServicos();

                //Passa o ID da linha selecionada da datatable resumo para a variável.
                int id = Convert.ToInt32(dtResumo.SelectedRows[0].Cells[0].Value);

                //Passa os dados do banco de dados para a classe.
                orcamento = osBLL.Dados_OrcamentoDAL(id);

                //Passa as informações da classe para os campos da instancia_serviço.
                instancia_servico.tbNumeroOS.Text = orcamento.Id.ToString();
                instancia_servico.tbAtendente.Text = orcamento.Atendente;
                instancia_servico.tbData.Text = orcamento.Data.ToString();
                instancia_servico.dtClientes.DataSource = osBLL.Mostrar_NomeCliente_PorIDDAL(orcamento.ClienteId);
                //Mudando o estilo do dropdown da combobox categoria.
                instancia_servico.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;

                instancia_servico.cbCategoria.Text = orcamento.Equipamento.ToString();
                instancia_servico.tbMarca.Text = orcamento.Marca.ToString();
                instancia_servico.tbModelo.Text = orcamento.Modelo.ToString();
                instancia_servico.tbNumeroSerie.Text = orcamento.Sn.ToString();
                instancia_servico.rtbInfoIniciais.Text = orcamento.Obs.ToString();

                //Muda o texto do botão abrirOS para "Reemitir".
                instancia_servico.btnAbrirOS.Text = "Reemitir";

                //Habilita a visualização do botão VoltarHome.
                instancia_servico.btnVoltarHome.Visible = true;

                //Selecionando os Dados no Banco de Dados, "Splitando" e Armazenando-os em Array's.
                string[] itensChkList = orcamento.ChkList.ToString().Split(',');
                instancia_servico.Criar_ChkList();

                //Consultando se os índices das Arrays são iguais aos itens do CHKList, e caso sim, os "Checkando".
                foreach (string c in itensChkList)
                {
                    for (int z = 0; z <= instancia_servico.checkedListBoxEqp.Items.Count - 1; z++)
                    {
                        if (instancia_servico.checkedListBoxEqp.Items[z].ToString() == c)
                            instancia_servico.checkedListBoxEqp.SetItemChecked(z, true);
                    }
                }

                //Ajustando algumas propriedades dos elementos na instancia serviço.
                instancia_servico.cbCliente.Visible = false;
                instancia_servico.cbCategoria.Enabled = false;
                instancia_servico.tbMarca.Enabled = false;
                instancia_servico.tbModelo.Enabled = false;
                instancia_servico.tbNumeroSerie.Enabled = false;
                instancia_servico.rtbInfoIniciais.Enabled = false;
                instancia_servico.btnAvancar_2.Visible = true;
                instancia_servico.tabPage.SelectTab(2);
                instancia_servico.imagem_orcamento.Image = instancia_servico.imagens_verdes.Images[2];
                instancia_servico.imagem_equipamento.Image = instancia_servico.imagens_verdes.Images[1];

                //Formata o campo de desconto "0.00"
                instancia_servico.tbDesconto.Text = "0,00";

                //Passa o nome do Técnico para a instancia serviço.
                instancia_servico.tbNomeTec.Text = fprincipal.lblUser.Text;

                //Passa a instancia fprincipal(criada na home_dash) para a instancia fprincipal da serviço criada.
                instancia_servico.fprincipal = fprincipal;

                //Passa a essa instancia(home_dash) para a instancia serviço criada.
                instancia_servico.home = this;

                //Molda o as opções do checkbox pesquisa no formulário principal.
                fprincipal.Filtro_Pesquisa("servico");

                //Reposiciona o marcador dos botões no formulário principal.
                fprincipal.lbMarcador.Top = fprincipal.btnOS.Top;

                //Protege contra alterações na data.
                block();
            }
        }      

        private void btnAtualizar_Orcamento_Click(object sender, EventArgs e)
        {
            if (fprincipal.lblUser.Text == "admin")
            {
                MessageBox.Show("O usuário admin não pode ser utilizado para abrir O.S ou orçamentos. Utilize outro usuário para realizar a operação.",
                    "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                //Criando e instanciando as classes que serão utilizadas.
                fcaServico instancia_servico = new fcaServico();
                OS_BLL osBLL = new OS_BLL();
                Modelo_Dados_Orcamento orcamento = new Modelo_Dados_Orcamento();

                //Passa os atributos da instancia serviço, que foi criada.
                instancia_servico.Owner = this;
                instancia_servico.TopLevel = false;
                instancia_servico.AutoScroll = true;

                //Esconde a instancia atual da Home Dash.
                this.Hide();

                //Passa a instancia serviço criada para a instancia serviço do formulário principal.
                fprincipal.pDashArea.Controls.Add(instancia_servico);
                instancia_servico.Show();

                //Passa o ID da linha selecionada da datatable resumo para a variável.
                int id = Convert.ToInt32(dtResumo.SelectedRows[0].Cells[0].Value);

                //Passa os dados do banco de dados para a classe.
                orcamento = osBLL.Dados_OrcamentoDAL(id);

                //Passa as informações da classe para os campos da instancia_serviço.
                instancia_servico.tbNumeroOS.Text = orcamento.Id.ToString();
                instancia_servico.tbAtendente.Text = orcamento.Atendente;
                instancia_servico.tbData.Text = orcamento.Data.ToString();
                instancia_servico.dtClientes.DataSource = osBLL.Mostrar_NomeCliente_PorIDDAL(orcamento.ClienteId);
                //Mudando o estilo do dropdown da combobox categoria.
                instancia_servico.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
                instancia_servico.cbCategoria.Text = orcamento.Equipamento.ToString();
                instancia_servico.tbMarca.Text = orcamento.Marca.ToString();
                instancia_servico.tbModelo.Text = orcamento.Modelo.ToString();
                instancia_servico.tbNumeroSerie.Text = orcamento.Sn.ToString();
                instancia_servico.tbDesconto.Text = orcamento.Desconto.ToString();
                instancia_servico.nudConclusao.Value = orcamento.Previsao;
                instancia_servico.tbUltimaAlteracao.Text = orcamento.UltimaAlteracao.ToString();
                instancia_servico.rtbInfoIniciais.Text = orcamento.Obs.ToString();
                instancia_servico.rtbObsTec.Text = osBLL.Texto_OrcamentoDAL(id).ToString();
                instancia_servico.tbNomeTec.Text = orcamento.Tecnico;

                // Selecionando os Dados no Banco de Dados, "Splitando" e Armazenando-os em Array's.
                string[] itensChkList = orcamento.ChkList.ToString().Split(',');
                instancia_servico.Criar_ChkList();
                // Consultando se os índices das Arrays são iguais aos itens do CHKList, e caso sim, os "Checkando".
                foreach (string c in itensChkList)
                {
                    for (int z = 0; z <= instancia_servico.checkedListBoxEqp.Items.Count - 1; z++)
                    {
                        if (instancia_servico.checkedListBoxEqp.Items[z].ToString() == c)
                            instancia_servico.checkedListBoxEqp.SetItemChecked(z, true);
                    }
                }

                //Ajustando algumas propriedades dos elementos na instancia serviço.            
                instancia_servico.cbCliente.Visible = false;
                instancia_servico.cbCategoria.Enabled = false;
                instancia_servico.tbMarca.Enabled = false;
                instancia_servico.tbModelo.Enabled = false;
                instancia_servico.tbNumeroSerie.Enabled = false;
                instancia_servico.rtbInfoIniciais.Enabled = false;
                instancia_servico.btnVoltarHome.Visible = true;
                instancia_servico.btnAbrirOS.Visible = false;
                instancia_servico.btnAvancar_2.Visible = true;
                instancia_servico.btnAvancar3.Visible = true;
                instancia_servico.btnReset.Visible = false;
                instancia_servico.cbServicos.Visible = false;
                instancia_servico.cbItens.Visible = false;
                instancia_servico.label17.Visible = false;
                instancia_servico.label18.Visible = false;
                instancia_servico.cbOrcamento.Visible = false;
                instancia_servico.btnAddServico.Visible = false;
                instancia_servico.btnAddItem.Visible = false;
                instancia_servico.tbDesconto.Enabled = false;
                instancia_servico.lblDesconto.Text = "Desconto Aplicado:";
                instancia_servico.nudConclusao.Enabled = false;
                instancia_servico.rtbObsTec.Enabled = false;
                instancia_servico.btnCancelarOS.Visible = false;

                //Reposicionando algumas elementos na instancia serviço.
                instancia_servico.btnOrcamento.Location = new Point(650, 40);
                instancia_servico.btnOrcamento.TextImageRelation = TextImageRelation.Overlay;
                instancia_servico.dtServicos.Location = new Point(98, 115);
                instancia_servico.dtServicos.Size = new Size(792, 186);
                instancia_servico.ckbEnviarEmail.Location = new Point(855, 45);

                //Limpando e passando dados do banco de dados para o datasource da datatable serviços.
                //instancia_servico.dtServicos.Columns.Clear();
                //instancia_servico.dtServicos.DataSource = osBLL.Encher_Tabela_ServicosDAL(Convert.ToInt32(orcamento.Id));
                DataTable tabela = osBLL.Encher_Tabela_ServicosDAL(Convert.ToInt32(orcamento.Id));

                foreach (DataRow row in tabela.Rows)
                {
                    var codS = row["Cód. S"] == DBNull.Value ? "-" : row["Cód. S"];
                    var codP = row["Cód. P"] == DBNull.Value ? "-" : row["Cód. P"];
                    instancia_servico.dtServicos.Rows.Add(codS, codP, row[2], "R$ " + row[3]);
                }
                instancia_servico.dtServicos.ClearSelection();



                instancia_servico.dtServicos.Columns[2].Width = 450;

                //Variaveis para a soma do valor total.
                Decimal valor = 0;
                int i = 0;

                //Somando o valor de todos os serviços na datatable serviços e armazenando na variavel valor.
                foreach (DataGridViewRow row in instancia_servico.dtServicos.Rows)
                {
                    valor = valor + Convert.ToDecimal(instancia_servico.dtServicos.Rows[i].Cells[3].Value.ToString().Replace("R$", "").Trim());
                    i++;
                }

                //Testa se a situação é "Concluído" ou "Concluído - A Retirar".
                if (dtResumo.SelectedRows[0].Cells[5].Value.ToString() == "Concluído" || dtResumo.SelectedRows[0].Cells[5].Value.ToString() == "Concluído - A Retirar")
                {
                    //criando classe e instanciando
                    OS_BLL osBll = new OS_BLL();

                    //Ajustando a propriedade de alguns elementos da instancia serviço.
                    instancia_servico.btnAvancar4.Visible = true;
                    instancia_servico.tbServicoConcluido.Text = orcamento.UltimaAlteracao.ToString();
                    instancia_servico.imagem_finalizar.Image = instancia_servico.imagens_verdes.Images[4];

                    //Passa a data e hora atual para a textbox DataRetirada na instancia serviço.
                    instancia_servico.tbDataRetirada.Text = Convert.ToString(DateTime.Now);
                    //Testa se  o equipamento ja foi retirado pelo cliente
                    if (osBll.Equipamento_RetiradoDAL(Convert.ToInt32(instancia_servico.tbNumeroOS.Text)) == true)
                    {
                        instancia_servico.pSituacao.Visible = false;
                        instancia_servico.lbServicoConcluido.Text = orcamento.UltimaAlteracao.ToString();
                        instancia_servico.pConcluido.Visible = false;
                        instancia_servico.lbDataRetirada.Text = osBll.Data_Equipamento_foi_RetiradoDAL(Convert.ToInt32(instancia_servico.tbNumeroOS.Text));
                    }
                    instancia_servico.tabPage.SelectTab(4);
                }
                else
                {
                    instancia_servico.tabPage.SelectTab(3);
                }
                //Ajustando a propriedade de alguns elementos da instancia serviço.
                var desconto = Convert.ToDecimal(instancia_servico.tbDesconto.Text);
                instancia_servico.lbValor.Text = "Valor : R$ " + Convert.ToString(valor - desconto);
                instancia_servico.cbAtual.Text = dtResumo.SelectedRows[0].Cells[5].Value.ToString();
                instancia_servico.imagem_orcamento.Image = instancia_servico.imagens_verdes.Images[2];
                instancia_servico.imagem_equipamento.Image = instancia_servico.imagens_verdes.Images[1];
                instancia_servico.imagem_reparo.Image = instancia_servico.imagens_verdes.Images[3];

                //Testa se a situação é "Aguardando Aprovação".
                if (instancia_servico.cbAtual.Text != "Aguardando Aprovação")
                {
                    instancia_servico.btnOrcamento.Visible = false;
                    instancia_servico.ckbEnviarEmail.Visible = false;
                }

                //Muda o texto do botão abrirOS para "Reemitir".
                instancia_servico.btnOrcamento.Text = "Reemitir";

                //Passa a instancia fprincipal(criada na home_dash) para a instancia fprincipal da serviço criada.            
                instancia_servico.fprincipal = fprincipal;

                //Passa a essa instancia(home_dash) para a instancia serviço criada.
                instancia_servico.home = this;

                //Molda o as opções do checkbox pesquisa no formulário principal.
                fprincipal.Filtro_Pesquisa("servico");

                //Reposiciona o marcador dos botões no formulário principal.
                fprincipal.lbMarcador.Top = fprincipal.btnOS.Top;

                //protege contra alterações na data.
                block();
            }
        }

        //Ao clicar no checkbox Resumo, filtra as O.S.'s em situações finalizadas e mostra na datatable resumo o resultado.
        private void ckbResumo_CheckedChanged(object sender, EventArgs e)
        {            
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
            if (ckbResumo.Checked == true)
            {                
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_FinalizadosDAL();               
                TurnOffColors();
            }
            if (ckbResumo.Checked == false)
            {
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_DAL();               
                TurnOnColors();
            }
            dtResumo.ClearSelection();
            desabilitar_botoes();
            btnAtualizar_Orcamento.Enabled = false;
        }
        
        //Filtra a situação "Aberto" e mostra o resultado na datatable Resumo.
        private void picAberto_Click(object sender, EventArgs e)
        {
            if (ckbResumo.Checked == true) { }
            else
            {
                Home_Dash_BLL hdbll = new Home_Dash_BLL();
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Aberto");
                dtResumo.ClearSelection();               
                ckbResumo.Checked = false;
                changeColor(pRed);
            }
            desabilitar_botoes();
        }
        //Filtra a situação "Aguardando Aprovação" e mostra o resultado na datatable Resumo.
        private void picAguardando_Click(object sender, EventArgs e)
        {
            if (ckbResumo.Checked == true) { }
            else
            {
                Home_Dash_BLL hdbll = new Home_Dash_BLL();
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Aguardando Aprovação");
                dtResumo.ClearSelection();               
                ckbResumo.Checked = false;
                changeColor(pOrange);
                desabilitar_botoes();
            }
        }
        //Filtra a situação "Orcamento Aprovado" e mostra o resultado na datatable Resumo.
        private void picAprovado_Click(object sender, EventArgs e)
        {
            if (ckbResumo.Checked == true) { }
            else
            {
                Home_Dash_BLL hdbll = new Home_Dash_BLL();
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Orçamento Aprovado");
                dtResumo.ClearSelection();              
                ckbResumo.Checked = false;
                changeColor(pYellow);
                desabilitar_botoes();
            }
        }
        //Filtra a situação "Em Execução" e mostra o resultado na datatable Resumo.
        private void picServico_Click(object sender, EventArgs e)
        {
            if (ckbResumo.Checked == true) { }
            else
            {
                Home_Dash_BLL hdbll = new Home_Dash_BLL();
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_Icone_emExecucaoDAL();
                dtResumo.ClearSelection();               
                ckbResumo.Checked = false;
                changeColor(pGreen);
                desabilitar_botoes();
            }
        }
        //Filtra a situação "A Retirar" e mostra o resultado na datatable Resumo.
        private void picRetirar_Click(object sender, EventArgs e)
        {
            if (ckbResumo.Checked == true) { }
            else
            {
                Home_Dash_BLL hdbll = new Home_Dash_BLL();
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Concluído - A Retirar");
                dtResumo.ClearSelection();               
                ckbResumo.Checked = false;
                changeColor(pGray);
                desabilitar_botoes();
            }
        }

        //Testa qual botão tem a proriedade enabled = true e o aciona ao clicar duas vezes na datatable resumo.
        private void dtResumo_DoubleClick(object sender, EventArgs e)
        {
            if (btnFazer_Orcamento.Enabled == true)
            {
                btnFazer_Orcamento_Click(sender, e);
            }
            if (btnAtualizar_Orcamento.Enabled == true)
            {
                btnAtualizar_Orcamento_Click(sender, e);
            }
        }

        private void Home_Dash_KeyDown(object sender, KeyEventArgs e)
        {
            //Atalho no painel Em Aberto.
            if (e.Control && e.KeyCode == Keys.D1)
            {
                picAberto_Click(sender, e);
            }
            //Atalho no painel Em Aguardando Aprovação.
            if (e.Control && e.KeyCode == Keys.D2)
            {
                picAguardando_Click(sender, e);
            }
            //Atalho no painel Orçamento Aprovado.
            if (e.Control && e.KeyCode == Keys.D3)
            {
                picAprovado_Click(sender, e);
            }
            //Atalho no painel Em Execução.
            if (e.Control && e.KeyCode == Keys.D4)
            {
                picServico_Click(sender, e);
            }
            //Atalho no painel A Retirar.
            if (e.Control && e.KeyCode == Keys.D5)
            {
                picRetirar_Click(sender, e);
            }
        }

        private void dtResumo_SelectionChanged(object sender, EventArgs e)
        {
            dtResumo_Click(sender, e);
        }

        private void lblOrcamentoAprovado_Click(object sender, EventArgs e)
        {
           picAprovado_Click(sender, e);
        }

        private void pYellow_Click(object sender, EventArgs e)
        {
            picAprovado_Click(sender, e);
        }

        private void lblAberto_Click(object sender, EventArgs e)
        {
            picAberto_Click(sender, e);
        }

        private void pRed_Click(object sender, EventArgs e)
        {
            picAberto_Click(sender, e);
        }

        private void lblAprovacao_Click(object sender, EventArgs e)
        {
            picAguardando_Click(sender, e);
        }

        private void pOrange_Click(object sender, EventArgs e)
        {
            picAguardando_Click(sender, e);
        }

        private void pGreen_Click(object sender, EventArgs e)
        {
            picServico_Click(sender, e);
        }

        private void lblRetirar_Click(object sender, EventArgs e)
        {
            picRetirar_Click(sender, e);
        }

        private void pGray_Click(object sender, EventArgs e)
        {
            picRetirar_Click(sender, e);
        }

        private void lblEm_Conserto_Click(object sender, EventArgs e)
        {
            picServico_Click(sender, e);
        }

        private void lblNomeAberto_Click(object sender, EventArgs e)
        {
            picAberto_Click(sender, e);
        }

        private void lblNomeAprovacao_Click(object sender, EventArgs e)
        {
            picAguardando_Click(sender, e);
        }

        private void lblNomeOrcamento_Click(object sender, EventArgs e)
        {
            picAprovado_Click(sender, e);
        }

        private void lblNomeExecucao_Click(object sender, EventArgs e)
        {
            picServico_Click(sender, e);
        }

        private void lblNomeRetirar_Click(object sender, EventArgs e)
        {
            picRetirar_Click(sender, e);
        }
    }
}