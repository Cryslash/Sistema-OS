using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Reflection;
using Correios.CEP;
using CPFeCNPJ;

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
            btnNovo.BackColor = Color.FromArgb(147, 147, 147);
            btnNovo.Image = imgPretas.Images[0];
            btnCancelar.BackColor = Color.FromArgb(242,82,68);
            btnCancelar.Image = imgBrancas.Images[2];
            btnGravar.BackColor = Color.FromArgb(242,82,68);
            btnGravar.Image = imgBrancas.Images[1];
            btnEditar.BackColor = Color.FromArgb(147, 147, 147);
            btnEditar.Image = imgPretas.Images[3];
            btnExcluir.BackColor = Color.FromArgb(147, 147, 147);
            btnExcluir.Image = imgPretas.Images[4];
        }
        public void Desabilitar_Edicao()
        {
            btnNovo.Enabled = true;
            btnCancelar.Enabled = false;
            btnGravar.Enabled = false;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;
            btnNovo.BackColor = Color.FromArgb(242, 82, 68);
            btnNovo.Image = imgBrancas.Images[0];
            btnCancelar.BackColor = Color.FromArgb(147, 147, 147);
            btnCancelar.Image = imgPretas.Images[2];
            btnGravar.BackColor = Color.FromArgb(147, 147, 147);
            btnGravar.Image = imgPretas.Images[1];
            btnEditar.BackColor = Color.FromArgb(147, 147, 147);
            btnEditar.Image = imgPretas.Images[3];
            btnExcluir.BackColor = Color.FromArgb(147, 147, 147);
            btnExcluir.Image = imgPretas.Images[4];
        }
        private void Desabilitar_Campos()
        {
            tbNome.Enabled = false;
            tbCpf.Enabled = false;
            tbEndereco.Enabled = false;
            tbNumero.Enabled = false;
            tbBairro.Enabled = false;
            tbCidade.Enabled = false;
            tbCep.Enabled = false;
            tbFone.Enabled = false;
            tbFone2.Enabled = false;
            tbEmail.Enabled = false;
            cbEstado.Enabled = false;
            btnNovo.Focus();
        }
        private void Habilitar_Campos()
        {
            tbNome.Enabled = true;
            tbCpf.Enabled = true;
            tbEndereco.Enabled = true;
            tbNumero.Enabled = true;
            tbBairro.Enabled = true;
            tbCidade.Enabled = true;
            tbCep.Enabled = true;
            tbFone.Enabled = true;
            tbFone2.Enabled = true;
            tbEmail.Enabled = true;
            cbEstado.Enabled = true;
            tbCpf.Focus();
        }
        private void Limpar_campos()
        {
            tbId.Text = "id";
            tbData.Text = "data/cadastro";
            tbNome.Text = " nome*";
            tbCpf.Mask = "";
            tbCpf.Text = " cpf/cnpj";
            tbEndereco.Text = " rua";
            tbNumero.Text = " nº";
            tbBairro.Text = " bairro";
            tbCidade.Text = " cidade";
            tbCep.Mask = "";
            tbCep.Text = " cep";
            tbFone.Mask = "";
            tbFone.Text = " fone*";
            tbFone2.Mask = "";
            tbFone2.Text = " fone 2";
            tbEmail.Text = " e-mail";
            cbEstado.Text = " uf";
        }
        private void Mostrar_Id()
        {
            Clientes_DAL clienteDal = new Clientes_DAL();
            Modelo_Cliente cliente = new Modelo_Cliente();
            cliente = clienteDal.Buscar_Id();
            tbId.Text = Convert.ToString(cliente.Id + 1);
            tbData.Text = DateTime.Now.ToString("dd/MM/yyyy H:mm");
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
            limparDtOS();
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            dtClientes.Enabled = true;
            dtClientes.ClearSelection();
            Limpar_campos();
            Desabilitar_Edicao();
            Desabilitar_Campos();
            limparDtOS();
            lbNomeCliente.Text = "Selecione um cliente na aba anterior.";
        }
        private void BtnGravar_Click(object sender, EventArgs e)
        {
            Modelo_Cliente cliente = new Modelo_Cliente();
            Clientes_BLL clienteBLL = new Clientes_BLL();

            cliente.Data = Convert.ToDateTime(tbData.Text);
            cliente.Nome = tbNome.Text != " nome" ? tbNome.Text : String.Empty;
            cliente.Cpf = tbCpf.Text != " cpf/cnpj" ? tbCpf.Text : String.Empty;            
            if (tbNumero.Text == " nº") { tbNumero.Text = "s/n"; }
            cliente.Endereco = (tbEndereco.Text != " rua" && tbNumero.Text != " nº") ? tbEndereco.Text + ", " + tbNumero.Text : String.Empty;
            cliente.Bairro = tbBairro.Text != " bairro" ? tbBairro.Text : String.Empty;
            cliente.Cidade = tbCidade.Text != " cidade" ? tbCidade.Text : String.Empty;
            cliente.Cep = tbCep.Text != " cep" ? tbCep.Text : String.Empty;
            cliente.Estado = cbEstado.Text != " uf" ? cbEstado.Text : String.Empty;
            cliente.Fone = tbFone.Text != " fone*" ? tbFone.Text : String.Empty;
            cliente.Cel = tbFone2.Text != " fone 2" ? tbFone2.Text : String.Empty;
            cliente.Email = tbEmail.Text != " e-mail" ? tbEmail.Text : String.Empty;

            //if (tbNome.Text != " nome*") { cliente.Nome = tbNome.Text; }
            //else { cliente.Nome = ""; }
            //if (tbCpf.Text != " cpf/cnpj") { cliente.Cpf = tbCpf.Text; }
            //else { cliente.Cpf = ""; }
            //if (tbNumero.Text == " nº") { tbNumero.Text = "s/n"; }
            //if (tbEndereco.Text != " rua" && tbNumero.Text != " nº") { cliente.Endereco = tbEndereco.Text + ", " + tbNumero.Text; }
            //else { cliente.Endereco = ""; }
            //if (tbBairro.Text != " bairro") { cliente.Bairro = tbBairro.Text; }
            //else { cliente.Bairro = ""; }
            //if (tbCidade.Text != " cidade") { cliente.Cidade = tbCidade.Text; }
            //else { cliente.Cidade = ""; }
            //if (tbCep.Text != " cep") { cliente.Cep = tbCep.Text; }
            //else { cliente.Cep = ""; }
            //if (cbEstado.Text != " uf") { cliente.Estado = cbEstado.Text; }
            //else { cliente.Estado = ""; }
            //if (tbFone.Text != " fone*") { cliente.Fone = tbFone.Text; }
            //else { cliente.Fone = ""; }
            //if (tbFone2.Text != " fone 2") { cliente.Cel = tbFone2.Text; }
            //else { cliente.Cel = ""; }
            //if (tbEmail.Text != " e-mail") { cliente.Email = tbEmail.Text; }
            //else { cliente.Email = ""; }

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
            picAuthenticationCPF.Image = null;
            limparDtOS();
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Habilitar_Edicao();
            Habilitar_Campos();
            dtClientes.Enabled = true;
            tbId.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[0].Value);
            tbData.Text = Convert.ToDateTime(dtClientes.SelectedRows[0].Cells[1].Value).ToString("dd/MM/yyyy H:mm");
            tbNome.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[2].Value);
            tbCpf.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[3].Value);
            string endereco = Convert.ToString(dtClientes.SelectedRows[0].Cells[4].Value);
            tbEndereco.Text = endereco != string.Empty ? endereco.Substring(0, endereco.IndexOf(",")).Trim() : String.Empty;
            tbNumero.Text = endereco.Substring(endereco.IndexOf(",") + 1).Trim();
            tbBairro.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[5].Value);
            tbCidade.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[6].Value);
            tbCep.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[7].Value);
            cbEstado.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[8].Value);
            tbFone.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[9].Value);
            tbFone2.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[10].Value);
            tbEmail.Text = Convert.ToString(dtClientes.SelectedRows[0].Cells[11].Value);
            Corrigir_Cores();
            limparDtOS();            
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
                                     MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listar_Clientes();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao Excluir Cliente." + erro, "Mensagem do Sistema",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            limparDtOS();            
        }
        // --------- Buscar CEP
        public void BuscarCep(string cep)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(cep))
                {
                    cepConsulta endereco = correiosCEP.GetAddress(cep);

                    if (endereco.Cep != null)
                    {
                        tbCidade.Text = endereco.Cidade;
                        cbEstado.Text = endereco.UF;
                        tbBairro.Text = endereco.Bairro;
                        tbEndereco.Text = endereco.Rua;
                        tbEndereco.ForeColor = Color.FromArgb(51,51,51);
                        tbBairro.ForeColor = Color.FromArgb(51,51,51);
                        tbCidade.ForeColor = Color.FromArgb(51,51,51);
                        cbEstado.ForeColor = Color.FromArgb(51,51,51);
                    }
                    else
                    {
                        MessageBox.Show("CEP não localizado", "Informação.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch
            {
                MessageBox.Show("CEP não localizado, verifique se digitou corretamente ou se tem conexão com a internet.", "Informação.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ---------- Imagem Validação CPF CNPJ
        PictureBox picAuthenticationCPF = new PictureBox();

        private void AuthenticationIMG(bool test)
        {
            picAuthenticationCPF.Size = new Size(18, 18);
            picAuthenticationCPF.Location = new Point(485,134);            
            picAuthenticationCPF.SizeMode = PictureBoxSizeMode.StretchImage;

            picAuthenticationCPF.Image = test == true ? imgPretas.Images[5] : imgPretas.Images[6];
            var hint = test == true ? "Documento válido." : "Documento inválido.";

            toolTip1.SetToolTip(picAuthenticationCPF, hint);

            pageClientes.Controls.Add(picAuthenticationCPF);
        }        

        // --------- Tab Control -------- \\
                
        private void MoveLine(Panel p)
        {            
            pLine.Size = new Size(p.Width - 5, 5);
            pLine.Location = new Point(p.Location.X + 5, 0);
        }

        private void pCadastro_Click(object sender, EventArgs e)
        {
            MoveLine(pCadastro);
            tabControl1.SelectTab(0);
        }

        private void pOS_Click(object sender, EventArgs e)
        {
            MoveLine(pOS);
            tabControl1.SelectTab(1);
            if (dtClientes.SelectedRows.Count == 0)
                limparDtOS();
        }

        private void pDescricao_Click(object sender, EventArgs e)
        {
            MoveLine(pDescricao);
            tabControl1.SelectTab(2);
        }

        private void lblCadastro_Click(object sender, EventArgs e)
        {
            pCadastro_Click(sender, e);
        }

        private void lblOS_Click(object sender, EventArgs e)
        {
            pOS_Click(sender, e);
        }
        private void lbDescricao_Click(object sender, EventArgs e)
        {
            pDescricao_Click(sender, e);
        }

        // --------- Eventos ---------\\
        private void fcaCliente_Load(object sender, EventArgs e)
        {
            Listar_Clientes();
            dtClientes.ClearSelection();            
        }

        private void Corrigir_Cores()
        {
            tbId.ForeColor = Color.FromArgb(51,51,51);
            tbNome.ForeColor = Color.FromArgb(51,51,51);
            tbCpf.ForeColor = Color.FromArgb(51,51,51);
            tbEndereco.ForeColor = Color.FromArgb(51,51,51);
            tbNumero.ForeColor = Color.FromArgb(51,51,51);
            tbBairro.ForeColor = Color.FromArgb(51,51,51);
            tbCidade.ForeColor = Color.FromArgb(51,51,51);
            cbEstado.ForeColor = Color.FromArgb(51,51,51);
            tbCep.ForeColor = Color.FromArgb(51,51,51);
            tbFone.ForeColor = Color.FromArgb(51,51,51);
            tbFone2.ForeColor = Color.FromArgb(51,51,51); ;
            tbEmail.ForeColor = Color.FromArgb(51,51,51);
        }

        private void TbId_Enter(object sender, EventArgs e)
        {
            tbId.ForeColor = Color.FromArgb(51,51,51);
            if (tbId.Text == "id")
            {
                tbId.Text = "";
            }
        }

        private void TbId_Leave(object sender, EventArgs e)
        {
            if (tbId.Text == "")
            {
                tbId.ForeColor = Color.LightGray;
                tbId.Text = "id";
            }
        }

        private void TbNome_Enter(object sender, EventArgs e)
        {
            tbNome.ForeColor = Color.FromArgb(51,51,51);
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
            tbCpf.ForeColor = Color.FromArgb(51,51,51);
            if (tbCpf.Text == " cpf/cnpj")
            {
                tbCpf.Text = "";
            }
            if (tbCpf.Text.Length == 14)
            {
                tbCpf.Mask = "000,000,000-00";
            }
            tbCpf.Mask = "";
            tbCpf.Text = tbCpf.Text;
        }

        private void TbCpf_Leave(object sender, EventArgs e)
        {
            bool isCpf = false;

            if (dtClientes.Enabled == true)
                isCpf = true;

            if (tbCpf.Text == "")
            {
                tbCpf.ForeColor = Color.LightGray;
                tbCpf.Text = " cpf/cnpj";
                picAuthenticationCPF.Image = null;
            }

            if (tbCpf.Text.Length == 11)
            {
                tbCpf.Mask = "000,000,000-00";
                tbCpf.Text = tbCpf.Text;
                isCpf = true;
                AuthenticationIMG(ValidarCPF.IsCpf(tbCpf.Text));
            }
            if (tbCpf.Text.Length == 14 && isCpf == false)
            {
                tbCpf.Mask = "00,000,000/0000-00";
                tbCpf.Text = tbCpf.Text;
                AuthenticationIMG(ValidarCNPJ.IsCnpj(tbCpf.Text));
            }
        }

        private void TbEndereco_Enter(object sender, EventArgs e)
        {
            tbEndereco.ForeColor = Color.FromArgb(51,51,51);
            if (tbEndereco.Text == " rua")
            {
                tbEndereco.Text = "";
            }
        }

        private void TbEndereco_Leave(object sender, EventArgs e)
        {
            if (tbEndereco.Text == "")
            {
                tbEndereco.ForeColor = Color.LightGray;
                tbEndereco.Text = " rua";
            }
        }

        private void TbNumero_Enter(object sender, EventArgs e)
        {
            tbNumero.ForeColor = Color.FromArgb(51,51,51);
            if (tbNumero.Text == " nº")
            {
                tbNumero.Text = "";
            }
        }

        private void TbNumero_Leave(object sender, EventArgs e)
        {
            if (tbNumero.Text == "")
            {
                tbNumero.ForeColor = Color.LightGray;
                tbNumero.Text = " nº";
            }
        }

        private void TbBairro_Enter(object sender, EventArgs e)
        {
            tbBairro.ForeColor = Color.FromArgb(51,51,51);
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
            tbCidade.ForeColor = Color.FromArgb(51,51,51);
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
            tbCep.ForeColor = Color.FromArgb(51,51,51);
            if (tbCep.Text == " cep")
            {
                tbCep.Text = "";
            }
        }

        private void TbCep_Leave(object sender, EventArgs e)
        {
            if (tbCep.Text == "" || tbCep.Text.Trim() == "-")
            {
                tbCep.Mask = "";
                tbCep.ForeColor = Color.LightGray;
                tbCep.Text = " cep";
            }
            if (tbCep.Text.Length == 8 || tbCep.Text.Length == 9)
            {
                tbCep.Mask = "00000-000";
                tbCep.Text = tbCep.Text;
                BuscarCep(tbCep.Text);
            }
        }

        private void TbFone_Enter(object sender, EventArgs e)
        {
            tbFone.ForeColor = Color.FromArgb(51,51,51);
            if (tbFone.Text == " fone*")
            {
                tbFone.Text = "";
            }
            if (tbFone.Text.Length == 14 || tbFone.Text.Length == 10) //14
            {
                tbFone.Mask = "(00) 0000-0000";
            }
            if (tbFone.Text.Length == 15 || tbFone.Text.Length == 11)
            {
                tbFone.Mask = "(00) 00000-0000";
            }
            tbFone.Mask = "";
            tbFone.Text = tbFone.Text;
        }

        private void TbFone_Leave(object sender, EventArgs e)
        {
            if (tbFone.Text == "" || tbFone.Text.Trim() == "(  )     -" || tbFone.Text.Trim() == "(  )      -")
            {
                tbFone.Mask = "";
                tbFone.ForeColor = Color.LightGray;
                tbFone.Text = " fone*";
            }
            if (tbFone.Text.Length == 14 || tbFone.Text.Length == 10)
            {
                tbFone.Mask = "(00) 0000-0000";
                tbFone.Text = tbFone.Text;
            }
            if (tbFone.Text.Length == 15 || tbFone.Text.Length == 11)
            {
                tbFone.Mask = "(00) 00000-0000";
                tbFone.Text = tbFone.Text;
            }
        }

        private void TbFone2_Enter(object sender, EventArgs e)
        {
            tbFone2.ForeColor = Color.FromArgb(51,51,51);
            if (tbFone2.Text == " fone 2")
            {
                tbFone2.Text = "";
            }
            if (tbFone2.Text.Length == 14 || tbFone2.Text.Length == 10) //14
            {
                tbFone2.Mask = "(00) 0000-0000";
            }
            if (tbFone2.Text.Length == 15 || tbFone2.Text.Length == 11)
            {
                tbFone2.Mask = "(00) 00000-0000";
            }
            tbFone2.Mask = "";
            tbFone2.Text = tbFone2.Text;
        }

        private void TbFone2_Leave(object sender, EventArgs e)
        {
            if (tbFone2.Text == "" || tbFone2.Text.Trim() == "(  )     -" || tbFone2.Text.Trim() == "(  )      -")
            {
                tbFone2.Mask = "";
                tbFone2.ForeColor = Color.LightGray;
                tbFone2.Text = " fone 2";
            }
            if (tbFone2.Text.Length == 14 || tbFone2.Text.Length == 10)
            {
                tbFone2.Mask = "(00) 0000-0000";
                tbFone2.Text = tbFone2.Text;
            }
            if (tbFone2.Text.Length == 15 || tbFone2.Text.Length == 11)
            {
                tbFone2.Mask = "(00) 00000-0000";
                tbFone2.Text = tbFone2.Text;
            }
        }

        private void TbEmail_Enter(object sender, EventArgs e)
        {
            tbEmail.ForeColor = Color.FromArgb(51,51,51);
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
            cbEstado.ForeColor = Color.FromArgb(51,51,51);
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
                    btnEditar.BackColor = Color.FromArgb(242, 82, 68);
                    btnEditar.Image = imgBrancas.Images[3];
                    btnExcluir.BackColor = Color.FromArgb(242, 82, 68);
                    btnExcluir.Image = imgBrancas.Images[4];
                }
                lbNomeCliente.Text = dtClientes.SelectedRows[0].Cells[2].Value.ToString();
                ckbOcultar.Visible = true;
                Home_Dash_BLL hdBLL = new Home_Dash_BLL();
                dtOS.DataSource = hdBLL.Encher_Tabela_OS_DAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
                //dtOS.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dtOS.ClearSelection();
                //Ajustando tamanho das colunas.
                dtOS.Columns[1].Width = 150;
                dtOS.Columns[2].Width = 250;
                dtOS.Columns[3].Width = 200;
                dtOS.Columns[4].Width = 250;
                ckbOcultar.Checked = false;
            }
        }
        
        private void limparDtOS()
        {
            for (int i = 0; i < dtOS.RowCount; i++)
            {
                dtOS.Rows[i].DataGridView.Columns.Clear();
            }
        }

        private void limparDtDescricaoOS()
        {
            for (int i = 0; i < dtDescricaoOS.RowCount; i++)
            {
                //  dtDescricaoOS.Rows[i].DataGridView.Columns.Clear();
                dtDescricaoOS.Rows[i].DataGridView.Rows.Clear();
            }            
        }

        private void tabPage1_MouseClick(object sender, MouseEventArgs e)
        {
            dtClientes.ClearSelection();
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;
            btnEditar.BackColor = Color.FromArgb(147, 147, 147);
            btnEditar.Image = imgPretas.Images[3];
            btnExcluir.BackColor = Color.FromArgb(147, 147, 147);
            btnExcluir.Image = imgPretas.Images[4];
            lbNomeCliente.Text = "Selecione um cliente na aba anterior.";
            ckbOcultar.Visible = false;
            limparDtOS();
            limparDtDescricaoOS();
            tabPage2_MouseClick(sender, e);
        }

        private void dtOS_Click(object sender, EventArgs e)
        {
            if (dtOS.SelectedRows.Count == 1)
            {
                lNumOS.Font = new Font("Keep Calm Med", 18, FontStyle.Bold);
                lNumOS.ForeColor = Color.FromArgb(242, 62, 68);
                lNumOS.Height = 50;
                lNumOS.Location = new Point(lbNomeCliente.Width + 20, 39);
                lNumOS.Text = " OS: " + Convert.ToString(dtOS.SelectedRows[0].Cells[0].Value);
               // lNumOS.BringToFront();
                pageDesc.Controls.Add(lNumOS);

                Modelo_Dados_Orcamento modelo = new Modelo_Dados_Orcamento();
                OS_BLL osbll = new OS_BLL();
                modelo = osbll.Dados_OrcamentoDAL(Convert.ToInt32(dtOS.SelectedRows[0].Cells[0].Value));                
                lbNomeDescricao.Text = dtClientes.SelectedRows[0].Cells[2].Value.ToString();
                

                dtEquipamento.Rows.Clear();
                dtEquipamento.Rows.Add(modelo.Equipamento, modelo.Marca, modelo.Modelo, modelo.Sn);                
                rtbCheckList.Text = modelo.ChkList;
                tbNomeTec.Text = modelo.Tecnico;
                tbDesconto.Text = modelo.Desconto.ToString("0.00");
                rtbObsInicial.Text = modelo.Obs;
                rtbParecer.Text = osbll.Texto_OrcamentoDAL(modelo.Id).ToString();
                                
                dtDescricaoOS.Rows.Clear();
                //dtDescricaoOS.DataSource = osbll.Encher_Tabela_ServicosDAL(modelo.Id);
                DataTable tabela = osbll.Encher_Tabela_ServicosDAL(modelo.Id);

                foreach (DataRow row in tabela.Rows)
                {
                    var codS = row["Cód. S"] == DBNull.Value ? "-" : row["Cód. S"];
                    var codP = row["Cód. P"] == DBNull.Value ? "-" : row["Cód. P"];
                                    
                    dtDescricaoOS.Rows.Add(codS, codP, row[2], row[3]);
                }                                
                dtDescricaoOS.ClearSelection();
            }
        }

        private void dtOS_DoubleClick(object sender, EventArgs e)
        {
            tabControl1.SelectTab(2);
            MoveLine(pDescricao);
        }

        private void dtClientes_DoubleClick(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);
            MoveLine(pOS);
        }

        private void tabPage2_MouseClick(object sender, MouseEventArgs e)
        {
            dtOS.ClearSelection();
            lbNomeDescricao.Text = "Selecione uma OS na aba anterior.";
            dtEquipamento.Rows.Clear();
            tbNomeTec.Text = "";
            rtbCheckList.Text = "";
            rtbObsInicial.Text = "";
            rtbParecer.Text = "";
            limparDtDescricaoOS();            
        }

        private void fcaCliente_KeyDown(object sender, KeyEventArgs e)
        {
            //Atalho para os botoes da guia Cadastro.
            if (e.KeyCode == Keys.F2)
            {
                btnNovo.PerformClick();
            }
            if (e.KeyCode == Keys.F3)
            {
                btnGravar.PerformClick();
            }
            if (e.KeyCode == Keys.F4)
            {
                btnCancelar.PerformClick();
            }
            if (e.KeyCode == Keys.F5)
            {
                btnEditar.PerformClick();
            }
            if (e.KeyCode == Keys.F6)
            {
                btnExcluir.PerformClick();
            }
            //Navegar entre as Guias.
            if (e.Control && e.KeyCode == Keys.D1)
            {
                tabControl1.SelectedTab = pageClientes;
                MoveLine(pCadastro);
            }
            if (e.Control && e.KeyCode == Keys.D2)
            {
                tabControl1.SelectedTab = pageOS;
                MoveLine(pOS);
            }
            if (e.Control && e.KeyCode == Keys.D3)
            {
                tabControl1.SelectedTab = pageDesc;
                MoveLine(pDescricao);
            }
        }
        //Anular o CTRL + TAB
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab))
            {
                //       Fazer nada !!
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void dtClientes_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dtClientes.SelectedRows.Count == 1)
            {
                if (btnNovo.Enabled == true)
                {
                    btnEditar.Enabled = true;
                    btnExcluir.Enabled = true;
                    btnEditar.BackColor = Color.FromArgb(242,82,68);
                    btnExcluir.BackColor = Color.FromArgb(242,82,68);
                }
                lbNomeCliente.Text = dtClientes.SelectedRows[0].Cells[2].Value.ToString();
                Home_Dash_BLL hdBLL = new Home_Dash_BLL();
                dtOS.DataSource = hdBLL.Encher_Tabela_OS_DAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
                dtOS.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dtOS.ClearSelection();
            }
        }

        private void dtOS_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                dtOS_Click(sender, e);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Home_Dash_BLL hdBLL = new Home_Dash_BLL();
            if (ckbOcultar.Checked == true)
            {
                dtOS.DataSource = hdBLL.Encher_Tabela_OS_Ocultar_DAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
            }
            if (ckbOcultar.Checked == false)
            {
                dtOS.DataSource = hdBLL.Encher_Tabela_OS_DAL(Convert.ToInt32(dtClientes.SelectedRows[0].Cells[0].Value));
            }
            dtOS.ClearSelection();
            //Ajustando tamanho das colunas.
            dtOS.Columns[1].Width = 150;
            dtOS.Columns[2].Width = 250;
            dtOS.Columns[3].Width = 200;
            dtOS.Columns[4].Width = 250;
        }
    }
}