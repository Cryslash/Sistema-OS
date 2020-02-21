using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Interface_UI
{
    public partial class fcaCliente : Form
    {
        public fcaCliente()
        {            
            InitializeComponent();            
        }      

        // --------- Funções e Metodos ---------\\
        private void Habilitar_Edicao()
        {
            btnNovo.Enabled = false;
            btnCancelar.Enabled = true;
            btnGravar.Enabled = true;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;
        }
        public void Desabilitar_Edicao()
        {
            btnNovo.Enabled = true;
            btnCancelar.Enabled = false;
            btnGravar.Enabled = false;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void Desabilitar_Campos()
        {          
            tbNome.Enabled = false;
            tbCpf.Enabled = false;
            tbEndereco.Enabled = false;
            tbBairro.Enabled = false;
            tbCidade.Enabled = false;
            tbCep.Enabled = false;
            tbFone.Enabled = false;
            tbCel.Enabled = false;
            tbEmail.Enabled = false;
            cbEstado.Enabled = false;
            btnNovo.Focus();
        }

        private void Habilitar_Campos()
        {         
            tbNome.Enabled = true;
            tbCpf.Enabled = true;
            tbEndereco.Enabled = true;
            tbBairro.Enabled = true;
            tbCidade.Enabled = true;
            tbCep.Enabled = true;
            tbFone.Enabled = true;
            tbCel.Enabled = true;
            tbEmail.Enabled = true;
            cbEstado.Enabled = true;
            tbNome.Focus();
        }

        private void Limpar_campos()
        {
            tbId.Text = " id";
            tbNome.Text = " nome*";
            tbCpf.Text = " cpf /cnpj";
            tbEndereco.Text = " rua, nº";
            tbBairro.Text = " bairro";
            tbCidade.Text = " cidade";
            tbCep.Text = " cep";
            tbFone.Text = " fone*";
            tbCel.Text = " cel.";
            tbEmail.Text = " e-mail";
            cbEstado.Text = " uf";                     
        }

        private void Mostrar_Id()
        {
            Clientes_DAL clienteDal = new Clientes_DAL();
            Modelo_Cliente cliente = new Modelo_Cliente();
            cliente = clienteDal.Buscar_Id();
            tbId.Text = Convert.ToString(cliente.Id + 1);
        }

        public void Listar_Clientes()
        {
            try
            {
                Clientes_BLL clienteBLL = new Clientes_BLL();
                dtClientes.DataSource = clienteBLL.Listar_ClientesDAL();
                dtClientes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);              
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro na Conexão com o banco de dados." + erro, "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --------- Botões ---------\\
        private void BtnNovo_Click(object sender, EventArgs e)
        {
            Habilitar_Edicao();
            Habilitar_Campos();
            Mostrar_Id();
            dtClientes.ClearSelection();
            dtClientes.Enabled = false;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Limpar_campos();
            Desabilitar_Edicao();
            Desabilitar_Campos();
            dtClientes.ClearSelection();
            dtClientes.Enabled = true;
        }

        private void BtnGravar_Click(object sender, EventArgs e)
        {
            Modelo_Cliente cliente = new Modelo_Cliente();
            Clientes_BLL clienteBLL = new Clientes_BLL();
            if (tbNome.Text != " nome*") { cliente.Nome = tbNome.Text; }
            else { cliente.Nome = ""; }
            if (tbCpf.Text != " cpf /cnpj") { cliente.Cpf = tbCpf.Text; }
            else { cliente.Cpf = ""; }
            if (tbEndereco.Text != " rua, nº") { cliente.Endereco = tbEndereco.Text; }
            else { cliente.Endereco = ""; }
            if (tbBairro.Text != " bairro") { cliente.Bairro = tbBairro.Text; }
            else { cliente.Bairro = ""; }
            if (tbCidade.Text != " cidade") { cliente.Cidade = tbCidade.Text; }
            else { cliente.Cidade = ""; }
            if (tbCep.Text != " cep") { cliente.Cep = tbCep.Text; }
            else { cliente.Cep = ""; }
            if (cbEstado.Text != " uf") { cliente.Estado = cbEstado.Text; }
            else { cliente.Estado = ""; }
            if (tbFone.Text != " fone*") { cliente.Fone = tbFone.Text; }
            else { cliente.Fone = ""; }
            if (tbCel.Text != " cel.") { cliente.Cel = tbCel.Text; }
            else { cliente.Cel = ""; }
            if (tbEmail.Text != " e-mail") { cliente.Email = tbEmail.Text; }
            else { cliente.Email = ""; }


            // -------- Função Editar
            if (dtClientes.Enabled == true)
            {
                try
                {
                    if (cliente.Nome != "" && cliente.Fone != "")
                    {
                        cliente.Id = Convert.ToInt32(tbId.Text);
                        clienteBLL.Editar_ClienteDAL(cliente);
                        MessageBox.Show("Edição Concluida com Sucesso.", "Mensagem do Sistema",
                                         MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Desabilitar_Edicao();
                        Limpar_campos();
                        Desabilitar_Campos();
                        Listar_Clientes();
                        dtClientes.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Informe os Campos Necessários.",
                            "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show("Erro ao Editar as informações." + erro,
                                    "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

            // -------- Função Gravar
            if (dtClientes.Enabled != true)
            {
                try
                {
                    if (cliente.Nome != "" && cliente.Fone != "")
                    {
                        clienteBLL.Gravar_ClienteDAL(cliente);
                        MessageBox.Show("Salvo com Sucesso.", "Mensagem do Sistema",
                                         MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Desabilitar_Edicao();
                        Limpar_campos();
                        Desabilitar_Campos();
                        Listar_Clientes();
                        dtClientes.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Informe os Campos Necessários.",
                            "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show("Erro ao Gravar as informações." + erro,
                                    "Mensagem do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }

        // --------- Eventos ---------\\
        private void fcaCliente_Load(object sender, EventArgs e)
        {
            Listar_Clientes();
            dtClientes.ClearSelection();
        }

        private void Corrigir_Cores()
        {
            tbId.ForeColor = Color.Black;
            tbNome.ForeColor = Color.Black;
            tbCpf.ForeColor = Color.Black;
            tbEndereco.ForeColor = Color.Black;
            tbBairro.ForeColor = Color.Black;
            tbCidade.ForeColor = Color.Black;
            cbEstado.ForeColor = Color.Black;
            tbCep.ForeColor = Color.Black;
            tbFone.ForeColor = Color.Black;
            tbCel.ForeColor = Color.Black; ;
            tbEmail.ForeColor = Color.Black;
        }

        private void TbId_Enter(object sender, EventArgs e)
        {
            tbId.ForeColor = Color.Black;
            if (tbId.Text == " id")
            {
                tbId.Text = "";                
            }            
        }

        private void TbId_Leave(object sender, EventArgs e)
        {
            if (tbId.Text == "")
            {
                tbId.ForeColor = Color.LightGray;
                tbId.Text = " id";
            }
        }

        private void TbNome_Enter(object sender, EventArgs e)
        {
            tbNome.ForeColor = Color.Black;
            if (tbNome.Text == " nome*")
            {
                tbNome.Text = "";                
            }            
        }

        private void TbNome_Leave(object sender, EventArgs e)
        {            
            if (tbNome.Text == "")
            {
                tbNome.ForeColor = Color.LightGray;
                tbNome.Text = " nome*";
            }
        }

        private void TbCpf_Enter(object sender, EventArgs e)
        {
            tbCpf.ForeColor = Color.Black;
            if (tbCpf.Text == " cpf /cnpj")
            {
                tbCpf.Text = "";                
            }            
        }

        private void TbCpf_Leave(object sender, EventArgs e)
        {
            if (tbCpf.Text == "")
            {
                tbCpf.ForeColor = Color.LightGray;
                tbCpf.Text = " cpf /cnpj";
            }
        }

        private void TbEndereco_Enter(object sender, EventArgs e)
        {
            tbEndereco.ForeColor = Color.Black;
            if (tbEndereco.Text == " rua, nº")
            {
                tbEndereco.Text = "";                
            }
        }

        private void TbEndereco_Leave(object sender, EventArgs e)
        {
            if (tbEndereco.Text == "")
            {
                tbEndereco.ForeColor = Color.LightGray;
                tbEndereco.Text = " rua, nº";
            }
        }

        private void TbBairro_Enter(object sender, EventArgs e)
        {
            tbBairro.ForeColor = Color.Black;
            if (tbBairro.Text == " bairro")
            {
                tbBairro.Text = "";                
            }
        }

        private void TbBairro_Leave(object sender, EventArgs e)
        {
            
            if (tbBairro.Text == "")
            {                
                tbBairro.Text = " bairro";
                tbBairro.ForeColor = Color.LightGray;
            }
        }

        private void TbCidade_Enter(object sender, EventArgs e)
        {
            tbCidade.ForeColor = Color.Black;
            if (tbCidade.Text == " cidade")
            {
                tbCidade.Text = "";                
            }
        }

        private void TbCidade_Leave(object sender, EventArgs e)
        {
            if (tbCidade.Text == "")
            {
                tbCidade.ForeColor = Color.LightGray;
                tbCidade.Text = " cidade";
            }
        }

        private void TbCep_Enter(object sender, EventArgs e)
        {
            tbCep.ForeColor = Color.Black;
            if (tbCep.Text == " cep")
            {
                tbCep.Text = "";                
            }
        }

        private void TbCep_Leave(object sender, EventArgs e)
        {            
            if (tbCep.Text == "")
            {
                tbCep.ForeColor = Color.LightGray;
                tbCep.Text = " cep";
            }
        }

        private void TbFone_Enter(object sender, EventArgs e)
        {
            tbFone.ForeColor = Color.Black;
            if (tbFone.Text == " fone*")
            {
                tbFone.Text = "";               
            }
        }

        private void TbFone_Leave(object sender, EventArgs e)
        {
            if (tbFone.Text == "")
            {
                tbFone.ForeColor = Color.LightGray;
                tbFone.Text = " fone*";
            }
        }

        private void TbCel_Enter(object sender, EventArgs e)
        {
            tbCel.ForeColor = Color.Black;
            if (tbCel.Text == " cel.")
            {
                tbCel.Text = "";                
            }
        }

        private void TbCel_Leave(object sender, EventArgs e)
        {            
            if (tbCel.Text == "")
            {
                tbCel.ForeColor = Color.LightGray;
                tbCel.Text = " cel.";
            }
        }

        private void TbEmail_Enter(object sender, EventArgs e)
        {
            tbEmail.ForeColor = Color.Black;
            if (tbEmail.Text == " e-mail")
            {
                tbEmail.Text = "";                
            }
        }

        private void TbEmail_Leave(object sender, EventArgs e)
        {            
            if (tbEmail.Text == "")
            {
                tbEmail.ForeColor = Color.LightGray;
                tbEmail.Text = " e-mail";
            }
        }

        private void cbEstado_Enter(object sender, EventArgs e)
        {
            cbEstado.ForeColor = Color.Black;
            if (cbEstado.Text == " uf")
            {
                cbEstado.Text = "";               
            }
        }

        private void cbEstado_Leave(object sender, EventArgs e)
        {
            if (cbEstado.Text == "")
            {
                cbEstado.ForeColor = Color.LightGray;
                cbEstado.Text = " uf";
            }
        }

        private void dtClientes_Click(object sender, EventArgs e)
        {
            if (dtClientes.SelectedRows.Count == 1)
            {
                if (btnNovo.Enabled == true)
                {
                    btnEditar.Enabled = true;
                    btnExcluir.Enabled = true;
                }
                lbNomeCliente.Text = dtClientes.SelectedRows[0].Cells[1].Value.ToString();
                Home_Dash_BLL hdBLL = new Home_Dash_BLL();                
                dtOS.DataSource = hdBLL.Encher_Tabela_OS_DAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
                dtOS.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);                
                dtOS.ClearSelection();
            }          
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Excluir Cliente?", "Mensagem do Sistema",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Clientes_BLL clienteBLL = new Clientes_BLL();
                    clienteBLL.Excluir_ClienteDAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
                    MessageBox.Show("Excluido com Sucesso", "Mensagem do Sistema",
                                     MessageBoxButtons.OK,MessageBoxIcon.Information);
                    Listar_Clientes();
                }
            }
            catch(Exception erro)
            {
                MessageBox.Show("Erro ao Excluir Cliente."+erro, "Mensagem do Sistema",
                                 MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Habilitar_Edicao();
            Habilitar_Campos();
            dtClientes.Enabled = true;
            tbId.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[0].Value);
            tbNome.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[1].Value); 
            tbCpf.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[2].Value);
            tbEndereco.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[3].Value);
            tbBairro.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[4].Value);
            tbCidade.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[5].Value);
            tbCep.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[6].Value);
            cbEstado.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[7].Value);
            tbFone.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[8].Value);
            tbCel.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[9].Value);
            tbEmail.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[10].Value);
            Corrigir_Cores();
        }

        private void tabPage1_MouseClick(object sender, MouseEventArgs e)
        {
            dtClientes.ClearSelection();
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;
            lbNomeCliente.Text = "...";
            for (int i = 0; i < dtOS.RowCount; i++)
            {
                dtOS.Rows[i].DataGridView.Columns.Clear();
            }
            lbNomeDescricao.Text = "...";
            tbEquipamento.Text = "";
            tbMarca.Text = "";
            tbModelo.Text = "";
            tbNumSerie.Text = "";
            rtbCheckList.Text = "";
            rtbObsInicial.Text = "";
            rtbParecer.Text = "";
            for (int i = 0; i < dtDescricaoOS.RowCount; i++)
            {
                dtDescricaoOS.Rows[i].DataGridView.Columns.Clear();
            }
            tabPage2_MouseClick(sender, e);
        }

        private void dtOS_Click(object sender, EventArgs e)
        {
            if (dtOS.SelectedRows.Count == 1)
            {
                Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                OS_BLL osbll = new OS_BLL();
                modelo = osbll.Dados_OrcamentoDAL(Convert.ToInt32(dtOS.SelectedRows[0].Cells[0].Value));
                lbNomeDescricao.Text = dtClientes.SelectedRows[0].Cells[1].Value.ToString() + " > OS N°: " + modelo.Id;

                tbEquipamento.Text = modelo.Equipamento;
                tbMarca.Text = modelo.Marca;
                tbModelo.Text = modelo.Modelo;
                tbNumSerie.Text = modelo.Sn;
                rtbCheckList.Text = modelo.ChkList;
                rtbObsInicial.Text = modelo.Obs;
                rtbParecer.Text = osbll.Texto_OrcamentoDAL(modelo.Id).ToString();
                dtDescricaoOS.DataSource = osbll.Encher_Tabela_ServicosDAL(modelo.Id);
                dtDescricaoOS.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dtDescricaoOS.ClearSelection();
            }
        }

        private void dtOS_DoubleClick(object sender, EventArgs e)
        {
            tabControl1.SelectTab(2);
        }

        private void dtClientes_DoubleClick(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);
        }

        private void tabPage2_MouseClick(object sender, MouseEventArgs e)
        {
            dtOS.ClearSelection();
            lbNomeDescricao.Text = "...";
            tbEquipamento.Text = "";
            tbMarca.Text = "";
            tbModelo.Text = "";
            tbNumSerie.Text = "";
            rtbCheckList.Text = "";
            rtbObsInicial.Text = "";
            rtbParecer.Text = "";
            for (int i = 0; i < dtDescricaoOS.RowCount; i++)
            {
                dtDescricaoOS.Rows[i].DataGridView.Columns.Clear();
            }
        }   
    }    
}
