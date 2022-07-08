using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Reflection;
using System.Xml.Serialization;
using System.IO;
using System.Runtime.Remoting.Channels;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System.Windows.Forms.VisualStyles;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Management;

namespace Interface_UI
{   
     public partial class Cfg_Dash : Form
     {
          string usuario, nivel;
        //Cria e instancia as classes nescessárias.
        Cfg_BLL cfg = null;
        Modelo_Login modelo = null;

        public Cfg_Dash(string s ,string n)
          {
              InitializeComponent();
                //variaveis globais.
                usuario = s;
                nivel = n;
                
                //Testa se o usuario logado é administrador.
                //Se não for remove as paginas do metrotabcontrol.
                if (n != "administrador")
                {
                tabControl1.TabPages.Remove(mtbGeral);
                tabControl1.TabPages.Remove(mtbCategorias);
                tabControl1.TabPages.Remove(mtbServicos);
                tabControl1.TabPages.Remove(mtbItens);

            }
            //Criando a classe de criptografia
            Cryptography cry = new Cryptography();
            cfg = new Cfg_BLL();
            //Bloqueia as abas caso a licença não seja válida.
            if (cfg.Ler_PeriodoDAL() == null || cfg.Ler_PeriodoDAL() == string.Empty)
            {
                tabControl1.TabPages.Remove(mtbGeral);
                tabControl1.TabPages.Remove(mtbUsuarios);
                tabControl1.TabPages.Remove(mtbCategorias);
                tabControl1.TabPages.Remove(mtbServicos);
                tabControl1.TabPages.Remove(mtbItens);
                pGeral.Visible = false;
                pUsuario.Visible = false;
                pCategorias.Visible = false;
                pServicos.Visible = false;
                pItens.Visible = false;
                pRegistro.Location = new Point(0,0);
                MoveLine(pRegistro);
            }
            else
            {
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                { }
                else if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) >
                    Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    tabControl1.TabPages.Remove(mtbGeral);
                    tabControl1.TabPages.Remove(mtbUsuarios);
                    tabControl1.TabPages.Remove(mtbCategorias);
                    tabControl1.TabPages.Remove(mtbServicos);
                    tabControl1.TabPages.Remove(mtbItens);
                    pGeral.Visible = false;
                    pUsuario.Visible = false;
                    pCategorias.Visible = false;
                    pServicos.Visible = false;
                    pItens.Visible = false;
                    pRegistro.Location = new Point(0, 0);
                    MoveLine(pRegistro);
                }
            }

