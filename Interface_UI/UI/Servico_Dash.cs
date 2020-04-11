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
        public fPrincipal fprincipal = null;
        public Home_Dash home = null;

        public fcaServico()
        {
            InitializeComponent();            
        }
        decimal valor;

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(1);
            imagem_equipamento.Image = imagens_verdes.Images[1];
        }

        private void btnVoltar_2_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(0);
            imagem_equipamento.Image = imagens_cinzas.Images[1];
        }

        private void btnAvancar_2_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(2);
            imagem_orcamento.Image = imagens_verdes.Images[2];
        }

        private void btnVoltar3_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(1);
            imagem_orcamento.Image = imagens_cinzas.Images[2];

        }

        public void fcaServico_Load(object sender, EventArgs e)
        {
            OS_BLL osBLL = new OS_BLL();
            imagem_cliente.Image = imagens_verdes.Images[0];
            imagem_equipamento.Image = imagens_cinzas.Images[1];          
            tbNumeroOS.Text = Convert.ToString(osBLL.Buscar_Num_OSDAL() + 1);
            tbData.Text = DateTime.Now.ToString();
            tbDataSituacao.Text = DateTime.Now.ToString();
        }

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
                cbCliente.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Nome"] + linha + row["CPF"]);
            }
        }

        public void Encher_CbServicos()
        {
            OS_BLL osBLL = new OS_BLL();
            DataTable tabela = new DataTable();
            tabela = osBLL.ServicosDAL();
            foreach (DataRow row in tabela.Rows)
            {
                cbServicos.Items.Add(Convert.ToString(row["ID"]) + " - " + row["Servico"] + " - " + row["Valor"]);
            }
        }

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

        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                OS_BLL osBLL = new OS_BLL();
                int id;
                string texto;
                texto = cbCliente.Text.Substring(0, cbCliente.Text.IndexOf("-")).Trim();
                id = Convert.ToInt32(texto);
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

        private void Limpar_CamposOS()
        {
            OS_BLL osBLL = new OS_BLL();
            tbNumeroOS.Text = Convert.ToString(osBLL.Buscar_Num_OSDAL() + 1);
            tbData.Text = DateTime.Now.ToString();
            cbCliente.Text = "";
            dtClientes.DataSource = null;
            dtClientes.Rows.Clear();            
            cbCategoria.Text = "";
            tbMarca.Text = "";
            tbModelo.Text = "";            
            tbNumeroSerie.Text = "";
            rtbInfoIniciais.Text = "";
            foreach (int i in checkedListBoxEqp.CheckedIndices)
            {
                checkedListBoxEqp.SetItemCheckState(i, CheckState.Unchecked);
            }
            checkedListBoxEqp.ClearSelected();
        }

        private void btnAbrirOS_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbCliente.Text != "" && cbCategoria.Text != "" || cbCategoria.Enabled == false)
                {
                    Modelo_OS OS = new Modelo_OS();
                    Modelo_Equipamento equipamento = new Modelo_Equipamento();
                    OS_BLL osBLL = new OS_BLL();
                    OS.ClienteID = Convert.ToInt32(dtClientes.Rows[0].Cells[0].Value);
                    OS.Atendente = tbAtendente.Text;
                    OS.Data = Convert.ToDateTime(tbData.Text);
                    OS.Situacao = cbOrcamento.Text;                    
                    equipamento.Nome = cbCategoria.Text;
                    equipamento.Marca = tbMarca.Text;
                    equipamento.Modelo = tbModelo.Text;
                    equipamento.Serial = tbNumeroSerie.Text;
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
                    equipamento.OBS = rtbInfoIniciais.Text;
                    equipamento.OSID = Convert.ToInt32(tbNumeroOS.Text);
                    if (cbCategoria.Enabled == true)
                    {
                        osBLL.Gravar_OSDAL(OS);
                        osBLL.Gravar_EquipamentoDAL(equipamento);
                    }                    
                    Modelo_Cliente modelocliente = new Modelo_Cliente();
                    modelocliente.Nome = dtClientes.Rows[0].Cells[1].Value.ToString(); 
                    modelocliente.Cpf = dtClientes.Rows[0].Cells[2].Value.ToString(); 
                    modelocliente.Endereco = dtClientes.Rows[0].Cells[3].Value.ToString();
                    modelocliente.Bairro = dtClientes.Rows[0].Cells[4].Value.ToString();
                    modelocliente.Cidade = dtClientes.Rows[0].Cells[5].Value.ToString();
                    modelocliente.Estado = dtClientes.Rows[0].Cells[7].Value.ToString();
                    modelocliente.Cep = dtClientes.Rows[0].Cells[6].Value.ToString();
                    modelocliente.Email = dtClientes.Rows[0].Cells[10].Value.ToString();
                    modelocliente.Fone = dtClientes.Rows[0].Cells[8].Value.ToString();
                    modelocliente.Cel = dtClientes.Rows[0].Cells[9].Value.ToString();

                    Modelo_Dados_Empresa modelo_empresa = new Modelo_Dados_Empresa();
                    Cfg_BLL cfg = new Cfg_BLL();
                    modelo_empresa = cfg.Buscar_DadosDAL();
                    Tela_de_Impressao_Entrada impressao2 = new Tela_de_Impressao_Entrada(modelocliente, equipamento, modelo_empresa, Convert.ToInt32(
                                                                        tbNumeroOS.Text));
                    impressao2.Show();
                    MessageBox.Show("Abertura realizada com Sucesso, Aguardando Orçamento.", "Mensagem do Sistema",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpar_CamposOS();
                    fprincipal.btnInicio.PerformClick();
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
                if(nudConclusao.Value == 0)
                {
                    MessageBox.Show("Defina a Previsão de Conclusão do Serviço.", "Mensagem do Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);                   
                }
                else

                if (MessageBox.Show("Prosseguir com a Abertura de Orçamento?", "Mensagem do Sistema",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                    Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                    Modelo_Cliente modelocliente = new Modelo_Cliente();
                    Modelo_Equipamento modeloequipamento = new Modelo_Equipamento();
                    Modelo_Dados_Empresa modelodados = new Modelo_Dados_Empresa();
                    modeloequipamento.Nome = cbCategoria.Text;
                    modeloequipamento.Marca = tbMarca.Text;
                    modeloequipamento.Modelo = tbModelo.Text;
                    modeloequipamento.Serial = tbNumeroSerie.Text;
                    modeloequipamento.OBS = rtbInfoIniciais.Text;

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
                    modeloequipamento.ChkList = chkl;

                    Cfg_BLL cfg = new Cfg_BLL();
                    modelodados = cfg.Buscar_DadosDAL();

                    modelo.Id = Convert.ToInt32(tbNumeroOS.Text);
                    modelo.Obs = rtbObsTec.Text;
                    modelo.Situacao = "Aguardando Aprovação";
                    modelo.Previsao = Convert.ToInt32(nudConclusao.Value);

                    DataTable tabela = new DataTable();
                    tabela.Columns.Add("ID", typeof(string));
                    tabela.Columns.Add("Servico", typeof(string));
                    tabela.Columns.Add("Valor", typeof(string));
                    DataRow row;
                    int cont = new int();
                    cont = dtServicos.Rows.Count;

                    for (int i = 0; i < cont; i++)
                    {
                        row = tabela.NewRow();
                        row["ID"] = dtServicos.Rows[i].Cells[0].Value;
                        row["Servico"] = dtServicos.Rows[i].Cells[1].Value;
                        row["Valor"] = dtServicos.Rows[i].Cells[2].Value;
                        tabela.Rows.Add(row);
                    }                                        
                    if (cbServicos.Visible == true)  //Salva no DB as informações; Se o teste for falso apenas monta a tela de impressão
                    {

                        OS_BLL osBLL = new OS_BLL();
                        osBLL.Gravar_Observacoes_OrcamentoDAL(modelo);
                        int idTabela = Convert.ToInt32(tbNumeroOS.Text);
                        osBLL.Gravar_Itens_ServicosDAL(tabela, idTabela);
                        //  string texto = cbCliente.Text.Substring(0, cbCliente.Text.IndexOf("-")).Trim();
                    }
                    if (btnOrcamento.Text == "Reemitir") //Atualiza a Data da Emissao do Orçamento
                    {
                        OS_BLL osBLL = new OS_BLL();
                        osBLL.Gravar_Observacoes_OrcamentoDAL(modelo);
                    }
                    int id = Convert.ToInt32(dtClientes.Rows[0].Cells[0].Value);
                    modelocliente = orcamentoBll.Dados_do_ClienteDAL(id);                    
                    List<Item_Servico> m_item_servico = new List<Item_Servico>();
                    for (int i = 0; i < cont; i++)
                    {
                        string teste = Convert.ToString(dtServicos.Rows[i].Cells[0].Value);
                        if ((teste == "-")||(teste == ""))
                        {teste = "0";}                      
                         
                            m_item_servico.Add(new Item_Servico(Convert.ToInt32(teste),
                            Convert.ToString(dtServicos.Rows[i].Cells[1].Value),                            
                            Convert.ToDecimal(dtServicos.Rows[i].Cells[2].Value.ToString().Replace("R", "").Replace("$", "")))); // tirando cifrao
                    }
                    bool sendMail = false;
                    if (MessageBox.Show("Deseja enviar também uma cópia por email?", "Mensagem do Sistema",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        sendMail = true;
                    }
                    Tela_de_Impressao_Orcamento impressao = new Tela_de_Impressao_Orcamento(modelocliente, modeloequipamento, modelodados, Convert.ToInt32(
                                                                        tbNumeroOS.Text), rtbObsTec.Text.ToString(),
                                                                        m_item_servico, modelo.Previsao, sendMail);
                    impressao.Show();
                    MessageBox.Show("Orçamento realizado com sucesso.", "Mensagem do Sistema",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                        fprincipal.btnInicio.PerformClick();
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
                id = cbServicos.Text.Substring(0, cbServicos.Text.IndexOf("-")).Trim(); //pegando o id que vem antes do -
                tabela = osBll.Buscar_Servico_Por_IDDAL(Convert.ToInt32(id));
                foreach (DataRow row in tabela.Rows)
                {
                    dtServicos.Rows.Add(row["ID"], row["Servico"], row["Valor"] + " R$");
                    //   dtServicos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    valor = valor + Convert.ToDecimal(row["Valor"]);
                    lbValor.Text = "Valor : " + valor + " R$";
                }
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
                if (tbItem.Text != "")
                {
                    if (tbPrecoItem.Text != "")
                    {
                        dtServicos.Rows.Add("-", tbItem.Text,
                        Convert.ToDecimal(tbPrecoItem.Text).ToString("#,##0.00") + " R$");
                        valor = valor + Convert.ToDecimal(tbPrecoItem.Text);
                        lbValor.Text = "Valor : " + valor + " R$";
                    }
                }
                else
                {
                    MessageBox.Show("Entre com os valores para Item e(ou) preço.", "Mensagem do Sistema",
                                     MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Verifique as Informações inseridas.", "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVoltar4_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(2);
            imagem_reparo.Image = imagens_cinzas.Images[3];
        }

        private void btnAvancar3_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(3);
            imagem_reparo.Image = imagens_verdes.Images[3];
        }

        private void cbFinalizar_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSituacao.SelectedIndex = -1;
            //cbSituacao.Text = "";
            btnOk.Focus();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (cbSituacao.Text != "")
            {
                try
                {
                    if (MessageBox.Show("Atualizar Situação do Orçamento para: " +cbSituacao.Text.ToString()+"?", "Mensagem do Sistema",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                        orcamentoBll.Atualizar_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text), cbSituacao.Text);
                        MessageBox.Show("Atualizado com Sucesso.", "Mensagem do Sistema", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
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
            tabPage.SelectTab(0);
            imagem_equipamento.Image = imagens_cinzas.Images[1];
            imagem_orcamento.Image = imagens_cinzas.Images[2];
            imagem_reparo.Image = imagens_cinzas.Images[3];
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_equipamento_Click(object sender, EventArgs e)
        {            
            tabPage.SelectTab(1);
            imagem_equipamento.Image = imagens_verdes.Images[1];
            imagem_orcamento.Image = imagens_cinzas.Images[2];
            imagem_reparo.Image = imagens_cinzas.Images[3];
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_orcamento_Click(object sender, EventArgs e)
        {            
            if (cbCategoria.Enabled == false)
            {
                tabPage.SelectTab(2);
                imagem_equipamento.Image = imagens_verdes.Images[1];
                imagem_orcamento.Image = imagens_verdes.Images[2];
                imagem_reparo.Image = imagens_cinzas.Images[3];
                imagem_finalizar.Image = imagens_cinzas.Images[4];
            }    
        }

        private void imagem_reparo_Click(object sender, EventArgs e)
        {
            if (cbCategoria.Enabled == false && rtbObsTec.Enabled == false)
            {
                tabPage.SelectTab(3);
                imagem_equipamento.Image = imagens_verdes.Images[1];
                imagem_orcamento.Image = imagens_verdes.Images[2];
                imagem_reparo.Image = imagens_verdes.Images[3];
                imagem_finalizar.Image = imagens_cinzas.Images[4];
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dtServicos.Rows.Clear();
            cbServicos.SelectedIndex = -1;
            tbItem.Text = "";
            tbPrecoItem.Text = "";
            lbValor.Text = "Valor :";
            valor = 0;
        }

        private void cbSituacao_DropDown(object sender, EventArgs e)
        {
            if (cbAtual.Text == "Aguardando Aprovação")
            {
                string[] listSituacao = new string[] { "Orçamento Aprovado", "Orçamento Não Aprovado", "Cancelado" };
                cbSituacao.Items.Clear();
                cbSituacao.Items.AddRange(listSituacao);
            }
        }

        private void checkedListBoxEqp_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedListBoxEqp.ClearSelected();
        }

        private void button1_Click(object sender, EventArgs e)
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
                string[] chklist = osBll.Categoria_Por_NomeDAL(cbCategoria.Text).Split(',');

                foreach (string s in chklist)
                {
                    if (s == "")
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
            if (cbCategoria.Enabled == false)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        private void btnAvancar4_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(4);
            imagem_finalizar.Image = imagens_verdes.Images[4];
        }

        private void btnVoltar5_Click(object sender, EventArgs e)
        {
            tabPage.SelectTab(3);
            imagem_finalizar.Image = imagens_cinzas.Images[4];
        }

        private void imagem_finalizar_Click(object sender, EventArgs e)
        {
            if (cbAtual.Text == "Concluído")
            {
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
                OS_BLL osBll = new OS_BLL();
                Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                osBll.Gravar_Data_RetiradaDAL(Convert.ToInt32(tbNumeroOS.Text));                
                modelo = osBll.Dados_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text));
                pSituacao.Visible = false;
                lbServicoConcluido.Text = modelo.UltimaAlteracao.ToString();
                pConcluido.Visible = false;
                lbDataRetirada.Text = osBll.Data_Equipamento_foi_RetiradoDAL(Convert.ToInt32(tbNumeroOS.Text));
                Orcamento_BLL orcamentoBll = new Orcamento_BLL();
                orcamentoBll.Atualizar_OrcamentoDAL(Convert.ToInt32(tbNumeroOS.Text), "Concluído");
                fprincipal.btnInicio.PerformClick();
            }
        }

        private void btnReiradaOK_Click(object sender, EventArgs e)
        {
            btnVoltarHome.PerformClick();
        }
    }
}

