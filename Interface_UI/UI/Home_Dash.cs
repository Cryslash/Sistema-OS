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
    public partial class Home_Dash : Form
    {
        public fPrincipal fprincipal = null;

        public Home_Dash()
        {            
            InitializeComponent();
        }

        public string Painel_Resumo_Aberto()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_AbertoDAL());
            return s;
        }

        public string Painel_Aguardando_Aprovacao()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Aguardando_AprovacaoDAL());
            return s;
        }

        public string Painel_Orcamento_Aprovado()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Orcamento_AprovadoDAL());
            return s;
        }

        public string Painel_Em_Conserto()
        {
            string s;
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            s = Convert.ToString(hdBLL.Resumo_Em_ConsertoDAL());
            return s;
        }

        public void Atualizar_Paineis()
        {
            lblAberto.Text = Painel_Resumo_Aberto();
            lblOrcamentoAprovado.Text = Painel_Orcamento_Aprovado();
            lblEm_Conserto.Text = Painel_Em_Conserto();
            lblAprovacao.Text = Painel_Aguardando_Aprovacao();
        }

        private void Home_Dash_Load(object sender, EventArgs e)
        {
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            Atualizar_Paineis();
            dtResumo.DataSource = hdBLL.Encher_Tabela_Resumo_DAL();
            dtResumo.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dtResumo.ClearSelection();            
        }

        public void desabilitar_botoes()
        {
            btnFazer_Orcamento.Enabled = false;
            btnAtualizar_Orcamento.Enabled = false;            
        }

        private void dtResumo_Click(object sender, EventArgs e)
        {
            if (dtResumo.SelectedRows.Count == 1)
            {
                if (Convert.ToString(dtResumo.SelectedRows[0].Cells[5].Value) == "Aberto")
                {
                    desabilitar_botoes();
                    btnFazer_Orcamento.Enabled = true;
                }
                if (Convert.ToString(dtResumo.SelectedRows[0].Cells[5].Value) != "Aberto")
                {
                    desabilitar_botoes();                    
                    btnAtualizar_Orcamento.Enabled = true;                    
                }              
            }
        }

        private void Home_Dash_Click(object sender, EventArgs e)
        {
            desabilitar_botoes();
            dtResumo.ClearSelection();
        }        

        private void btnFazer_Orcamento_Click(object sender, EventArgs e)
        {            
            fcaServico instancia_servico = new fcaServico();
            instancia_servico.Owner = this;
            instancia_servico.TopLevel = false;
            instancia_servico.AutoScroll = true;            
            this.Hide();
            fprincipal.instancia_servico = instancia_servico;
            fprincipal.pDashArea.Controls.Add(instancia_servico);            
            instancia_servico.Show();
            instancia_servico.cbCliente.Items.Clear();
            instancia_servico.Encher_CbServicos();

            int id = Convert.ToInt32(dtResumo.SelectedRows[0].Cells[0].Value);
            Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
            OS_BLL osBLL = new OS_BLL();           
            modelo = osBLL.Dados_OrcamentoDAL(id);

            instancia_servico.tbNumeroOS.Text = modelo.Id.ToString();
            instancia_servico.tbAtendente.Text = modelo.Atendente;
            instancia_servico.tbData.Text = modelo.Data.ToString();            
            instancia_servico.dtClientes.DataSource = osBLL.Mostrar_NomeCliente_PorIDDAL(modelo.ClienteId);           
            instancia_servico.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            instancia_servico.cbCategoria.Text = modelo.Equipamento.ToString();
            instancia_servico.tbMarca.Text = modelo.Marca.ToString();
            instancia_servico.tbModelo.Text = modelo.Modelo.ToString();
            instancia_servico.tbNumeroSerie.Text = modelo.Sn.ToString();
            instancia_servico.btnAbrirOS.Text = "Reemitir";
            instancia_servico.btnVoltarHome.Visible = true;

            // Selecionando os Dados no Banco de Dados, "Splitando" e Armazenando-os em Array's.
            string[] itensChkList = modelo.ChkList.ToString().Split(',');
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

            instancia_servico.rtbInfoIniciais.Text = modelo.Obs.ToString();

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
            instancia_servico.fprincipal = fprincipal;
            instancia_servico.home = this;
            fprincipal.Filtro_Pesquisa("servico");
            fprincipal.lbMarcador.Top = fprincipal.btnOS.Top;
        }      

        private void btnAprovar_Orcamento_Click(object sender, EventArgs e) //botão AtualizarOS
        {
            fcaServico instancia_servico = new fcaServico();
            instancia_servico.Owner = this;
            instancia_servico.TopLevel = false;
            instancia_servico.AutoScroll = true;            
            this.Hide();
            fprincipal.pDashArea.Controls.Add(instancia_servico);
            instancia_servico.Show();
            int id = Convert.ToInt32(dtResumo.SelectedRows[0].Cells[0].Value);           

            OS_BLL osBLL = new OS_BLL();
            Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
            modelo = osBLL.Dados_OrcamentoDAL(id);
            instancia_servico.tbNumeroOS.Text = modelo.Id.ToString();
            instancia_servico.tbAtendente.Text = modelo.Atendente;
            instancia_servico.tbData.Text = modelo.Data.ToString();
            instancia_servico.dtClientes.DataSource = osBLL.Mostrar_NomeCliente_PorIDDAL(modelo.ClienteId);            
            instancia_servico.cbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            instancia_servico.cbCategoria.Text = modelo.Equipamento.ToString();
            instancia_servico.tbMarca.Text = modelo.Marca.ToString();
            instancia_servico.tbModelo.Text = modelo.Modelo.ToString();
            instancia_servico.tbNumeroSerie.Text = modelo.Sn.ToString();
            instancia_servico.nudConclusao.Value = modelo.Previsao;
            instancia_servico.tbUltimaAlteracao.Text = modelo.UltimaAlteracao.ToString();                 

            // Selecionando os Dados no Banco de Dados, "Splitando" e Armazenando-os em Array's.
            string[] itensChkList = modelo.ChkList.ToString().Split(',');
            instancia_servico.Criar_ChkList();
            // Consultando se os índices das Arrays são iguais aos itens do CHKList, e caso sim, os "Checkando".
            foreach (string c in itensChkList)
            {
                for (int z = 0; z <= instancia_servico.checkedListBoxEqp.Items.Count -1; z++)
                {
                    if (instancia_servico.checkedListBoxEqp.Items[z].ToString() == c)
                        instancia_servico.checkedListBoxEqp.SetItemChecked(z, true);
                }
            }

            instancia_servico.rtbInfoIniciais.Text = modelo.Obs.ToString();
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
            instancia_servico.tbItem.Visible = false;
            instancia_servico.tbPrecoItem.Visible = false;            
            instancia_servico.label17.Visible = false;
            instancia_servico.label18.Visible = false;
            instancia_servico.label19.Visible = false;
            instancia_servico.cbOrcamento.Visible = false;
            instancia_servico.btnAddServico.Visible = false;
            instancia_servico.btnAddItem.Visible = false;
            instancia_servico.nudConclusao.Enabled = false;
            instancia_servico.rtbObsTec.Enabled = false;
            instancia_servico.btnOrcamento.Location = new Point(568, 60);
            instancia_servico.dtServicos.Location = new Point(99, 106);
            instancia_servico.dtServicos.Columns.Clear();            
            instancia_servico.dtServicos.DataSource = osBLL.Encher_Tabela_ServicosDAL(Convert.ToInt32(modelo.Id));
            instancia_servico.dtServicos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            instancia_servico.rtbObsTec.Text = osBLL.Texto_OrcamentoDAL(id).ToString();
            Decimal valor = 0;
            int i = 0;
            foreach (DataGridViewRow row in instancia_servico.dtServicos.Rows)
            {
                valor = valor + Convert.ToDecimal(instancia_servico.dtServicos.Rows[i].Cells[2].Value);               
                i++;
            }
            if (dtResumo.SelectedRows[0].Cells[5].Value.ToString() == "Concluído" || dtResumo.SelectedRows[0].Cells[5].Value.ToString() == "Concluído - A Retirar")
            {
                instancia_servico.btnAvancar4.Visible = true;
                instancia_servico.tbServicoConcluido.Text = modelo.UltimaAlteracao.ToString();
                instancia_servico.imagem_finalizar.Image = instancia_servico.imagens_verdes.Images[4];
                OS_BLL osBll = new OS_BLL();                
                instancia_servico.tbDataRetirada.Text = Convert.ToString(DateTime.Now);
                //Teste se  o equipamento ja foi retirado pelo cliente
                if (osBll.Equipamento_RetiradoDAL(Convert.ToInt32(instancia_servico.tbNumeroOS.Text)) == true)
                {                    
                    instancia_servico.pSituacao.Visible = false;
                    instancia_servico.lbServicoConcluido.Text = modelo.UltimaAlteracao.ToString();
                    instancia_servico.pConcluido.Visible = false;
                    instancia_servico.lbDataRetirada.Text = osBll.Data_Equipamento_foi_RetiradoDAL(Convert.ToInt32(instancia_servico.tbNumeroOS.Text));
                }
                instancia_servico.tabPage.SelectTab(4);
            }
            else
            {
                instancia_servico.tabPage.SelectTab(3);
            }
            instancia_servico.lbValor.Text = "Valor : " + Convert.ToString(valor) + " R$";                        
            instancia_servico.cbAtual.Text = dtResumo.SelectedRows[0].Cells[5].Value.ToString();
            instancia_servico.imagem_orcamento.Image = instancia_servico.imagens_verdes.Images[2];
            instancia_servico.imagem_equipamento.Image = instancia_servico.imagens_verdes.Images[1];
            instancia_servico.imagem_reparo.Image = instancia_servico.imagens_verdes.Images[3];
            if (instancia_servico.cbAtual.Text != "Aguardando Aprovação")
            {
                instancia_servico.btnOrcamento.Visible = false;
            }
            instancia_servico.btnOrcamento.Text = "Reemitir";
            instancia_servico.fprincipal = fprincipal;
            instancia_servico.home = this;
            fprincipal.Filtro_Pesquisa("servico");
            fprincipal.lbMarcador.Top = fprincipal.btnOS.Top;
        }

        private void ckbResumo_CheckedChanged(object sender, EventArgs e)
        {            
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
            if (ckbResumo.Checked == true)
            {                
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_FinalizadosDAL();
                dtResumo.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);                
            }
            if (ckbResumo.Checked == false)
            {
                dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_DAL();
                dtResumo.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            dtResumo.ClearSelection();
            btnAtualizar_Orcamento.Enabled = false;
        }
        
        private void picAberto_Click(object sender, EventArgs e)
        {
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
               dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Aberto");
               dtResumo.ClearSelection();
               ckbResumo.Checked = false;
        }

        private void picAprovado_Click(object sender, EventArgs e)
        {
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
               dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Orçamento Aprovado");
               dtResumo.ClearSelection();
               ckbResumo.Checked = false;
        }

        private void picServico_Click(object sender, EventArgs e)
        {
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
               dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_Icone_emExecucaoDAL();               
               dtResumo.ClearSelection();
               ckbResumo.Checked = false;
        }

        private void picAguardando_Click(object sender, EventArgs e)
        {
            Home_Dash_BLL hdbll = new Home_Dash_BLL();
            dtResumo.DataSource = hdbll.Encher_Tabela_Resumo_IconesDAL("Aguardando Aprovação");
            dtResumo.ClearSelection();
            ckbResumo.Checked = false;
        }

        private void dtResumo_DoubleClick(object sender, EventArgs e)
        {
            if (btnFazer_Orcamento.Enabled == true)
            {
                btnFazer_Orcamento_Click(sender, e);
            }
            if (btnAtualizar_Orcamento.Enabled == true)
            {
                btnAprovar_Orcamento_Click(sender, e);
            }
        }
    }
}