            Control.CheckForIllegalCrossThreadCalls = false;
        }
        //Mover pelas Abas clicando nos paineis.
        private void MoveLine(Panel p)
        {
            pLine.Size = new Size(p.Width - 5, 5);
            pLine.Location = new Point(p.Location.X + 5, 0);
        }

        private void pGeral_Click(object sender, EventArgs e)
        {
            MoveLine(pGeral);
            tabControl1.SelectTab(0);
        }

        private void pUsuario_Click(object sender, EventArgs e)
        {
            MoveLine(pUsuario);
            tabControl1.SelectTab(1);
        }

        private void pServicos_Click(object sender, EventArgs e)
        {
            MoveLine(pServicos);
            tabControl1.SelectTab(3);
        }

        private void pCategorias_Click(object sender, EventArgs e)
        {
            MoveLine(pCategorias);
            tabControl1.SelectTab(2);
        }

        private void pRegistro_Click(object sender, EventArgs e)
        {
            MoveLine(pRegistro);
            if (pRegistro.Location.X == 107)
                tabControl1.SelectTab(1);
            else if (pRegistro.Location.X == 0)
                tabControl1.SelectTab(0);
            else if (pRegistro.Location.X == 546)
            tabControl1.SelectTab(5);
        }

        private void pSobre_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(4);
            MoveLine(pItens);
        }

        private void lblSobre_Click(object sender, EventArgs e)
        {
            pSobre_Click(sender, e);
        }

        //Mover pelas Abas clicando nos labels.
        private void lblGeral_Click(object sender, EventArgs e)
        {
            pGeral_Click(sender, e);
        }

        private void lblUsuarios_Click(object sender, EventArgs e)
        {
            pUsuario_Click(sender, e);
        }

        private void lblServicos_Click(object sender, EventArgs e)
        {
            pServicos_Click(sender, e);
        }

        private void lblCategorias_Click(object sender, EventArgs e)
        {
            pCategorias_Click(sender, e);
        }

        private void lblRegistro_Click(object sender, EventArgs e)
        {
            pRegistro_Click(sender, e);
        }

        //Método de criptografia de uma via.
        private string Criptografar_Md5Hash(string s)
          {
             MD5 md5hash = MD5.Create();
             byte[] data = md5hash.ComputeHash(Encoding.UTF8.GetBytes(s));
             StringBuilder sBuilder = new StringBuilder();
         
             for (int i = 0; i < data.Length; i++)
             {
               sBuilder.Append(data[i].ToString("x2"));
             }
             return sBuilder.ToString();
          }

         //Trocar a senha.           
          private void Cfg_Dash_Load(object sender, EventArgs e)
          {
            //Criando e instanciando as classes que serão utilizadas.
            Cfg_BLL cfg = new Cfg_BLL();
            Cryptography cry = new Cryptography();            
            //Chamando o Painel de usuário
            panel_maker();

            if (nivel == "administrador")
            {
                //Preechendo campos com informaçoes.
                Atualizar_dtServicos();
                Atualizar_dtCategoria();
                Atualizar_dtItem();
                Carregar_Dados_Empresa();
                //Preenchendo os campos de envio de email.
                string[] email_info = new string[4];
                email_info = cfg.Buscar_Conta_EmailDAL();
                tbAccount.Text = email_info[0];
                if (email_info[1] == string.Empty)
                    tbAccountPass.Text = string.Empty;
                else
                    tbAccountPass.Text = cry.Decrypt(email_info[1]);
                tbTitulo.Text = email_info[2];
                rtbMenssage.Text = email_info[3];
            }
            else
            {
                //Modificando e ocultando alguns paineis do tabcontrol.
                pUsuario.Visible = false;
                pCategorias.Visible = false;
                pServicos.Visible = false;
                pItens.Visible = false;
                pRegistro.Location = new Point(107, 0);
            }
            //Testando se o HardwareID da máquina é igual ao HID salvo no DB.
            //O HID salvo no DB é o HID da máquina que fez a ativação do sistema.
            string HID = cfg.Ler_HardwareIDDAL();
            if (HID == HardwareID.Get_HardwareId || HID == string.Empty)
            {
                //Passando o ID do Hardware para o textbox HId.
                tbHId.Text = HardwareID.Get_HardwareId;
            }
            else
            {
                tbHId.Text = "Essa instalação está operando em caráter secundário.";
                btnRegistrar.Visible = false;
            }
            if (cfg.Ler_PeriodoDAL() != string.Empty)
            {
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    if (cfg.Ler_RegistroDAL() != string.Empty)
                    {
                        tbKey.Text = cfg.Ler_RegistroDAL();
                        tbKey.Enabled = false;
                        lblPeriodo.Text = String.Format("O Sistema está permanentemente ativado.");
                        lblPeriodo.Visible = true;
                        btnRegistrar.Enabled = false;
                    }
                }
                else
                {
                    //Verifica se o a chave de acesso é válida. 
                    if (cfg.Ler_RegistroDAL() != string.Empty && Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <= Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                    {
                        //Passa as informações da chave de acesso para os campos.
                        tbKey.Text = cfg.Ler_RegistroDAL();
                        tbKey.Enabled = false;
                        lblPeriodo.Text = String.Format("O Sistema está ativado para uso do dia {0}\n até o dia {1}.", cfg.Ler_Data_AtivacaoDAL().ToString("dd/MM/yyyy"),
                            cry.Decrypt(cfg.Ler_PeriodoDAL()));
                        lblPeriodo.Visible = true;
                        btnRegistrar.Enabled = false;
                    }
                }
            }
          }
          private void Cfg_Dash_Click(object sender, EventArgs e)
          {
            //Ajustando a propriedade de alguns elementos.
             btnEditarServico.Enabled = false;
             btnDeletarServico.Enabled = false;            
             btnEditarCat.Enabled = false;
             btnDeletarCat.Enabled = false;
             btnEditarItem.Enabled = false;
             btnExcluirItem.Enabled = false;
             dtServicos.ClearSelection();
             dtCategoria.ClearSelection();
             dtItens.ClearSelection();
          }         
          //Serviços
          private void Habilitar_Edicao()
          {
            //Ajustando a propriedade de alguns elementos.
             tbServico.Enabled = true;
             tbValor.Enabled = true;
             cbCategoria.Enabled = true;
             btnNovoServico.Enabled = false;
             btnConfirmarServico.Enabled = true;
             btnCancelarServico.Enabled = true;
             btnEditarServico.Enabled = false;
             btnDeletarServico.Enabled = false;
             dtServicos.Enabled = false;
             tbServico.Focus();
          }         
          private void Desabilitar_Edicao()
          {
            //Ajustando a propriedade de alguns elementos.
             tbServico.Enabled = false;
             tbValor.Enabled = false;
             cbCategoria.Enabled = false;
             btnNovoServico.Enabled = true;
             btnConfirmarServico.Enabled = false;
             btnCancelarServico.Enabled = false;
             btnEditarServico.Enabled = false;
             btnDeletarServico.Enabled = false;
             dtServicos.Enabled = true;
          }
        //Limpando campos do serviço.
          private void Limpar_Campos_Servicos()
          {
             tbId.Clear();
             tbServico.Clear();
             tbValor.Clear();
             cbCategoria.Items.Clear();
          }
          private void Atualizar_dtServicos()
          {
            //teste para saber se a aba serviço vai está abilitada.
            if (cfg.Ler_PeriodoDAL() != null && cfg.Ler_PeriodoDAL() != string.Empty)
            {
                cfg = new Cfg_BLL();
                Cryptography cry = new Cryptography();
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    dtServicos.DataSource = cfg.Encher_Tabela_ServicosDAL();
                    dtServicos.Columns[1].Width = 450;
                    dtServicos.Columns[2].Width = 175;
                    dtServicos.Columns[3].Width = 175;
                }
                else if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <=
                   Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    dtServicos.DataSource = cfg.Encher_Tabela_ServicosDAL();
                    dtServicos.Columns[1].Width = 450;
                    dtServicos.Columns[2].Width = 175;
                    dtServicos.Columns[3].Width = 175;
                }
            }
          }           
          private void btnNovoServico_Click(object sender, EventArgs e)
          {
             Limpar_Campos_Servicos();
             Habilitar_Edicao();
             cfg = new Cfg_BLL();
            //Busca a última ID cadastrada no banco de dados e soma mais 1.
             tbId.Text = Convert.ToString(cfg.Buscar_Servico_IDDAL() + 1);
          }         
          private void btnCancelarServico_Click(object sender, EventArgs e)
          {
             Limpar_Campos_Servicos();
             Desabilitar_Edicao();
          }
        //Passando as informações contidas na datatable Serviços para os campos para edição.
        private void btnEditarServico_Click(object sender, EventArgs e)
        {
            tbId.Text = dtServicos.SelectedRows[0].Cells[0].Value.ToString();
            tbServico.Text = dtServicos.SelectedRows[0].Cells[1].Value.ToString();
            tbValor.Text = dtServicos.SelectedRows[0].Cells[2].Value.ToString();
            cbCategoria.Text = dtServicos.SelectedRows[0].Cells[3].Value.ToString();
            Habilitar_Edicao();
            cbCategoria_DropDown(sender, e);
            for (int i = 0; i <= cbCategoria.Items.Count - 1; i++)
            {
                cbCategoria.SelectedIndex = i;
                if (cbCategoria.SelectedItem.ToString() == dtServicos.SelectedRows[0].Cells[3].Value.ToString())
                {                    
                    break;
                }
            }
        }
        private void dtServicos_Click(object sender, EventArgs e)
          {
            if (dtServicos.SelectedRows.Count != 0)
            {
                btnEditarServico.Enabled = true;
                btnDeletarServico.Enabled = true;
            }
          }
          private void btnConfirmarServico_Click(object sender, EventArgs e)
          {
             if (tbServico.Text == string.Empty || tbValor.Text == string.Empty)
             {
                MessageBox.Show("Verifique se as informações foram corretamente inseridas",
                    "Gerenciar Serviços.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
             }
             else
             {
                cfg = new Cfg_BLL();
                Modelo_Servico servico = new Modelo_Servico();
                servico.Id = Convert.ToInt32(tbId.Text);
                servico.Servico = tbServico.Text;
                servico.Valor = Convert.ToDecimal(tbValor.Text);
                servico.Categoria = cfg.Buscar_CategoriaDAL(cbCategoria.Text);
                int teste = cfg.Buscar_Servico_IDDAL() + 1;
         
                if (tbId.Text == Convert.ToString(teste))
                {                    
                   cfg.Gravar_ServicoDAL(servico);
                   MessageBox.Show("Serviço Cadastrado com Sucesso.",
                       "Gerenciar Serviços.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {                    
                   cfg.Atualizar_ServicoDAL(servico);
                   MessageBox.Show("Serviço Atualizado com Sucesso.",
                       "Gerenciar Serviços.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Atualizar_dtServicos();
                Desabilitar_Edicao();
             }
          }         
          private void dtServicos_DoubleClick(object sender, EventArgs e)
          {
             btnEditarServico.PerformClick();
          }           
          private void btnDeletarServico_Click(object sender, EventArgs e)
          {
             if (MessageBox.Show("Deseja Excluir o Serviço?", "Gerenciar Serviços.", MessageBoxButtons.YesNo
                     , MessageBoxIcon.Question) == DialogResult.Yes)
             {
                try
                {
                   cfg = new Cfg_BLL();
                   cfg.Apagar_ServicoDAL(Convert.ToInt32(dtServicos.SelectedRows[0].Cells[0].Value));
                   MessageBox.Show("Serviço Apagado com Sucesso.", "Gerenciar Serviço", MessageBoxButtons.OK,
                       MessageBoxIcon.Information);
                   Atualizar_dtServicos();
                   Desabilitar_Edicao();
                   Limpar_Campos_Servicos();
                }
                catch 
                {                    
                   MessageBox.Show("Erro ao Apagar Serviço", "Gerenciar Serviços.", MessageBoxButtons.OK,
                       MessageBoxIcon.Error);                    
                }               
             }            
          }
        
        //Itens
        private void Habilitar_Edicao_Itens()
        {
            //Ajustando a propriedade de alguns elementos.
            tbItem.Enabled = true;
            tbItemMarca.Enabled = true;
            tbItemModelo.Enabled = true;
            tbItemValor.Enabled = true;
            cbCategoriaItem.Enabled = true;
            btnNovoItem.Enabled = false;
            btnConfirmarItem.Enabled = true;
            btnCancelarItem.Enabled = true;
            btnEditarItem.Enabled = false;
            btnExcluirItem.Enabled = false;
            dtItens.Enabled = false;
            tbItem.Focus();
        }
        private void Desabilitar_Edicao_Itens()
        {
            //Ajustando a propriedade de alguns elementos.
            tbItem.Enabled = false;
            tbItemMarca.Enabled = false;
            tbItemModelo.Enabled = false;
            tbItemValor.Enabled = false;
            cbCategoriaItem.Enabled = false;
            btnNovoItem.Enabled = true;
            btnConfirmarItem.Enabled = false;
            btnCancelarItem.Enabled = false;
            btnEditarItem.Enabled = false;
            btnExcluirItem.Enabled = false;
            dtItens.Enabled = true;
        }
        //Limpando campos do serviço.
        private void Limpar_Campos_Itens()
        {
            tbItemID.Clear();
            tbItem.Clear();
            tbItemMarca.Clear();
            tbItemModelo.Clear();
            tbItemValor.Clear();
            cbCategoriaItem.Items.Clear();
        }
        private void Atualizar_dtItem()
        {
            //teste para saber se a aba serviço vai está abilitada.
            if (cfg.Ler_PeriodoDAL() != null && cfg.Ler_PeriodoDAL() != string.Empty)
            {
                cfg = new Cfg_BLL();
                Cryptography cry = new Cryptography();
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    dtItens.DataSource = cfg.Encher_Tabela_ItensDAL();
                    dtItens.Columns[1].Width = 200;
                    dtItens.Columns[2].Width = 200;
                    dtItens.Columns[3].Width = 200;
                }
                else if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <=
                   Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    dtItens.DataSource = cfg.Encher_Tabela_ItensDAL();
                    dtItens.Columns[1].Width = 200;
                    dtItens.Columns[2].Width = 200;
                    dtItens.Columns[3].Width = 200;
                }
            }
        }


        //Categoria
        private void Habilitar_Edicao_CAT()
          {
             tbCategoria.Enabled = true;
             tbChkList.Enabled = true;
             btnNovaCat.Enabled = false;
             btnConfirmarCat.Enabled = true;
             btnCancelarCat.Enabled = true;
             btnEditarCat.Enabled = false;
             btnDeletarCat.Enabled = false;
             dtCategoria.Enabled = false;
             tbCategoria.Focus();
          }         
          private void Desabilitar_Edicao_CAT()
          {
             tbCategoria.Enabled = false;
             tbChkList.Enabled = false;
             btnNovaCat.Enabled = true;
             btnConfirmarCat.Enabled = false;
             btnCancelarCat.Enabled = false;
             btnEditarCat.Enabled = false;
             btnDeletarCat.Enabled = false;
             dtCategoria.Enabled = true;
          }         
          private void Limpar_Campos_Servicos_CAT()
          {
             tbCatID.Clear();
             tbCategoria.Clear();
             tbChkList.Clear();
          }
          private void btnNovaCat_Click(object sender, EventArgs e)
          {
             Limpar_Campos_Servicos_CAT();
             Habilitar_Edicao_CAT();
             cfg = new Cfg_BLL();
             tbCatID.Text = Convert.ToString(cfg.Buscar_Categoria_IDDAL() + 1);
          }         
          private void btnCancelarCat_Click(object sender, EventArgs e)
          {
             Limpar_Campos_Servicos_CAT();
             Desabilitar_Edicao_CAT();
          }
          private void Atualizar_dtCategoria()
          {
            //teste para saber se a aba categoria vai está abilitada.
            if (cfg.Ler_PeriodoDAL() != null && cfg.Ler_PeriodoDAL() != string.Empty)
            {
                cfg = new Cfg_BLL();
                Cryptography cry = new Cryptography();
                if (cry.Decrypt(cfg.Ler_PeriodoDAL()).Length == 5)
                {
                    dtCategoria.DataSource = cfg.Encher_Tabela_CategoriaDAL();
                    dtCategoria.Columns[1].Width = 200;
                    dtCategoria.Columns[2].Width = 600;
                }
                else if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <=
               Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    dtCategoria.DataSource = cfg.Encher_Tabela_CategoriaDAL();
                    dtCategoria.Columns[1].Width = 200;
                    dtCategoria.Columns[2].Width = 600;
                }
            }
          }         
          private void btnConfirmarCat_Click(object sender, EventArgs e)
          {
             if (tbCategoria.Text == "")
             {
                MessageBox.Show("Verifique se as informações foram corretamente inseridas",
                    "Gerenciar Serviços.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
             }
             else
             {
                cfg = new Cfg_BLL();
                Modelo_Categoria categoria = new Modelo_Categoria();
                categoria.ID = Convert.ToInt32(tbCatID.Text);
                categoria.Categoria = tbCategoria.Text;
                categoria.ChkList = tbChkList.Text;
                int teste = cfg.Buscar_Categoria_IDDAL() + 1;
         
                if (tbCatID.Text == Convert.ToString(teste))
                {
                   cfg.Gravar_CategoriaDAL(categoria);
                   MessageBox.Show("Categoria Cadastrada com Sucesso.",
                       "Gerenciar Categorias.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                   cfg.Atualizar_CategoriaDAL(categoria);
                   MessageBox.Show("Categoria Atualizada com Sucesso.",
                       "Gerenciar Categorias.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Atualizar_dtCategoria();
                Desabilitar_Edicao_CAT();
             }
          }         
          private void dtCategoria_Click(object sender, EventArgs e)
          {
            if (dtCategoria.SelectedRows.Count != 0)
            {
                btnEditarCat.Enabled = true;
                btnDeletarCat.Enabled = true;
            }
          }
          private void dtCategoria_DoubleClick(object sender, EventArgs e)
          {
             btnEditarCat.PerformClick();
          }         
          private void btnEditarCat_Click(object sender, EventArgs e)
          {
             tbCatID.Text = dtCategoria.SelectedRows[0].Cells[0].Value.ToString();
             tbCategoria.Text = dtCategoria.SelectedRows[0].Cells[1].Value.ToString();
             tbChkList.Text = dtCategoria.SelectedRows[0].Cells[2].Value.ToString();
             Habilitar_Edicao_CAT();
          }         
          private void btnDeletarCat_Click(object sender, EventArgs e)
          {
             if (MessageBox.Show("Deseja Excluir a Categoria?", "Gerenciar Categoria.", MessageBoxButtons.YesNo
                     , MessageBoxIcon.Question) == DialogResult.Yes)
             {
                try
                {
                   cfg = new Cfg_BLL();
                   cfg.Apagar_CategoriaDAL(Convert.ToInt32(dtCategoria.SelectedRows[0].Cells[0].Value));
                   MessageBox.Show("Categoria Apagada com Sucesso.", "Gerenciar Categoria", MessageBoxButtons.OK,
                       MessageBoxIcon.Information);
                   Atualizar_dtCategoria();
                   Desabilitar_Edicao_CAT();
                   Limpar_Campos_Servicos_CAT();
                }
                catch
                {
                   MessageBox.Show("Erro ao Apagar Categoria", "Gerenciar Categoria.", MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                }
             }
          }          
          private void btnDadosEmpresa_Click(object sender, EventArgs e)
          {
              if (tbNomeEmpresa.Text == "")
              {
                  MessageBox.Show("O nome da Empresa deve ser informado.",
                      "Informação.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
              }
              else
              {
                  cfg = new Cfg_BLL();
                
                  Modelo_Dados_Empresa dados = new Modelo_Dados_Empresa();
                  dados.Nome = tbNomeEmpresa.Text;
                  dados.Endereco_1 = tbEndereco1.Text;
                  dados.Endereco_2 = tbEndereco2.Text;
                  dados.Telefone = tbTelefone.Text;
                  dados.Email = tbEmail.Text;
                  dados.Lema = tbLema.Text;
                  //dados.Logo = tbLogo.Text;
                  dados.Clausulas = rtbClausulas.Text;
                  
                 cfg.Atualizar_DadosDAL(dados);
                 XML_DB_Info.EditLogoPath(tbLogo.Text);

                 MessageBox.Show("As informações foram inseridas com sucesso.",
                     "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  Carregar_Dados_Empresa();

                Form F = null;
                foreach (Form f in Application.OpenForms.OfType<fPrincipal>())                
                if (f.Name == "fPrincipal")
                  F = f;
                
                foreach (Panel p in F.Controls.OfType<Panel>())
                {
                    if (p.Name == "pLeftBar")                    
                    foreach (Panel p2 in p.Controls.OfType<Panel>())                        
                      if (p2.Name == "pTitle")                            
                      foreach (Label l in p2.Controls.OfType<Label>())                                
                        if (l.Name == "lblNome_Empresa_1")
                        l.Text = tbNomeEmpresa.Text;
                }

                btnDadosEmpresa.BackColor = Color.FromArgb(147, 147, 147);
                btnDadosEmpresa.Image = imgListBtn.Images[0];
              }
              Desabilitar_Edição_Dados_Empresa();
          }    
          private void Carregar_Dados_Empresa()
          {
              XML_DB_Info xml = XML_DB_Info.LoadFromFile("cfg.xml");
              Modelo_Dados_Empresa dados = new Modelo_Dados_Empresa();
              Cfg_BLL cfg = new Cfg_BLL();
              dados = cfg.Buscar_DadosDAL();
              //Preenchendo as TextBoxes com os dados.
              tbNomeEmpresa.Text = dados.Nome;
              tbEndereco1.Text = dados.Endereco_1;
              tbEndereco2.Text = dados.Endereco_2;
              tbTelefone.Text = dados.Telefone;
              tbEmail.Text = dados.Email;
              tbLema.Text = dados.Lema;
            // tbLogo.Text = dados.Logo;
              tbLogo.Text = xml.LogoPath;
              rtbClausulas.Text = dados.Clausulas;
              //Preenchendo o PreView com os dados.
              lblNomeEmpresa.Text = dados.Nome;
              lblEndereco1.Text = dados.Endereco_1;
              lblEndereco2.Text = dados.Endereco_2;
              lblLema.Text = dados.Lema;
              lblTelefone.Text = dados.Telefone;
              lblEmail.Text = dados.Email;
              rtbPreviewClausulas.Text = dados.Clausulas;
              //if (dados.Logo != string.Empty)
              if (xml.LogoPath != string.Empty)
              {
                  pbLogo.Image = Image.FromFile(xml.LogoPath);
              }

              //Criando variaveis de posicionamento.
              int x = (pEmpresa.Size.Width - lblNomeEmpresa.Width) / 2;
              int x1 = (pEmpresa.Size.Width - lblEndereco1.Width) / 2;
              int x2 = (pEmpresa.Size.Width - lblEndereco2.Width) / 2;
              int x3 = (pEmpresa.Size.Width - lblLema.Width) / 2;
              int x4 = (pContato.Size.Width - lblEmail.Width) / 2;    
              int y = lblNomeEmpresa.Top;
              int y1 = lblEndereco1.Top;
              int y2 = lblEndereco2.Top;
              int y3 = lblLema.Top;
              int y4 = lblEmail.Top;
              //Posicionando e alinhando as labels do preview.
              lblNomeEmpresa.Location = new Point(x, y);
              lblEndereco1.Location = new Point(x1, y1);
              lblEndereco2.Location = new Point(x2, y2);
              lblLema.Location = new Point(x3, y3);
              lblEmail.Location = new Point(x4, y4);
          }    
          private void Habilitar_Edição_Dados_Empresa() 
          {
              tbNomeEmpresa.Enabled = true ;
              tbEndereco1.Enabled = true;
              tbEndereco2.Enabled = true;
              tbTelefone.Enabled = true;
              tbEmail.Enabled = true;
              tbLema.Enabled = true;
              btnDadosEmpresa.Enabled = true;
              btnEscolher_Logo.Enabled = true;
              rtbClausulas.Enabled = true;
              btnEditar.Enabled = false;              
          }          
          private void Desabilitar_Edição_Dados_Empresa()
          {
              tbNomeEmpresa.Enabled = false;
              tbEndereco1.Enabled = false;
              tbEndereco2.Enabled = false;
              tbTelefone.Enabled = false;
              tbEmail.Enabled = false;
              tbLema.Enabled = false;
              btnDadosEmpresa.Enabled = false;
              btnEscolher_Logo.Enabled = false;
              rtbClausulas.Enabled = false;
              btnEditar.Enabled = true;
          }          
          private void btnEscolher_Logo_Click(object sender, EventArgs e)
          {
              OpenFileDialog janela = new OpenFileDialog();
              //Título da janela Open File Dialog.
              janela.Title = "Abrir Imagem";
              //Filtros do Open File Dialog.
              janela.Filter = "All Files|*.*|JPG Image|*.jpg|PNG Image|*.png";
              if (janela.ShowDialog() == System.Windows.Forms.DialogResult.OK)
              {
                  tbLogo.Text = janela.FileName;
                  pbLogo.Image = Image.FromFile(janela.FileName);
              }             
          }        
          private void btnSalvarEmail_Click(object sender, EventArgs e)
          {
              Cfg_BLL cfg = new Cfg_BLL();
              Cryptography cry = new Cryptography();
              string[] s = new string[] { tbAccount.Text, cry.Encrypt(tbAccountPass.Text), tbTitulo.Text, rtbMenssage.Text };
              cfg.Gravar_Conta_EmailDAL(s);
              MessageBox.Show("As Informações Foram Salvas.", "Aviso do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
          }    
          private void btnRegistrar_Click(object sender, EventArgs e)
          {
              if (tbKey.Text != string.Empty)
              {
                  Cryptography cry = new Cryptography();
                  string key = cry.SerialKeyDecrypt(tbKey.Text);
                  string HId = key.Substring(0, key.IndexOf(" ")).Trim();                
                  if (tbHId.Text == HId)
                  {
                      string days = key.Substring(key.IndexOf(" ")).Trim();
                      Cfg_BLL cfg = new Cfg_BLL();
                      cfg.Gravar_RegistroDAL(tbKey.Text, cry.Encrypt(days));
                      cfg.Gravar_HardwareID(HId);
                      if (days.Length == 5)
                        MessageBox.Show(string.Format("O sistema foi Permanentemente Ativado."), "Registro do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                      else
                        MessageBox.Show(string.Format("O sistema foi Ativado para uso até {0}.", days),"Registro do Sistema.",MessageBoxButtons.OK,MessageBoxIcon.Information);
                      
                      fLogin login = new fLogin();
                      login.Show();
                      Application.Restart();
                      Environment.Exit(0);
                  }
                  else
                  {
                      MessageBox.Show(key);
                  }                  
              }
          }    
          private void btnCopyToClipboard_Click(object sender, EventArgs e)
          {
              Clipboard.SetText(tbHId.Text);
              MessageBox.Show("O Id do Hardware foi copiado para a área de transferência.", "Informação do Sistema",MessageBoxButtons.OK,MessageBoxIcon.Information);
          }    
          private void tbTelefone_Enter(object sender, EventArgs e)
          {
              if (tbTelefone.Text.Length == 14 || tbTelefone.Text.Length == 14)
              {
                  tbTelefone.Mask = "(00) 0000-0000";
              }
              if (tbTelefone.Text.Length == 15 || tbTelefone.Text.Length == 11)
              {
                  tbTelefone.Mask = "(00) 00000-0000";
              }
              tbTelefone.Mask = "";
              tbTelefone.Text = tbTelefone.Text;
          }    
          private void tbTelefone_Leave(object sender, EventArgs e)
          {
              if (tbTelefone.Text == "" || tbTelefone.Text.Trim() == "(  )     -" || tbTelefone.Text.Trim() == "(  )      -")
              {
                  tbTelefone.Mask = "";
                  tbTelefone.ForeColor = Color.LightGray;
                  tbTelefone.Text = " fone*";
              }
              if (tbTelefone.Text.Length == 14 || tbTelefone.Text.Length == 10)
              {
                  tbTelefone.Mask = "(00) 0000-0000";
                  tbTelefone.Text = tbTelefone.Text;
              }
              if (tbTelefone.Text.Length == 15 || tbTelefone.Text.Length == 11)
              {
                  tbTelefone.Mask = "(00) 00000-0000";
                  tbTelefone.Text = tbTelefone.Text;
              }
          }

        private void Cfg_Dash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1)
            {
                tabControl1.SelectedTab = mtbGeral;
                MoveLine(pGeral);
            }
            if (e.Control && e.KeyCode == Keys.D2)
            {
                tabControl1.SelectedTab = mtbUsuarios;
                MoveLine(pUsuario);
            }
            if (e.Control && e.KeyCode == Keys.D3)
            {
                tabControl1.SelectedTab = mtbCategorias;
                MoveLine(pCategorias);
            }
            if (e.Control && e.KeyCode == Keys.D4)
            {
                tabControl1.SelectedTab = mtbServicos;
                MoveLine(pServicos);
            }
            if (e.Control && e.KeyCode == Keys.D5)
            {
                tabControl1.SelectedTab = mtbItens;
                MoveLine(pItens);
            }
            if (e.Control && e.KeyCode == Keys.D6)
            {
                tabControl1.SelectedTab = mtbRegistro;
                MoveLine(pRegistro);
            }
            //Teclas de Atalho para a guia Serviços
            if (tabControl1.SelectedTab == mtbServicos )
            {
                if (e.KeyCode == Keys.F2)
                {
                    btnNovoServico.PerformClick();
                }
                if (e.KeyCode == Keys.F3)
                {
                    btnConfirmarServico.PerformClick();
                }
                if (e.KeyCode == Keys.F4)
                {
                    btnCancelarServico.PerformClick();
                }
                if (e.KeyCode == Keys.F5)
                {
                    btnEditarServico.PerformClick();
                }
                if (e.KeyCode == Keys.F6)
                {
                    btnDeletarServico.PerformClick();
                }
            }
            //Teclas de Atalho para a guia Itens
            if (tabControl1.SelectedTab == mtbItens)
            {
                if (e.KeyCode == Keys.F2)
                {
                    btnNovoItem.PerformClick();
                }
                if (e.KeyCode == Keys.F3)
                {
                    btnConfirmarItem.PerformClick();
                }
                if (e.KeyCode == Keys.F4)
                {
                    btnCancelarItem.PerformClick();
                }
                if (e.KeyCode == Keys.F5)
                {
                    btnEditarItem.PerformClick();
                }
                if (e.KeyCode == Keys.F6)
                {
                    btnExcluirItem.PerformClick();
                }
            }
            //Teclas de Atalhos para a guia Categoria.
            if (tabControl1.SelectedTab == mtbCategorias)
            {
                if (e.KeyCode == Keys.F2)
                {
                    btnNovaCat.PerformClick();
                }
                if (e.KeyCode == Keys.F3)
                {
                    btnConfirmarCat.PerformClick();
                }
                if (e.KeyCode == Keys.F4)
                {
                    btnCancelarCat.PerformClick();
                }
                if (e.KeyCode == Keys.F5)
                {
                    btnEditarCat.PerformClick();
                }
                if (e.KeyCode == Keys.F6)
                {
                    btnDeletarCat.PerformClick();
                }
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

        private void dtCategoria_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dtCategoria.SelectedRows.Count != 0)
            {
                btnEditarCat.Enabled = true;
                btnDeletarCat.Enabled = true;
            }
        }

        private void dtServicos_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dtServicos.SelectedRows.Count != 0)
            {
               btnEditarServico.Enabled = true;
               btnDeletarServico.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
          {
              Habilitar_Edição_Dados_Empresa();
              tbNomeEmpresa.Focus();
            btnDadosEmpresa.BackColor = Color.FromArgb(242, 82, 68);
            btnDadosEmpresa.Image = imgListBtn.Images[1];
          }

        //--- Peças
        private void btnNovoItem_Click(object sender, EventArgs e)
        {
            Limpar_Campos_Itens();
            Habilitar_Edicao_Itens();
            cfg = new Cfg_BLL();
            //Busca a última ID cadastrada no banco de dados e soma mais 1.
            tbItemID.Text = Convert.ToString(cfg.Buscar_Item_IDDAL() + 1);
        }

        private void btnConfirmarItem_Click(object sender, EventArgs e)
        {
            if (tbItem.Text == string.Empty || tbItemValor.Text == string.Empty)
            {
                MessageBox.Show("Verifique se as informações foram corretamente inseridas",
                    "Gerenciar Peças.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                cfg = new Cfg_BLL();
                Modelo_Item item = new Modelo_Item();
                item.Id = Convert.ToInt32(tbItemID.Text);
                item.Item = tbItem.Text;
                item.Marca = tbItemMarca.Text;
                item.Modelo = tbItemModelo.Text;
                item.Valor = Convert.ToDecimal(tbItemValor.Text);
                item.Categoria = cfg.Buscar_CategoriaDAL(cbCategoriaItem.Text);
                int teste = cfg.Buscar_Item_IDDAL() + 1;

                if (tbItemID.Text == Convert.ToString(teste))
                {
                    cfg.Gravar_ItemDAL(item);
                    MessageBox.Show("Peça Cadastrada com Sucesso.",
                        "Gerenciar Peças.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cfg.Atualizar_ItemDAL(item);
                    MessageBox.Show("Peça Atualizada com Sucesso.",
                        "Gerenciar Peças.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Atualizar_dtItem();
                Desabilitar_Edicao_Itens();
            }
        }

        private void btnCancelarItem_Click(object sender, EventArgs e)
        {
            Limpar_Campos_Itens();
            Desabilitar_Edicao_Itens();
        }

        private void btnEditarItem_Click(object sender, EventArgs e)
        {
            tbItemID.Text = dtItens.SelectedRows[0].Cells[0].Value.ToString();
            tbItem.Text = dtItens.SelectedRows[0].Cells[1].Value.ToString();
            tbItemMarca.Text = dtItens.SelectedRows[0].Cells[2].Value.ToString();
            tbItemModelo.Text = dtItens.SelectedRows[0].Cells[3].Value.ToString();
            tbItemValor.Text = dtItens.SelectedRows[0].Cells[4].Value.ToString();
            cbCategoriaItem.Text = dtItens.SelectedRows[0].Cells[5].Value.ToString();
            Habilitar_Edicao_Itens();
            cbCategoriaItem_DropDown(sender, e);
            for (int i = 0; i <= cbCategoriaItem.Items.Count - 1; i++)
            {
                cbCategoriaItem.SelectedIndex = i;
                if (cbCategoriaItem.SelectedItem.ToString() == dtItens.SelectedRows[0].Cells[5].Value.ToString())
                {
                    break;
                }
            }
        }

        private void btnExcluirItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja Excluir a Peça?", "Gerenciar Peças.", MessageBoxButtons.YesNo
                    , MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    cfg = new Cfg_BLL();
                    cfg.Apagar_ItemDAL(Convert.ToInt32(dtItens.SelectedRows[0].Cells[0].Value));
                    MessageBox.Show("Peça Apagada com Sucesso.", "Gerenciar Peças", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    Atualizar_dtItem();
                    Desabilitar_Edicao_Itens();
                    Limpar_Campos_Itens();
                }
                catch
                {
                    MessageBox.Show("Erro ao Apagar Peça", "Gerenciar Peças.", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void cbCategoriaItem_DropDown(object sender, EventArgs e)
        {
            //Preenchendo o CBCategoria na aba de Serviços.
            cbCategoriaItem.Items.Clear();
            string[] categoria = cfg.Encher_cbCategoriaItemDAL();
            foreach (string s in categoria)
            {
                if (!string.IsNullOrEmpty(s))
                    cbCategoriaItem.Items.Add(s);
            }
        }
        private void cbCategoria_DropDown(object sender, EventArgs e)
        {
            //Preenchendo o CBCategoria na aba de Serviços.
            cbCategoria.Items.Clear();
            string[] categoria = cfg.Encher_cbCategoriaDAL();
            foreach (string s in categoria)
            {
                if (!string.IsNullOrEmpty(s))
                    cbCategoria.Items.Add(s);
            }
        }

        private void dtItens_Click(object sender, EventArgs e)
        {
            if (dtItens.SelectedRows.Count != 0)
            {
                btnEditarItem.Enabled = true;
                btnExcluirItem.Enabled = true;
            }
        }

        private void dtItens_DoubleClick(object sender, EventArgs e)
        {
            btnEditarItem.PerformClick();
        }


        ////------------------------------------------------------ Nova interface User

        //criando os textboxes para a criação do novo usuário.
        TextBox tbUser = new TextBox();
        TextBox tbSenha = new TextBox();
        TextBox tbConfirmar = new TextBox();
        TextBox tbNovaSenha = new TextBox();
        Label user_edit_name = new Label();
        //criando o checked list box para a criação do novo usuário.
        CheckedListBox cklb = new CheckedListBox();
       
        //Método para criar os paineis para mostrar os usuários.
        public void panel_maker()
        {
            users_area.Controls.Clear();

            DataTable tabela = cfg.Encher_UsuarioDAL();

            if (nivel == "administrador")
            {
                foreach (DataRow row in tabela.Rows)
                {
                    Login_DAL login = new Login_DAL();
                    Modelo_Login obj_user = login.Acesso_Login(Convert.ToString(row["Usuario"]));

                    //Criando o marcador
                    Panel pMarker = new Panel();
                    pMarker.Dock = System.Windows.Forms.DockStyle.Left;
                    pMarker.Cursor = Cursors.Hand;
                    pMarker.Width = 5;                    

                    //Criando o painel para o usuário.
                    Panel p = new Panel();
                    p.Name = "p" + Convert.ToString(row["Usuario"]);
                    p.Size = new System.Drawing.Size(250, 100);
                    p.Cursor = Cursors.Hand;
                    p.BackColor = Color.White;
                    
                    if (obj_user.Nivel == "A")                        
                        pMarker.BackColor = Color.FromArgb(242, 82, 68);
                    if (obj_user.Nivel == "T")
                        pMarker.BackColor = Color.FromArgb(101, 199, 142);
                    if (obj_user.Nivel == "P")
                        pMarker.BackColor = Color.FromArgb(147, 147, 147);

                    p.MouseEnter += new System.EventHandler(panelEnter);                   
                    p.Controls.Add(pMarker);

                    //Imagem.
                    PictureBox pic = new PictureBox();
                    pic.Name = "i" + Convert.ToString(row["Usuario"]);
                    pic.Height = 64;
                    pic.Width = 64;
                    pic.Cursor = Cursors.Hand;
                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                    pic.Location = new System.Drawing.Point(22, 17);
                    pic.Image = imageList.Images[0];

                    pic.MouseEnter += new System.EventHandler(pictureEnter);
                    p.Controls.Add(pic);

                    //Label com o nome do usuário.
                    Label lbl = new Label();
                    lbl.Name = "n" + Convert.ToString(row["Usuario"]);
                    lbl.Text = Convert.ToString(row["Usuario"]);
                    lbl.Font = new Font("Keep Calm Med", 10, FontStyle.Regular);
                    lbl.ForeColor = Color.FromArgb(37, 55, 69);
                    lbl.Cursor = Cursors.Hand;
                    lbl.Location = new System.Drawing.Point(100, 40);                    
                    lbl.Width = 130;

                    lbl.MouseEnter += new System.EventHandler(labelEnter);
                    p.Controls.Add(lbl);

                    //Variavel par armazenar as cores dos botões conforme o nível.
                    Color cor = new Color();

                    //Criando o label do nível.
                    Label lblNivel = new Label();
                    lblNivel.Name = "N" + Convert.ToString(row["Usuario"]);

                    if (obj_user.Nivel == "A")
                    {
                        lblNivel.Text = "administrador";
                        cor = Color.FromArgb(242,82,68);
                    }
                    if (obj_user.Nivel == "P")
                    {
                        lblNivel.Text = "padrão";
                        cor = Color.FromArgb(147, 147, 147);
                    }
                    if (obj_user.Nivel == "T")
                    {
                        lblNivel.Text = "técnico";
                        cor = Color.FromArgb(101, 199, 142);
                    }

                    lblNivel.Font = new Font("Keep Caml Med", 10, FontStyle.Regular);
                    lblNivel.ForeColor = Color.FromArgb(51, 51, 51);
                    lblNivel.Cursor = Cursors.Hand;
                    lblNivel.Location = new System.Drawing.Point(100, 60);
                    lblNivel.Width = 100;

                    lblNivel.MouseEnter += new System.EventHandler(labelEnter);
                    p.Controls.Add(lblNivel);
                    
                    //Criando os botões para gerência.
                    //Botão Apagar.
                    Button btnApagar = new Button();
                    btnApagar.BackgroundImage = imgListBtn.Images[2];
                    btnApagar.BackgroundImageLayout = ImageLayout.Center;
                    btnApagar.Visible = false;
                    btnApagar.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
                    btnApagar.Name = Convert.ToString(row["Usuario"]);
                    btnApagar.FlatStyle = FlatStyle.Flat;
                    btnApagar.FlatAppearance.BorderSize = 0;                    
                    btnApagar.BackColor = cor;
                    btnApagar.Cursor = Cursors.Hand;
                    btnApagar.Location = new System.Drawing.Point(170, 0);
                    btnApagar.Size = new System.Drawing.Size(32, 32);
                    toolTip1.SetToolTip(btnApagar, "Apagar Usuário.");

                    btnApagar.MouseEnter += new System.EventHandler(buttonsEnter);
                    btnApagar.Click += new System.EventHandler(delete_user);

                    if (obj_user.Nivel != "A")
                        p.Controls.Add(btnApagar);

                    //Botão Editar.
                    Button btnEditar = new Button();                    
                    btnEditar.Image = imgListBtn.Images[3];
                    btnEditar.Visible = false;
                    btnEditar.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
                    btnEditar.Name = Convert.ToString(row["Usuario"]);
                    btnEditar.FlatStyle = FlatStyle.Flat;
                    btnEditar.Cursor = Cursors.Hand;
                    btnEditar.FlatAppearance.BorderSize = 0;                    
                    btnEditar.BackColor = cor;
                    btnEditar.Location = new System.Drawing.Point(213, 0);                    
                    btnEditar.Size = new System.Drawing.Size(32, 32);
                    toolTip1.SetToolTip(btnEditar, "Editar Usuário.");

                    btnEditar.MouseEnter += new System.EventHandler(buttonsEnter);
                    btnEditar.Click += new System.EventHandler(edit_user);
                    p.Controls.Add(btnEditar);

                    //Adicionando painel ao controle.
                    users_area.Controls.Add(p);
                }
                //Criando o painel de Cadastrar de novo usuário.
                Panel pUser = new Panel();
                pUser.Name = "pNewUser";
                pUser.Size = new System.Drawing.Size(150, 150);
                pUser.Cursor = Cursors.Hand;
                pUser.BackColor = Color.White;

                pUser.MouseEnter += new System.EventHandler(panelEnter);

                //Criando uma label para o painel de novo usuário.
                Label lblSimbol = new Label();
                lblSimbol.Text = "+";
                lblSimbol.Font = new Font("SimSun-ExtB", 75, FontStyle.Regular);
                lblSimbol.ForeColor = Color.FromArgb(51, 51, 51);
                lblSimbol.Location = new System.Drawing.Point(30, 15);
                lblSimbol.Height = 95;

                lblSimbol.Click += new System.EventHandler(create_user);
                pUser.Controls.Add(lblSimbol);

                //Criando uma label para o painel de novo usuário.
                Label lblUser = new Label();
                lblUser.Text = "Novo Usuário";  //Nome do Usuário
                lblUser.Font = new Font("Keep Calm Med", 10, FontStyle.Regular);
                lblUser.ForeColor = Color.FromArgb(51, 51, 51);
                lblUser.Location = new System.Drawing.Point(20, 110);
                lblUser.Width = 300;
                pUser.Controls.Add(lblUser);

                //Adicionando o painel de novo usuário ao controle.
                users_area.Controls.Add(pUser);
            }

            //Painel do Usuario padrão e técnico.
            //Quando ele loga.
            else 
            {
                //Criando o Painel do usuário Padrão.
                Panel pUser = new Panel();
                pUser.Name = "pUserEdit";
                pUser.Size = new System.Drawing.Size(520, 300);
                pUser.BackColor = Color.FromArgb(237,237,237);                

                //Imagem.
                PictureBox pic = new PictureBox();
                pic.Height = 96;
                pic.Width = 96;
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Location = new System.Drawing.Point(30, 15);
                //pic.ImageLocation = "D:/Outros/BKP/Desktop/images/Outros/user_icon.png";
                pic.Image = imageList.Images[0];
                pUser.Controls.Add(pic);

                //Label nome do usuário.            
                user_edit_name.Text = usuario;
                user_edit_name.Font = new Font("Keep Calm Med", 12, FontStyle.Regular);
                user_edit_name.ForeColor = Color.FromArgb(51, 51, 51);
                user_edit_name.Location = new System.Drawing.Point(200, 50);
                user_edit_name.Width = 250;
                pUser.Controls.Add(user_edit_name);

                //Checked List Box            
                cklb.Items.Add("Padrão");
                cklb.Items.Add("Técnico");
                cklb.Items.Add("Administrador");
                cklb.Font = new Font("Century Gothic", 10, FontStyle.Regular);
                cklb.ForeColor = Color.FromArgb(51, 51, 51);
                cklb.Location = new System.Drawing.Point(150, 110);
                cklb.BackColor = Color.FromArgb(237,237,237);
                cklb.MultiColumn = true;
                cklb.ColumnWidth = 120;
                cklb.Width = 360;
                cklb.Height = 30;
                cklb.BorderStyle = BorderStyle.None;                
                cklb.Enabled = false;

                Login_DAL login = new Login_DAL();
                Modelo_Login user_atual = login.Acesso_Login(usuario);

                if (user_atual.Nivel == "P")                
                    cklb.SetItemChecked(0, true);
                if (user_atual.Nivel == "T")
                    cklb.SetItemChecked(1, true);

                pUser.Controls.Add(cklb);

                //Label Senha Atual.
                Label lSenha = new Label();
                lSenha.Text = "Senha Atual";
                lSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
                lSenha.ForeColor = Color.FromArgb(51, 51, 51);
                lSenha.Location = new System.Drawing.Point(50, 138);
                lSenha.Width = 100;
                pUser.Controls.Add(lSenha);

                //Text Box Senha.                
                tbSenha.Font = new Font("Candara", 12, FontStyle.Regular);
                tbSenha.ForeColor = Color.FromArgb(51, 51, 51);
                tbSenha.BackColor = Color.White;
                tbSenha.BorderStyle = BorderStyle.None;
                tbSenha.Location = new System.Drawing.Point(150, 135);
                tbSenha.Width = 300;
                tbSenha.UseSystemPasswordChar = true;
                pUser.Controls.Add(tbSenha);

                //Label Nova Senha.
                Label lNovaSenha = new Label();
                lNovaSenha.Text = "Nova Senha:";
                lNovaSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
                lNovaSenha.ForeColor = Color.FromArgb(51, 51, 51);
                lNovaSenha.Location = new System.Drawing.Point(50, 178);
                lNovaSenha.Width = 100;
                pUser.Controls.Add(lNovaSenha);

                //Nova Senha.            
                tbNovaSenha.Font = new Font("Candara", 12, FontStyle.Regular);
                tbNovaSenha.BackColor = Color.White;
                tbNovaSenha.BorderStyle = BorderStyle.None;
                tbNovaSenha.Location = new System.Drawing.Point(150, 175);
                tbNovaSenha.Width = 300;
                tbNovaSenha.UseSystemPasswordChar = true;
                pUser.Controls.Add(tbNovaSenha);

                //Confimar Nova Senha.            
                tbConfirmar.Font = new Font("Candara", 12, FontStyle.Regular);
                tbConfirmar.BackColor = Color.White;
                tbConfirmar.BorderStyle = BorderStyle.None;
                tbConfirmar.ForeColor = Color.FromArgb(51, 51, 51);
                tbConfirmar.Location = new System.Drawing.Point(150, 205);
                tbConfirmar.Width = 300;
                tbConfirmar.UseSystemPasswordChar = true;
                pUser.Controls.Add(tbConfirmar);

                //Adicionando o botão confirmar.
                Button btnConfirm = new Button();
                btnConfirm.Text = "Confirmar";
                btnConfirm.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
                btnConfirm.FlatStyle = FlatStyle.Flat;
                btnConfirm.BackColor = Color.FromArgb(242,82,68);
                btnConfirm.ForeColor = Color.White;
                btnConfirm.Location = new System.Drawing.Point(365, 245);
                btnConfirm.Size = new System.Drawing.Size(85, 30);
                btnConfirm.Cursor = Cursors.Hand;
                btnConfirm.Click += new System.EventHandler(edit);

                pUser.Controls.Add(btnConfirm);

                //Adicionando o Painel da edição de Usuário ao controle.
                users_area.Controls.Add(pUser);
            }        
        }
        private void panelEnter(object sender, EventArgs e)
        {
            users_area_MouseEnter(sender, e);
            Panel p = sender as Panel;
            string name = p.Name.Remove(0, 1);

            p.BackColor = Color.Transparent;
            
            var Buttons = p.Controls.OfType<Button>();
            foreach (Button btn in Buttons)
            {
                if (btn.Name == name)
                    btn.Visible = true;
            }
        }
      
        private void users_area_MouseEnter(object sender, EventArgs e)
        {
            var Panels = users_area.Controls.OfType<Panel>();
            foreach (Panel p in Panels)
            {
                if (p.Name != "pUserEdit")
                {
                    p.BackColor = Color.White;
                    var Butoes = p.Controls.OfType<Button>();
                    foreach (Button btn in Butoes)
                    {
                        btn.Visible = false;
                    }
                }
            }

            var Buttons = users_area.Controls.OfType<Button>();
            foreach (Button btn in Buttons)
            {
                btn.Visible = false;
            }
        }

        private void labelEnter(object sender, EventArgs e)
        {
            Label l = sender as Label;
            var name = l.Name.Remove(0, 1);

            foreach (Panel p in users_area.Controls)
            {
                if (p.Name == "p" + name)
                    p.BackColor = Color.Transparent;
                
                var Buttons = p.Controls.OfType<Button>();
                foreach (Button btn in Buttons)
                {
                    if (btn.Name == name)
                        btn.Visible = true;
                }
            }
        }

        private void pictureEnter(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            var name = pic.Name.Remove(0, 1);

            foreach (Panel p in users_area.Controls)
            {
                if (p.Name == "p" + name)
                    p.BackColor = Color.Transparent;

                var Buttons = p.Controls.OfType<Button>();
                foreach (Button btn in Buttons)
                {
                    if (btn.Name == name)
                        btn.Visible = true;
                }
            }
        }

        private void buttonsEnter(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            var name = bt.Name.Remove(0, 1);

            var Buttons = users_area.Controls.OfType<Button>();
            foreach (Button btn in Buttons)
            {
                if (btn.Name == name)
                    btn.Visible = true;
            }

            foreach (Panel p in users_area.Controls)
            {
                if (p.Name == "p" + name)
                    p.BackColor = Color.Transparent;                        
            }
        }
        //Função do Botão Delete.
        public void delete_user(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (MessageBox.Show(string.Format("O usuário {0} será excluído permanentemente, deseja continuar?", btn.Name),
                "Exclusão de usuário", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {                
                cfg.Apagar_UsuarioDAL(btn.Name);                                
                panel_maker();
            }
        }
        
        public void create_user(object sender, EventArgs e)
        {
            users_area.Controls.Clear();
            cklb.Items.Clear();

            //Criando o Panel novo usuário.
            Panel p = new Panel();
            p.Name = "pUserEdit";
            p.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            p.ForeColor = Color.FromArgb(51, 51, 51);
            p.Size = new System.Drawing.Size(520, 300);

            //Imagem.
            PictureBox pic = new PictureBox();
            pic.Height = 96;
            pic.Width = 96;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.Location = new System.Drawing.Point(30, 15);
            //pic.ImageLocation = "D:/Outros/BKP/Desktop/images/Outros/user_icon.png";
            pic.Image = imageList.Images[0];
            p.Controls.Add(pic);

            //Label nome do usuário.
            Label l = new Label();
            l.Text = "Novo Usuário.";
            l.Font = new Font("Keep Calm Med", 12, FontStyle.Regular);
            l.ForeColor = Color.FromArgb(37, 55, 69);
            l.Location = new System.Drawing.Point(200, 50);
            l.Width = 250;
            p.Controls.Add(l);

            //Checked List Box            
            cklb.Items.Add("Padrão");
            cklb.Items.Add("Técnico");
            cklb.Items.Add("Administrador");            
            cklb.Font = new Font("Century Gothic", 11, FontStyle.Regular);
            cklb.ForeColor = Color.FromArgb(51, 51, 51);
            cklb.Location = new System.Drawing.Point(150, 110);
            cklb.MultiColumn = true;
            cklb.ColumnWidth = 120;
            cklb.CheckOnClick = true;
            cklb.Width = 360;
            cklb.Height = 30;           
            cklb.BorderStyle = BorderStyle.None;
            cklb.BackColor = Color.FromArgb(237,237,237);
            cklb.SelectedIndexChanged += new System.EventHandler(cklb_SelectedIndexChange);
            cklb.ItemCheck += cklb_ItemCheck;
            p.Controls.Add(cklb);

            //Label nome Usuário.
            Label lUser = new Label();
            lUser.Text = "Nome Usuário:";
            lUser.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            lUser.ForeColor = Color.FromArgb(51, 51, 51);
            lUser.Location = new System.Drawing.Point(0, 135);
            lUser.Width = 150;
            p.Controls.Add(lUser);

            //Text Box Usuário.            
            tbUser.Font = new Font("Candara", 12, FontStyle.Regular);
            tbUser.BackColor = Color.White;
            tbUser.ForeColor = Color.FromArgb(51, 51, 51);
            tbUser.Location = new System.Drawing.Point(150, 135);
            tbUser.Width = 300;
            tbUser.BorderStyle = BorderStyle.None;
            p.Controls.Add(tbUser);

            //Label Senha.
            Label lSenha = new Label();
            lSenha.Text = "Senha:";
            lSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            lSenha.ForeColor = Color.FromArgb(51, 51, 51);
            lSenha.Location = new System.Drawing.Point(58, 175);
            lSenha.Width = 80;
            p.Controls.Add(lSenha);

            //Text Box Senha.
            tbSenha.Enabled = true;
            tbSenha.Font = new Font("Candara", 12, FontStyle.Regular);
            tbSenha.BackColor = Color.White;
            tbSenha.BorderStyle = BorderStyle.None;
            tbSenha.Location = new System.Drawing.Point(150, 175);
            tbSenha.Width = 300;
            tbSenha.UseSystemPasswordChar = true;
            p.Controls.Add(tbSenha);

            //Confirmar Senha.            
            tbConfirmar.Font = new Font("Candara", 12, FontStyle.Regular);
            tbConfirmar.BackColor = Color.White;
            tbConfirmar.Location = new System.Drawing.Point(150, 205);
            tbConfirmar.Width = 300;
            tbConfirmar.BorderStyle = BorderStyle.None;
            tbConfirmar.UseSystemPasswordChar = true;
            p.Controls.Add(tbConfirmar);

            //Adicionando o botão voltar.
            Button btnVoltar = new Button();
            btnVoltar.Text = "Cancelar";
            btnVoltar.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.BackColor = Color.FromArgb(237, 237, 237);
            btnVoltar.Location = new System.Drawing.Point(260, 245);
            btnVoltar.Size = new System.Drawing.Size(85, 30);
            btnVoltar.Cursor = Cursors.Hand;

            btnVoltar.Click += new System.EventHandler(back_home);
            p.Controls.Add(btnVoltar);

            //Adicionando o botão confirmar.
            Button btnConfirm = new Button();
            btnConfirm.Text = "Confirmar";
            btnConfirm.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.BackColor = Color.FromArgb(242,82,68);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new System.Drawing.Point(365, 245);
            btnConfirm.Size = new System.Drawing.Size(85, 30);
            btnConfirm.Cursor = Cursors.Hand;

            btnConfirm.Click += new System.EventHandler(btn_confirm);
            p.Controls.Add(btnConfirm);

            //Adicionando o Painel da edição de Usuário ao controle.
            users_area.Controls.Add(p);
        }
        //Função do Botão Confirmar.
        public void btn_confirm(object sender, EventArgs e)
        {
            if (tbUser.Text != string.Empty)
            {
                if (tbSenha.Text == tbConfirmar.Text && tbSenha.Text != string.Empty)
                {
                    string chkl = null;
                    if (MessageBox.Show(string.Format("Deseja criar o usuário {0}?", tbUser.Text), "Mensagem do Sistema.",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        //Testa cada linha do checklistbox e armazena cada valor separando-os por uma ",".

                        foreach (string s in cklb.CheckedItems)
                        {
                            chkl = s;
                        }
                        if (chkl == null)
                        {
                            // chkl = string.Empty;
                            chkl = "P";
                        }
                       
                        //Testa se os campos estão vazios
                        if (tbUser.Text == "" || tbSenha.Text == "" || tbConfirmar.Text == "") //chkl == "" || 
                        {
                            MessageBox.Show("Verifique se as Informações Foram Inseridas Corretamente.",
                                "Cadastro de Usuário.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        //-----------------------------------------------------------------------------------

                        if (cfg.Usuario_IndisponivelDAL(tbUser.Text) == false)
                        {
                            //testa se ambas as senhas estão iguais
                            if (tbSenha.Text == tbConfirmar.Text)
                            {
                                //Instancia as classes nescessárias.
                                modelo = new Modelo_Login();
                                
                                //Passa as informações para a classe.
                                //Criptografa a senha.
                                modelo.Nome = tbUser.Text;
                                modelo.Senha = Criptografar_Md5Hash(tbSenha.Text);
                                if (chkl == "Administrador")
                                { chkl = "A"; }
                                if (chkl == "Técnico")
                                { chkl = "T"; }
                                if (chkl == "Padrão")
                                { chkl = "P"; }
                                modelo.Nivel = chkl;

                                //Grava o usuário no banco de dados.
                                cfg.Gravar_UsuarioDAL(modelo);
                                MessageBox.Show("Usuário Cadastrado com Sucesso.", "Cadastro de Usuário", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);                                
                            }
                            else
                            {
                                MessageBox.Show("Senha Incorreta!", "Cadastro de Usuário", MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario já Cadastrado", "Cadastro de Usuário", MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        }
                                                                        
                        panel_maker();
                        cklb.Items.Clear();
                        tbUser.Text = string.Empty;
                        tbSenha.Text = string.Empty;
                        tbConfirmar.Text = string.Empty;                        
                    }
                }
                else
                {
                    MessageBox.Show("Verifique as informações inseridas.", "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Informe o nome do usuário.", "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public void back_home(object sender, EventArgs e)
        {
            panel_maker();
        }
        public void cklb_SelectedIndexChange(object sender, EventArgs e)
        {
            cklb.ClearSelected();
        }
        public void cklb_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int ix = 0; ix < cklb.Items.Count; ++ix)
                if (ix != e.Index) cklb.SetItemChecked(ix, false);                        
        }
        public void edit_user(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            users_area.Controls.Clear();
            cklb.Items.Clear();

            Login_DAL login = new Login_DAL();
            Modelo_Login obj_user = login.Acesso_Login(btn.Name);
            login = null;

            //Criando o Painel da edição do usuário.
            Panel pUserEdit = new Panel();
            pUserEdit.Name = "pUserEdit";
            pUserEdit.Size = new System.Drawing.Size(520, 300);
            pUserEdit.BackColor = Color.FromArgb(237, 237, 237);

            //Imagem.
            PictureBox pic = new PictureBox();
            pic.Height = 96;
            pic.Width = 96;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.Location = new System.Drawing.Point(30, 15);
            //pic.ImageLocation = "D:/Outros/BKP/Desktop/images/Outros/user_icon.png";
            pic.Image = imageList.Images[0];
            pUserEdit.Controls.Add(pic);

            //Label nome do usuário.            
            user_edit_name.Text = btn.Name;
            user_edit_name.Font = new Font("Keep Calm Med", 12, FontStyle.Regular);
            user_edit_name.ForeColor = Color.FromArgb(37, 55, 69);
            user_edit_name.Location = new System.Drawing.Point(200, 50);
            user_edit_name.Width = 250;
            pUserEdit.Controls.Add(user_edit_name);

            //Checked List Box            
            cklb.Items.Add("Padrão");
            cklb.Items.Add("Técnico");
            cklb.Items.Add("Administrador");
            cklb.Font = new Font("Century Gothic", 11, FontStyle.Regular);
            cklb.ForeColor = Color.FromArgb(51, 51, 51);
            cklb.Location = new System.Drawing.Point(150, 110);
            cklb.MultiColumn = true;
            cklb.ColumnWidth = 120;
            cklb.CheckOnClick = true;
            cklb.Width = 360;
            cklb.Height = 30;
            cklb.BorderStyle = BorderStyle.None;
            cklb.BackColor = Color.FromArgb(237,237,237);
            cklb.SelectedIndexChanged += new System.EventHandler(cklb_SelectedIndexChange);
            cklb.ItemCheck += cklb_ItemCheck;

            //protege o usuário admin de ser alterado.            
            cklb.Enabled = user_edit_name.Text == "admin" ? false : true;

            pUserEdit.Controls.Add(cklb);

            //Label Senha Atual.
            Label lSenha = new Label();
            lSenha.Text = "Senha Atual:";
            lSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            lSenha.ForeColor = Color.FromArgb(51, 51, 51);
            lSenha.Location = new System.Drawing.Point(15, 138);
            lSenha.Width = 130;
            pUserEdit.Controls.Add(lSenha);

            //Text Box Senha.            
            tbSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            tbSenha.ForeColor = Color.FromArgb(51, 51, 51);
            tbSenha.BackColor = Color.White;
            tbSenha.BorderStyle = BorderStyle.None;
            tbSenha.Location = new System.Drawing.Point(150, 135);
            tbSenha.Width = 300;
            tbSenha.UseSystemPasswordChar = true;
            pUserEdit.Controls.Add(tbSenha);

            //Label Nova Senha.
            Label lNovaSenha = new Label();
            lNovaSenha.Text = "Nova Senha:";
            lNovaSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            lNovaSenha.ForeColor = Color.FromArgb(51, 51, 51);
            lNovaSenha.Location = new System.Drawing.Point(15, 178);
            lNovaSenha.Width = 130;
            pUserEdit.Controls.Add(lNovaSenha);

            //Nova Senha.            
            tbNovaSenha.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            tbNovaSenha.BackColor = Color.White;
            tbNovaSenha.ForeColor = Color.FromArgb(51, 51, 51);
            tbNovaSenha.BorderStyle = BorderStyle.None;
            tbNovaSenha.Location = new System.Drawing.Point(150, 175);
            tbNovaSenha.Width = 300;
            tbNovaSenha.UseSystemPasswordChar = true;
            pUserEdit.Controls.Add(tbNovaSenha);

            //Confimar Nova Senha.            
            tbConfirmar.Font = new Font("Century Gothic", 12, FontStyle.Regular);
            tbConfirmar.BackColor = Color.White;
            tbConfirmar.ForeColor = Color.FromArgb(51, 51, 51);
            tbConfirmar.BorderStyle = BorderStyle.None;
            tbConfirmar.Location = new System.Drawing.Point(150, 205);
            tbConfirmar.Width = 300;
            tbConfirmar.UseSystemPasswordChar = true;
            pUserEdit.Controls.Add(tbConfirmar);

            //Adicionando o botão voltar.
            Button btnVoltar = new Button();
            btnVoltar.Text = "Cancelar";
            btnVoltar.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.BackColor = Color.FromArgb(237, 237, 237);
            btnVoltar.Location = new System.Drawing.Point(260, 245);
            btnVoltar.Size = new System.Drawing.Size(85, 30);
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Click += new System.EventHandler(back_home);

            pUserEdit.Controls.Add(btnVoltar);

            //Adicionando o botão confirmar.
            Button btnConfirm = new Button();
            btnConfirm.Text = "Confirmar";
            btnConfirm.Font = new Font("Keep Calm Med", 9, FontStyle.Regular);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.BackColor = Color.FromArgb(242,82,68);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new System.Drawing.Point(365, 245);
            btnConfirm.Size = new System.Drawing.Size(85, 30);
            btnConfirm.Cursor = Cursors.Hand;
                        
            pUserEdit.Controls.Add(btnConfirm);

            //------------------------------------------------


            //Passa os dados de acesso do usuário para a classe login.
            login = new Login_DAL();
            Modelo_Login user_atual = login.Acesso_Login(usuario);

            //Ajustando o Painel conforme o nível do usuário atual logado.
            //Se o nivel do usúario for administrador.
            //O administrador pode trocar a senha sem confirmar a senha atual.
            if (user_atual.Nivel == "A")
            {
                tbSenha.Enabled = false;                
                btnConfirm.Click += new System.EventHandler(edit_was_admin);              
            }
            //Se o nível do usuário for padrão.
            //O usuário padrão precisa confirmar a senha para realizar a troca.
            if (user_atual.Nivel == "P" || user_atual.Nivel == "T")
            {            
                btnConfirm.Click += new System.EventHandler(edit);
                cklb.Enabled = false;
            }
                        
            if (obj_user.Nivel == "A")
            {
                cklb.SetItemChecked(2, true);
            }
            if (obj_user.Nivel == "T")
            {
                cklb.SetItemChecked(1, true);
            }
            if (obj_user.Nivel == "P")
            {
                cklb.SetItemChecked(0, true);                
            }

            //---------------------------------------------
            
            //Adicionando o Painel da edição de Usuário ao controle.
            users_area.Controls.Add(pUserEdit);
        }
        public void edit_was_admin(object sender, EventArgs e)
        {           
            modelo = new Modelo_Login();
            modelo.Nome = user_edit_name.Text;
            modelo.Senha = Criptografar_Md5Hash(tbNovaSenha.Text);
                        
            foreach (string s in cklb.CheckedItems)
            { 
                if (s == "Administrador")
                    modelo.Nivel = "A";
                if (s == "Padrão")
                    modelo.Nivel = "P";
                if (s == "Técnico")
                    modelo.Nivel = "T";
            }
            if (cklb.CheckedItems.Count == 0)
                modelo.Nivel = "P";

            if (tbNovaSenha.Text == string.Empty && tbConfirmar.Text == string.Empty)
            {
                cfg.Atualizar_Nivel_UsuarioDAL(modelo);                
                MessageBox.Show("O nível do usuário foi atualizado com Sucesso.", "Editar Usuário.", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            else 
            {
                if (tbNovaSenha.Text == tbConfirmar.Text && tbNovaSenha.Text != string.Empty)
                {
                    cfg.Atualizar_Senha_UsuarioDAL(modelo);
                    cfg.Atualizar_Nivel_UsuarioDAL(modelo);
                    MessageBox.Show("As informações do usuário foram atualizadas com Sucesso.", "Editar Usuário.", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Verifique as informações inseridas.", "Editar Usuário.", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }                
            }

            panel_maker();
            cklb.Items.Clear();
            tbUser.Text = string.Empty;
            tbSenha.Text = string.Empty;
            tbConfirmar.Text = string.Empty;
            tbNovaSenha.Text = string.Empty;
        }
        public void edit(object sender, EventArgs e)
        {
            modelo = new Modelo_Login();
            modelo.Nome = user_edit_name.Text;
            modelo.Senha = Criptografar_Md5Hash(tbNovaSenha.Text);

            foreach (string s in cklb.CheckedItems)
            {             
                if (s == "Padrão")
                    modelo.Nivel = "P";
                if (s == "Técnico")
                    modelo.Nivel = "T";
            }
            
            Login_DAL login = new Login_DAL();

            Modelo_Login modelo2 = new Modelo_Login();

            modelo2 = login.Acesso_Login(user_edit_name.Text);

            if (Criptografar_Md5Hash(tbSenha.Text) == modelo2.Senha)
            {
                if (tbNovaSenha.Text == tbConfirmar.Text && tbNovaSenha.Text != string.Empty)
                {
                    cfg.Atualizar_Senha_UsuarioDAL(modelo);
                    MessageBox.Show("As informações do usuário foram atualizadas com Sucesso.", "Editar Usuário.", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Verifique as informações inseridas.", "Editar Usuário.", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("A senha informada está incorreta.", "Editar Usuário.", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
                        
            cklb.Items.Clear();
            tbUser.Text = string.Empty;
            tbSenha.Text = string.Empty;
            tbConfirmar.Text = string.Empty;
            tbNovaSenha.Text = string.Empty;
            panel_maker();
        }

        Thread t = null;
        private void btnScan_Click(object sender, EventArgs e)
        {
            t = new Thread(() => localScan(tbPcScan.Text));
            t.Start();
           
            btnCancelScan.Enabled = true;
            btnScan.Enabled = false;
        }

        private void btnCancelScan_Click(object sender, EventArgs e)
        {
            t.Suspend();
            btnScan.Enabled = true;
            btnCancelScan.Enabled = false;
        }

        //---------Local Scan
        private void localScan(string subnet)
        {
            Ping myping;
            PingReply reply;
            IPAddress addres;
            IPHostEntry host;

            //IPHostEntry Host = default(IPHostEntry);
            //string Hostname = null;
            //Hostname = System.Environment.MachineName;
            //Host = Dns.GetHostEntry(Hostname);
            //foreach (IPAddress IP in Host.AddressList)
            //{
            //    if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            //    {
            //        host = Dns.GetHostEntry(IP);
            //        dtScanPC.Rows.Add(IP.ToString(), host.HostName,string.Empty);
            //    }
            //}
            string myIp = default(string);
            foreach (IPAddress ip in System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList)//.GetValue(3).ToString());
            {
                myIp = ip.ToString().Contains(tbPcScan.Text) == true ? ip.ToString() : string.Empty;
            }

            for (int i = 1; i < 255; i++)
            {
                string subnetn = "." + i.ToString();
                myping = new Ping();
                reply = myping.Send(subnet + subnetn, 900);
                string[] system_info = new string[0];

                lblIpTest.Text = subnet + subnetn;
                if (reply.Status == IPStatus.Success)
                {
                    try
                    {
                        addres = IPAddress.Parse(subnet + subnetn);
                        host = Dns.GetHostEntry(addres);

                        var key = addres.ToString() == myIp ? tbKey.Text : string.Empty;                        

                        dtScanPC.Rows.Add(subnet + subnetn, host.HostName, key);
                        
                        //if (!string.IsNullOrEmpty(host.HostName))
                        // {
                        //    system_info = systemInformation(addres.ToString());
                        // }

                        //var key = system_info[0] == Environment.MachineName ? tbKey.Text : string.Empty;

                        //dtScanPC.Rows.Add(subnet + subnetn, system_info[0], system_info[1] +" - "+ system_info[2], key);
                    }
                    catch { }
                }
            }
        }

        private void cbCategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                if (cbCategoria.Text == string.Empty)
                {
                    cbCategoria.Items.Clear();
                    string[] categoria = cfg.Encher_cbCategoriaDAL();
                    foreach (string s in categoria)
                    {
                        if (!string.IsNullOrEmpty(s))
                            cbCategoria.Items.Add(s);
                    }
                }
            }
        }

        public string[] systemInformation(string host)
        {            
            //string temp = null;
            string[] _searchClass = { "Win32_ComputerSystem", "Win32_OperatingSystem", "Win32_BaseBoard", "Win32_BIOS" };
            string[] param = { "Caption", "Caption", "Product", "Description" };
            string[] info = new string[0];

            for (int i = 0; i <= _searchClass.Length - 1; i++)
            {
                try
                {
                    ManagementObjectSearcher searcher = new ManagementObjectSearcher("\\\\" + host + "\\root\\CIMV2", "SELECT *FROM " + _searchClass[i]);
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        info = info.Concat(new string[] { obj.GetPropertyValue(param[i]).ToString() }).ToArray();
                    }
                }
                catch (Exception ex) 
                {
                    MessageBox.Show("Error in WMI query.\n\n" + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //break; 
                }
            }
            return info;
        }
    }
}