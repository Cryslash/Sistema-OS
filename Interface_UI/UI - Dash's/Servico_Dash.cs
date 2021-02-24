using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Interface_UI
{
    public partial class fcaServico : Form
    {
        //Instancias criadas mas com valor nulo para serem utilizadas para passar para outros formularios.
        public fPrincipal fprincipal = null;
        public Home_Dash home = null;

        public fcaServico()
        {
            InitializeComponent();            
        }
        decimal valor;

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(1);
            imagem_equipamento.Image = imagens_verdes.Images[1];
        }

        private void btnVoltar_2_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(0);
            imagem_equipamento.Image = imagens_cinzas.Images[1];
        }

        private void btnAvancar_2_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(2);
            imagem_orcamento.Image = imagens_verdes.Images[2];
        }

        private void btnVoltar3_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(1);
            imagem_orcamento.Image = imagens_cinzas.Images[2];
        }

        public void fcaServico_Load(object sender, EventArgs e)
        {
            OS_BLL osBLL = new OS_BLL();
            //passando as imagens da coleção para a picturebox correspondente.
            imagem_cliente.Image = imagens_verdes.Images[0];
            imagem_equipamento.Image = imagens_cinzas.Images[1];
            //Definir numero da O.S. no momento da Abertura.
            tbNumeroOS.Text = Convert.ToString(osBLL.Buscar_Num_OSDAL() + 1);
            //Definir Data e Situação no momento da Abertura.
            tbData.Text = DateTime.Now.ToString();
            tbDataSituacao.Text = DateTime.Now.ToString();
        }
        //Preenche o combobox Cliente com informações do banco de dados.
        public void Encher_CbCliente()
        {
            OS_BLL osBLL = new OS_BLL();
            DataTable dtCbCliente = osBLL.Listar_ClientesDAL();
            foreach (DataRow row in dtCbCliente.Rows)
            {
                string linha = null;
                if (row["CPF"].ToString() != "")
                { linha = " - "; }
                else { linha = ""; }
                //Monta os itens em cada linha no formato ID - Nome - CPF
                cbCliente.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Nome"] + linha + row["CPF"]);
            }
        }
        //Preenche o combobox Serviços com informações do banco de dados.
        public void Encher_CbServicos()
        {
            OS_BLL osBLL = new OS_BLL();
            Cfg_BLL converter = new Cfg_BLL();
            DataTable tabela = new DataTable();
            tabela = osBLL.ServicosDAL(converter.Buscar_CategoriaDAL(cbCategoria.Text));
            foreach (DataRow row in tabela.Rows)
            {
                //Monta os itens em cada linha no formato ID - Serviço - Valor
                cbServicos.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Servico"] + " - " + row["Valor"]);
            }
        }
        //Preenche o combobox Itens com informações do banco de dados.
        public void Encher_CbItens()
        {
            OS_BLL osBLL = new OS_BLL();
            Cfg_BLL converter = new Cfg_BLL();
            DataTable tabela = new DataTable();
            tabela = osBLL.ItensDAL(converter.Buscar_CategoriaDAL(cbCategoria.Text));
            foreach (DataRow row in tabela.Rows)
            {
                //Monta os itens em cada linha no formato ID - Serviço - Valor
                cbItens.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Item"] + " - " + row["Marca"] +
                    " - " + row["Modelo"] + " - " + row["Valor"]);
            }
        }
        //Preenche o combobox Categoria com informações do banco de dados.
        public void Encher_CbCategoria()
        {
            OS_BLL osBLL = new OS_BLL();
            DataTable tabela = new DataTable();
            tabela = osBLL.CategoriasDAL();
            foreach (DataRow row in tabela.Rows)
            {
                cbCategoria.Items.Add(Convert.ToString(row["Categoria"]));
            }
        }
        //Coleta o ID do cliente faz a busca no banco de dados e mostra o resultado no datatable Clientes.
        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                OS_BLL osBLL = new OS_BLL();                
                string texto;
                texto = cbCliente.Text.Substring(0, cbCliente.Text.IndexOf("-")).Trim();
                int id = Convert.ToInt32(texto);
                dtClientes.DataSource = osBLL.Mostrar_NomeCliente_PorIDDAL(id);
                dtClientes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception erro)
            {
                throw erro;
            }
            dtClientes.ClearSelection();
            imagem_cliente.Focus();
        }
        //Limpa os Campos.
        //private void Limpar_CamposOS()
        //{
        //    OS_BLL osBLL = new OS_BLL();
        //    tbNumeroOS.Text = Convert.ToString(osBLL.Buscar_Num_OSDAL() + 1);
        //    tbData.Text = DateTime.Now.ToString();
        //    cbCliente.Text = "";
        //    dtClientes.DataSource = null;
        //    dtClientes.Rows.Clear();            
        //    cbCategoria.Text = "";
        //    tbMarca.Text = "";
        //    tbModelo.Text = "";            
        //    tbNumeroSerie.Text = "";
        //    rtbInfoIniciais.Text = "";
        //    foreach (int i in checkedListBoxEqp.CheckedIndices)
        //    {
        //        checkedListBoxEqp.SetItemCheckState(i, CheckState.Unchecked);
        //    }
        //    checkedListBoxEqp.ClearSelected();
        //}

        private void btnAbrirOS_Click(object sender, EventArgs e)
        {
            try
            {
                //Testa as condições para iniciar a abertura.
                if (cbCliente.Text != "" && cbCategoria.Text != "" || cbCategoria.Enabled == false)
                {
                    //Cria e instancia as classes que serão utilizadas.
                    Modelo_OS OS = new Modelo_OS();
                    Modelo_Equipamento equipamento = new Modelo_Equipamento();
                    Modelo_Cliente cliente = new Modelo_Cliente();
                    Modelo_Dados_Empresa empresa = new Modelo_Dados_Empresa();
                    OS_BLL osBLL = new OS_BLL();
                    Cfg_BLL cfg = new Cfg_BLL();

                    //Passa os valores para as classses.
                    OS.ClienteID = Convert.ToInt32(dtClientes.Rows[0].Cells[0].Value);
                    OS.Atendente = tbAtendente.Text;
                    OS.Data = Convert.ToDateTime(tbData.Text);
                    OS.Situacao = cbOrcamento.Text;                    
                    equipamento.Nome = cbCategoria.Text;
                    equipamento.Marca = tbMarca.Text;
                    equipamento.Modelo = tbModelo.Text;
                    equipamento.Serial = tbNumeroSerie.Text;
                    equipamento.OBS = rtbInfoIniciais.Text;
                    equipamento.OSID = Convert.ToInt32(tbNumeroOS.Text);

                    //Testa cada linha do checklistbox e armazena cada valor separando-os por uma ",".
                    string chkl = null;
                    foreach (string s in checkedListBoxEqp.CheckedItems)
                    {
                        if (chkl == null)
                        {
                            chkl = s;
                        }
                        else
                        {
                            chkl = chkl + "," + s;
                        }
                    }
                    if (chkl == null)
                    {
                        chkl = string.Empty;
                    } 
                    equipamento.ChkList = chkl;
                    
                    //Testa se o combobox Categoria esta abilitado. Caso esteja, grava as informações no Banco de Dados.
                    // O combobox abilitado significa que a OS ainda não foi listada.
                    if (cbCategoria.Enabled == true)
                    {
                        osBLL.Gravar_OSDAL(OS);
                        osBLL.Gravar_EquipamentoDAL(equipamento);
                    }

                    //Passa as informações do Cliente para a classe.
                    cliente.Nome = dtClientes.Rows[0].Cells[2].Value.ToString(); 
                    cliente.Cpf = dtClientes.Rows[0].Cells[3].Value.ToString(); 
                    cliente.Endereco = dtClientes.Rows[0].Cells[4].Value.ToString();
                    cliente.Bairro = dtClientes.Rows[0].Cells[5].Value.ToString();
                    cliente.Cidade = dtClientes.Rows[0].Cells[6].Value.ToString();
                    cliente.Estado = dtClientes.Rows[0].Cells[8].Value.ToString();
                    cliente.Cep = dtClientes.Rows[0].Cells[7].Value.ToString();
                    cliente.Email = dtClientes.Rows[0].Cells[11].Value.ToString();
                    cliente.Fone = dtClientes.Rows[0].Cells[10].Value.ToString();
                    cliente.Cel = dtClientes.Rows[0].Cells[9].Value.ToString();
                                        
                    //Busca os dados da empresa no banco de dados.
                    empresa = cfg.Buscar_DadosDAL();
                    XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");
                    empresa.Logo = xml.LogoPath;
                    //Chama a tela de impressão de folha da entrada.
                    Tela_de_Impressao_Entrada impressao2 = new Tela_de_Impressao_Entrada(cliente, equipamento, empresa, Convert.ToInt32(tbNumeroOS.Text));
                    MessageBox.Show("Abertura realizada com Sucesso, Aguardando Orçamento.", "Mensagem do Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    impressao2.ShowDialog();                    
                    
                    //Limpar_CamposOS();

                    //Clica no botão inicio para chamar a instancia da HomeDash.
                    //fprincipal.btnInicio.PerformClick();
                }
                else
                {
                    MessageBox.Show("Informe os Campos Obrigatórios", "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao Abrir OS! " + erro, "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrcamento_Click(object sender, EventArgs e)
        {
            try
            {
                if (fprincipal.lblNivel.Text == "padrão" && btnOrcamento.Text == "Fazer Orçamento")
                {
                    MessageBox.Show("Apenas um técnico ou administrador do sistema pode realizar orçamentos.", "Mensagem do Sistema",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
                else 
                {
                    // Testa se os campos obrigatórios foram preenchidos.
                    if (nudConclusao.Value == 0 || dtServicos.Rows.Count == 0)
                    {
                        MessageBox.Show("Para Continuar Você Precisa Fornecer os Itens do Orçamento e a Previsão de Conclusão do Serviço.", "Mensagem do Sistema",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else

                    // Confirmação de ação
                    if (MessageBox.Show("Prosseguir com a Abertura de Orçamento?", "Mensagem do Sistema",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Cria e Instancia as classes que serão utilizadas.
                        Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                        Cfg_BLL cfg = new Cfg_BLL();

                        Modelo_Dados_Orcamento orcamento = new Modelo_Dados_Orcamento();
                        Modelo_Cliente cliente = new Modelo_Cliente();
                        Modelo_Equipamento equipamento = new Modelo_Equipamento();
                        Modelo_Dados_Empresa dados = new Modelo_Dados_Empresa();

                        // Passa os valores para a classe Modelo_Equipamento.
                        equipamento.Nome = cbCategoria.Text;
                        equipamento.Marca = tbMarca.Text;
                        equipamento.Modelo = tbModelo.Text;
                        equipamento.Serial = tbNumeroSerie.Text;
                        equipamento.OBS = rtbInfoIniciais.Text;

                        //Testa cada linha do checklistbox e armazena cada valor separando-os por uma ",".
                        string chkl = null;
                        foreach (string s in checkedListBoxEqp.CheckedItems)
                        {
                            if (chkl == null)
                                chkl = s;
                            else
                                chkl = chkl + "," + s;
                        }
                        if (chkl == null)
                        {
                            chkl = "";
                        }
                        equipamento.ChkList = chkl;
                        dados = cfg.Buscar_DadosDAL();
                        XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");
                        dados.Logo = xml.LogoPath;

                        //Passando os dados do orçamento.
                        orcamento.Id = Convert.ToInt32(tbNumeroOS.Text);
                        //orcamento.Obs = rtbInfoIniciais.Text;
                        orcamento.Situacao = "Aguardando Aprovação";
                        orcamento.Previsao = Convert.ToInt32(nudConclusao.Value);
                        orcamento.Desconto = Convert.ToDecimal(tbDesconto.Text);
                        orcamento.Tecnico = tbNomeTec.Text;
                        orcamento.Parecer = rtbObsTec.Text;

                        //Contando quantas linhas possui a datatable Serviços.
                        int cont = new int();
                        cont = dtServicos.Rows.Count;

                        //Criando uma tabela vazia.
                        DataTable tabela = new DataTable();
                        //Criando e Nomeando as Colunas.
                        tabela.Columns.Add("Cód. S", typeof(string));
                        tabela.Columns.Add("Cód. P", typeof(string));
                        tabela.Columns.Add("Servico", typeof(string));
                        tabela.Columns.Add("Valor", typeof(string));

                        //Passando os dados da datatable Serviços para as linhas da nova tabela.
                        DataRow row;
                        for (int i = 0; i < cont; i++)
                        {
                            row = tabela.NewRow();

                            row["Cód. S"] = dtServicos.Rows[i].Cells[0].Value.ToString() == "-" ?
                                "-" : dtServicos.Rows[i].Cells[0].Value;

                            row["Cód. P"] = dtServicos.Rows[i].Cells[1].Value.ToString() == "-" ?
                                "-" : dtServicos.Rows[i].Cells[1].Value;

                            row["Servico"] = dtServicos.Rows[i].Cells[2].Value;
                            row["Valor"] = dtServicos.Rows[i].Cells[3].Value;
                            tabela.Rows.Add(row);
                        }
                        //Salva no DB as informações; Se o teste for falso apenas monta a tela de impressão
                        if (cbServicos.Visible == true)
                        {
                            OS_BLL osBLL = new OS_BLL();
                            osBLL.Gravar_Observacoes_OrcamentoDAL(orcamento);
                            int idTabela = Convert.ToInt32(tbNumeroOS.Text);
                            osBLL.Gravar_Itens_ServicosDAL(tabela, idTabela);
                        }
                        //Atualiza a Data da Emissao do Orçamento
                        if (btnOrcamento.Text == "Reemitir")
                        {
                            OS_BLL osBLL = new OS_BLL();
                            osBLL.Gravar_Observacoes_OrcamentoDAL(orcamento);
                        }
                        // Coletando as informações do Cliente atravez do ID.
                        int id = Convert.ToInt32(dtClientes.Rows[0].Cells[0].Value);
                        cliente = orcamentoBll.Dados_do_ClienteDAL(id);

                        //Criando uma Lista;
                        List<Item_Servico> m_item_servico = new List<Item_Servico>();

                        //Testando se a linha 0 coluna 0 da datatable Serviços possui um id ou não.
                        for (int i = 0; i < cont; i++)
                        {

                            string teste = Convert.ToString(dtServicos.Rows[i].Cells[0].Value);
                            //se o teste realizado retornar "-" ou "" passa o valor 0 para a variavel.
                            if ((teste == "-") || (teste == "") || dtServicos.Rows[i].Cells[0].Value == DBNull.Value)
                            {
                                teste = "0";
                            }

                            string teste2 = Convert.ToString(dtServicos.Rows[i].Cells[1].Value);
                            if ((teste2 == "-") || (teste == "") || (dtServicos.Rows[i].Cells[1].Value == DBNull.Value))
                            {
                                teste2 = "0";
                            }
                            //Passa as informações para dentro da lista criada.
                            //a lista contém apenas os serviços que não possui ID.
                            m_item_servico.Add(new Item_Servico(Convert.ToInt32(teste), Convert.ToInt32(teste2),
                            Convert.ToString(dtServicos.Rows[i].Cells[2].Value),
                                //tirando cifrao
                                Convert.ToDecimal(dtServicos.Rows[i].Cells[3].Value.ToString().Replace("R", "").Replace("$", ""))));
                        }
                        //Enviar Email se true.
                        bool sendMail = false;
                        if (ckbEnviarEmail.Checked == true)
                        {
                            sendMail = true;
                        }

                        //Chama a tela de impressão de orçamento.
                        Tela_de_Impressao_Orcamento impressao = new Tela_de_Impressao_Orcamento(cliente, equipamento, orcamento, dados, m_item_servico, sendMail);
                        MessageBox.Show("Orçamento realizado com sucesso.", "Mensagem do Sistema",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                        impressao.ShowDialog();

                        //Clica no botão inicio para chamar a instancia da HomeDash.
                        //fprincipal.btnInicio.PerformClick();
                    }
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao abrir Orçamento: " + erro, "Mensagem do Sistema",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddServico_Click(object sender, EventArgs e)
        {
            try
            {
                OS_BLL osBll = new OS_BLL();
                DataTable tabela = new DataTable();
                string id;
                //pegando o id que vem antes do "-".
                id = cbServicos.Text.Substring(0, cbServicos.Text.IndexOf("-")).Trim();
                tabela = osBll.Buscar_Servico_Por_IDDAL(Convert.ToInt32(id));
                foreach (DataRow row in tabela.Rows)
                {
                    dtServicos.Rows.Add(row["Cód. S"], "-", row["Servico"], "R$ " + row["Valor"]);
                    valor = valor + Convert.ToDecimal(row["Valor"]);
                    lbValor.Text = "Valor : R$ " + valor;
                }
                cbServicos.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Selecione um Serviço na lista.", "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                OS_BLL osBll = new OS_BLL();
                DataTable tabela = new DataTable();
                string id;
                //pegando o id que vem antes do "-".
                id = cbItens.Text.Substring(0, cbItens.Text.IndexOf("-")).Trim();
                tabela = osBll.Buscar_Item_Por_IDDAL(Convert.ToInt32(id));
                foreach (DataRow row in tabela.Rows)
                {
                    dtServicos.Rows.Add("-",row["Cód. P"], row["Item"] + " - " + row["Marca"] + " - " + row["Modelo"], "R$ " + row["Valor"]);
                    valor = valor + Convert.ToDecimal(row["Valor"]);
                    lbValor.Text = "Valor : R$ " + valor;
                }
                cbItens.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Selecione uma peça na lista.", "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnVoltar4_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(2);
            imagem_reparo.Image = imagens_cinzas.Images[3];
        }

        private void btnAvancar3_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(3);
            imagem_reparo.Image = imagens_verdes.Images[3];
        }

        private void cbFinalizar_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSituacao.SelectedIndex = -1;            
            btnOk.Focus();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (cbSituacao.Text != "")
            {
                try
                {
                    //Testa se a resposta for Yes.
                    //Se for prossegue para o laço.
                    if (MessageBox.Show("Atualizar Situação do Orçamento para: " +cbSituacao.Text.ToString()+"?", "Mensagem do Sistema",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                        //Grava no banco de dados a situação escolhida e a data.
                        orcamentoBll.Atualizar_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text), cbSituacao.Text);
                        MessageBox.Show("Atualizado com Sucesso.", "Mensagem do Sistema", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        //Grava no banco de dados a aprovação e a data de aprovação do orçamento.
                        if (cbSituacao.Text == "Orçamento Aprovado")
                        {
                            orcamentoBll.Gravar_Aprovacao_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text));
                        }
                        fprincipal.btnInicio.PerformClick();
                    }
                }
                catch (Exception erro)
                {
                    throw erro;
                }
            }
        }

        private void imagem_cliente_Click(object sender, EventArgs e)
        {            
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(0);
            imagem_equipamento.Image = imagens_cinzas.Images[1];
            imagem_orcamento.Image = imagens_cinzas.Images[2];
            imagem_reparo.Image = imagens_cinzas.Images[3];
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_equipamento_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(1);
            imagem_equipamento.Image = imagens_verdes.Images[1];
            imagem_orcamento.Image = imagens_cinzas.Images[2];
            imagem_reparo.Image = imagens_cinzas.Images[3];
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_orcamento_Click(object sender, EventArgs e)
        {   
            //Testa se o combobox está com a propriedade visible = off.
            //Para impedir de avançar para a aba de orçamento.
            if (cbCategoria.Enabled == false)
            {
                //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
                tabPage.SelectTab(2);
                imagem_equipamento.Image = imagens_verdes.Images[1];
                imagem_orcamento.Image = imagens_verdes.Images[2];
                imagem_reparo.Image = imagens_cinzas.Images[3];
                imagem_finalizar.Image = imagens_cinzas.Images[4];
            }    
        }

        private void imagem_reparo_Click(object sender, EventArgs e)
        {
            //Testa se o combobox e o richtextbox ObsTec estão com a propriedade visible = off.
            //Para impedir de avançar para a aba seguinte.
            if (cbCategoria.Enabled == false && rtbObsTec.Enabled == false)
            {
                //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
                tabPage.SelectTab(3);
                imagem_equipamento.Image = imagens_verdes.Images[1];
                imagem_orcamento.Image = imagens_verdes.Images[2];
                imagem_reparo.Image = imagens_verdes.Images[3];
                imagem_finalizar.Image = imagens_cinzas.Images[4];
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //Limpa a datatable Serviços de todas as informações inseridas.
            dtServicos.Rows.Clear();
            cbServicos.SelectedIndex = -1;
            cbItens.SelectedIndex = -1;
            lbValor.Text = "Valor :";
            valor = 0;
        }

        private void cbSituacao_DropDown(object sender, EventArgs e)
        {
            if (cbAtual.Text == "Aguardando Aprovação")
            {
                //Passando os itens para combobox Situação.
                string[] listSituacao = new string[] { "Orçamento Aprovado", "Orçamento Não Aprovado", "Cancelado" };
                cbSituacao.Items.Clear();
                cbSituacao.Items.AddRange(listSituacao);
            }
        }

        private void checkedListBoxEqp_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedListBoxEqp.ClearSelected();
        }

        private void btnVoltarHome_Click(object sender, EventArgs e)
        {
                this.Close();
                fprincipal.lbMarcador.Top = fprincipal.btnInicio.Top;
                fprincipal.Filtro_Pesquisa("home");
                home.Show();
        }

        public void Criar_ChkList()
        {
            try
            {
                OS_BLL osBll = new OS_BLL();
                checkedListBoxEqp.Items.Clear();
                //Pasando as informações do checklist do banco de dados para a array.
                //As informações estão sendo "splitadas" na ",".
                string[] chklist = osBll.Categoria_Por_NomeDAL(cbCategoria.Text).Split(',');

                //testa se a informações no checklist.
                //Caso não, o checklist não é montado.                
                foreach (string s in chklist)
                {
                    if (s == string.Empty)
                    {
                        checkedListBoxEqp.Items.Clear();
                    }
                    else
                    {
                        checkedListBoxEqp.Items.Add(s);
                    }
                }
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            Criar_ChkList();            
        }      

        private void checkedListBoxEqp_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            //Impede de mudar o valor do checkbox.
            //Dessa forma apenas mostra esses valores.
            if (cbCategoria.Enabled == false)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        private void btnAvancar4_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(4);
            imagem_finalizar.Image = imagens_verdes.Images[4];
        }

        private void btnVoltar5_Click(object sender, EventArgs e)
        {
            //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
            tabPage.SelectTab(3);
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_finalizar_Click(object sender, EventArgs e)
        {
            if (cbAtual.Text == "Concluído" || cbAtual.Text == "Concluído - A Retirar")
            {
                //seleciona uma página e passa as imagens para as respectivas PictureBoxs.
                tabPage.SelectTab(4);
                imagem_equipamento.Image = imagens_verdes.Images[1];
                imagem_orcamento.Image = imagens_verdes.Images[2];
                imagem_reparo.Image = imagens_verdes.Images[3];
                imagem_finalizar.Image = imagens_verdes.Images[4];
            }
        }

        private void btnRetirada_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Realizar a Retirada do Equipamento para o Cliente?", "Mensagem do Sistema",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //criando as classes que serão utilizadas.
                OS_BLL osBll = new OS_BLL();
                Modelo_Dados_Orcamento orcamento = new Modelo_Dados_Orcamento();
                Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                
                //Passando os dados do orçamento do banco de dados para a classe.
                orcamento = osBll.Dados_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text));

                //Alterações visuais no form.
                pSituacao.Visible = false;
                pConcluido.Visible = false;
                lbServicoConcluido.Text = orcamento.UltimaAlteracao.ToString();
                lbDataRetirada.Text = osBll.Data_Equipamento_foi_RetiradoDAL(Convert.ToInt32(tbNumeroOS.Text));

                //Gravando no banco de dados a data da retirada do equipamento.
                osBll.Gravar_Data_RetiradaDAL(Convert.ToInt32(tbNumeroOS.Text));
                
                //Gravando a situação "Concluído" no banco de dados.
                orcamentoBll.Finalizar_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text), "Concluído");

                //Clica no botão inicio para chamar a instancia da HomeDash.
                fprincipal.btnInicio.PerformClick();
            }
        }

        private void btnReiradaOK_Click(object sender, EventArgs e)
        {
            //Volta para a instancia que esta sobreposta.
            //Isso é feito para que não se perca o estado dessa instancia.
            btnVoltarHome.PerformClick();
        }               

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab))
            {
         //       Fazer nada !!
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void tabPage_KeyDown(object sender, KeyEventArgs e)
        {
            bool isArrowKey = e.KeyCode == Keys.Left || e.KeyCode == Keys.Right;

            e.Handled = isArrowKey;
        }

        private void fcaServico_KeyDown(object sender, KeyEventArgs e)
        {
            //Tecla de atalho para a aba OS/Cliente.
            if (e.KeyCode == Keys.F5)
            {
                btnVoltar_2.PerformClick();
                btnVoltar3.PerformClick();
                btnVoltar4.PerformClick();
                btnVoltar5.PerformClick();
            }
            //Tecla de atalho para a aba Equipamento.
            if (e.KeyCode == Keys.F6)
            {
                btnAvancar4.PerformClick();
                btnAvancar3.PerformClick();
                btnAvancar_2.PerformClick();
                btnAvancar.PerformClick();
            }
        }

        private void cbServicos_DropDown(object sender, EventArgs e)
        {
            cbServicos.Items.Clear();
            Encher_CbServicos();
        }

        private void cbItens_DropDown(object sender, EventArgs e)
        {
            cbItens.Items.Clear();
            Encher_CbItens();
        }

        private void tbDesconto_Leave(object sender, EventArgs e)
        {
            
            if (tbDesconto.Text == string.Empty)
                tbDesconto.Text = "0";
            
            //Soma o valor total do orçamento.
            decimal total = default(decimal);
            for (int i = 0; i < dtServicos.Rows.Count; i++)
            {
                total = total + Convert.ToDecimal(Convert.ToString(dtServicos.Rows[i].Cells[3].Value).Replace("R$ ",""));
            }
                        
            lbValor.Text = "Valor : R$ " + Convert.ToString(total - Convert.ToDecimal(tbDesconto.Text));
            tbDesconto.Text = Convert.ToDecimal(tbDesconto.Text).ToString("0.00");
        }

        private void btnCancelarOS_Click(object sender, EventArgs e)
        {
            Orcamento_BLL orc = new Orcamento_BLL();
            if (MessageBox.Show("Deseja Cancelar a OS?", "Mensagem do Sistema.", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                orc.Atualizar_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text), "Cancelado");
                fprincipal.btnInicio.PerformClick();
            }

        }
    }
}