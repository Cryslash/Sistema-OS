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
                    metroTabControl1.TabPages.Remove(mtbGeral);
                    metroTabControl1.TabPages.Remove(mtbServicos);
                    metroTabControl1.TabPages.Remove(mtbCategorias);
                    pCadastrar_Usuario.Visible = false;
                }
            //Criando a classe de criptografia
            Cryptography cry = new Cryptography();
            cfg = new Cfg_BLL();
            //Bloqueia as abas caso a licença não seja válida.
            if (cfg.Ler_PeriodoDAL() == null || cfg.Ler_PeriodoDAL() == string.Empty)
            {
                metroTabControl1.TabPages.Remove(mtbGeral);
                metroTabControl1.TabPages.Remove(mtbUsuario);
                metroTabControl1.TabPages.Remove(mtbServicos);
                metroTabControl1.TabPages.Remove(mtbCategorias);
            }
            else
            {
                if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) >
                    Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    metroTabControl1.TabPages.Remove(mtbGeral);
                    metroTabControl1.TabPages.Remove(mtbUsuario);
                    metroTabControl1.TabPages.Remove(mtbServicos);
                    metroTabControl1.TabPages.Remove(mtbCategorias);
                }
            }
        }          
         
          //Limpa os campos.
          private void Limpar_Cadastro()
          {
              tbCadUsuario.Text = "";
              tbCadSenha.Text = "";
              tbCadConfirmar.Text = "";
              for (int z = 0; z <= cklbNivel.Items.Count - 1; z++)
              {
                  if (cklbNivel.GetItemChecked(z) == true)
                      cklbNivel.SetItemCheckState(z, 0);
              }
          }
          //Limpa os campos.
          private void Limpar_Trocar_Senha()
          {
             tbTrocarSenha.Text = "";            
             tbTrocarNovaSenha.Text = "";
             tbTrocarConfSenha.Text = "";         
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
         
          private void cklbNivel_ItemCheck(object sender, ItemCheckEventArgs e)
          {            
             for (int ix = 0; ix < cklbNivel.Items.Count; ++ix)
               if (ix != e.Index) cklbNivel.SetItemChecked(ix, false);            
          }
         
          private void btnCadastrar_Click(object sender, EventArgs e)
          {
             string chk = "";
             // Percorre pelo ChkList e salva o valor na variavel chk
             for (int z = 0; z <= cklbNivel.Items.Count -1; z++)
             {
                if(cklbNivel.GetItemChecked(z) == true)
                chk = cklbNivel.Items[z].ToString();
             }
             //Testa se os campos estão vazios
             if (chk == "" || tbCadUsuario.Text == "" || tbCadSenha.Text == "" || tbCadConfirmar.Text == "")
             {
                MessageBox.Show("Verifique se as Informações Foram Inseridas Corretamente.",
                    "Cadastro de Usuário.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
             }
             else
             {
                cfg = new Cfg_BLL();
                //Testa se o usuário informado está disponível.
                //False = disponível.
                if (cfg.Usuario_IndisponivelDAL(tbCadUsuario.Text) == false)
                {
                    //testa se ambas as senhas estão iguais
                    if (tbCadSenha.Text == tbCadConfirmar.Text)
                    {   
                        //Instancia as classes nescessárias.
                        modelo = new Modelo_Login();
                        cfg = new Cfg_BLL();

                        //Passa as informações para a classe.
                        //Criptografa a senha.
                        modelo.Nome = tbCadUsuario.Text;
                        modelo.Senha = Criptografar_Md5Hash(tbCadSenha.Text);
                        if (chk == "Administrador")
                        { chk = "A"; }
                        else
                        { chk = "P"; }
                        modelo.Nivel = chk;

                        //Grava o usuário no banco de dados.
                        cfg.Gravar_UsuarioDAL(modelo);
                        MessageBox.Show("Usuário Cadastrado com Sucesso.", "Cadastro de Usuário", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        Limpar_Cadastro();
                        Encher_cbUser();
                        tbCadUsuario.Focus();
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
             }
          }
         //Trocar a senha.
          private void BtnTrocarConfirmar_Click(object sender, EventArgs e)
          {
              //Testa se os campos estão vazios.
             if (tbTrocarNovaSenha.Text == tbTrocarConfSenha.Text && tbTrocarNovaSenha.Text != "" && tbTrocarConfSenha.Text != "")
             {
                  if (MessageBox.Show("Confirmar Troca de Senha?", "Trocar Senha.", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                  {
                        Login_DAL lDAL = new Login_DAL();
                    //Passa os dados de acesso do usuário para a classe login.
                        Modelo_Login login = lDAL.Acesso_Login(usuario);
                    //Se o nivel do usúario for administrador.
                    //O administrador pode trocar a senha sem confirmar a senha atual.   ##Passível de aprimoramento.
                        if (login.Nivel == "A")
                        {
                            cfg = new Cfg_BLL();
                            modelo = new Modelo_Login();
                            modelo.Nome = cbUser.Text;
                            modelo.Senha = Criptografar_Md5Hash(tbTrocarNovaSenha.Text);
                            cfg.Atualizar_Senha_UsuarioDAL(modelo);
                            MessageBox.Show("Senha Atualizada com Sucesso.", "Troca de Senha.", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            Limpar_Trocar_Senha();
                        }
                        //Se o nível do usuário for padrão.
                        //O usuário padrão precisa confirmar a senha para realizar a troca.
                        if (login.Nivel == "P")
                        {
                            if (Criptografar_Md5Hash(tbTrocarSenha.Text) == login.Senha)
                            {
                                cfg = new Cfg_BLL();
                                modelo = new Modelo_Login();
                                modelo.Nome = cbUser.Text;
                                modelo.Senha = Criptografar_Md5Hash(tbTrocarNovaSenha.Text);
                                cfg.Atualizar_Senha_UsuarioDAL(modelo);
                                MessageBox.Show("Senha Atualizada com Sucesso.", "Troca de Senha.", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                Limpar_Trocar_Senha();
                            }
                            else
                            {
                                MessageBox.Show("Senha Inválida.", "Troca de Senha.", MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                  }
             }
             else
             {
                MessageBox.Show("Verifique se você digitou a Senha Corretamente nas duas caixas.", "Troca de Senha", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
             }
          }
           
          private void Cfg_Dash_Load(object sender, EventArgs e)
          {
            //Criando e instanciando as classes que serão utilizadas.
            Cfg_BLL cfg = new Cfg_BLL();
            Cryptography cry = new Cryptography();
            //Preenchendo o combobox user com o nome do usuário.
              cbUser.Items.Add(usuario);
              cbUser.SelectedIndex = 0;

            if (nivel == "administrador")
            {
                //Preechendo campos com informaçoes.
                Atualizar_dtServicos();
                Atualizar_dtCategoria();
                Carregar_Dados_Empresa();
                Encher_cbUser();
                //Ajustando a propriedade de alguns elementos.
                cbUser.Enabled = true;
                lblTrocarSenha.Visible = false;
                tbTrocarSenha.Visible = false;
                lblVersao.Text = "Versão: " + Assembly.GetEntryAssembly().GetName().Version.ToString();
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
                pTrocarSenha.Location = new Point(78, 104);
            }
              //Passando o ID do Hardware para o textbox HId.
                tbHId.Text = HardwareID.Get_HardwareId;            
                if (cfg.Ler_PeriodoDAL() != string.Empty)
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
          private void Cfg_Dash_Click(object sender, EventArgs e)
          {
            //Ajustando a propriedade de alguns elementos.
             btnEditarServico.Enabled = false;
             btnDeletarServico.Enabled = false;
             btnEditarCat.Enabled = false;
             btnDeletarCat.Enabled = false;
             dtServicos.ClearSelection();
             dtCategoria.ClearSelection();
          }         
          //Serviços
          private void Habilitar_Edicao()
          {
            //Ajustando a propriedade de alguns elementos.
             tbServico.Enabled = true;
             tbValor.Enabled = true;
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
          }
          private void Atualizar_dtServicos()
          {
            //teste para saber se a aba serviço vai está abilitada.
            if (cfg.Ler_PeriodoDAL() != null && cfg.Ler_PeriodoDAL() != string.Empty)
            {
                cfg = new Cfg_BLL();
                Cryptography cry = new Cryptography();
                if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <=
                   Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    dtServicos.DataSource = cfg.Encher_Tabela_ServicosDAL();
                    dtServicos.Columns[1].Width = 250;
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
             Habilitar_Edicao();       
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
                if (Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy")) <=
               Convert.ToDateTime(cry.Decrypt(cfg.Ler_PeriodoDAL())))
                {
                    dtCategoria.DataSource = cfg.Encher_Tabela_CategoriaDAL();
                    dtCategoria.Columns[1].Width = 150;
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
          private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
          {
              cklbNivel.ClearSelected();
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
                  dados.Logo = tbLogo.Text;
                  dados.Clausulas = rtbClausulas.Text;
                  
                 cfg.Atualizar_DadosDAL(dados);
                 MessageBox.Show("Algumas Alterações só entrarão em vigor depois da próxima reinicialização.",
                     "Mensagem do Sistema.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  Carregar_Dados_Empresa();
              }
              Desabilitar_Edição_Dados_Empresa();
          }    
          private void Carregar_Dados_Empresa()
          {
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
              tbLogo.Text = dados.Logo;
              rtbClausulas.Text = dados.Clausulas;
              //Preenchendo o PreView com os dados.
              lblNomeEmpresa.Text = dados.Nome;
              lblEndereco1.Text = dados.Endereco_1;
              lblEndereco2.Text = dados.Endereco_2;
              lblLema.Text = dados.Lema;
              lblTelefone.Text = dados.Telefone;
              lblEmail.Text = dados.Email;
              rtbPreviewClausulas.Text = dados.Clausulas;
              if (dados.Logo != string.Empty)
              {
                  pbLogo.Image = Image.FromFile(dados.Logo);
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
          private void Encher_cbUser() 
          {
              Cfg_BLL cfg = new Cfg_BLL();
              DataTable tabela = cfg.Encher_UsuarioDAL();
              cbUser.Items.Clear();
              cbUser.Items.Add(usuario);
              cbUser.SelectedIndex = 0;
              cbApagarUser.Items.Clear();
              foreach (DataRow row in tabela.Rows)
              {
                  cbUser.Items.Add(Convert.ToString(row["Usuario"]));
                  cbApagarUser.Items.Add(Convert.ToString(row["Usuario"]));
              }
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
          private void btnApagar_Usuario_Click(object sender, EventArgs e)
          {
              if (MessageBox.Show(String.Format("O Usuário {0} será apagado. Deseja Continuar?", cbApagarUser.Text), "Apagar Usuário.",
                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
              {
                  Cfg_BLL cfg = new Cfg_BLL();
                  cfg.Apagar_UsuarioDAL(cbApagarUser.Text);
                  Encher_cbUser();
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
                metroTabControl1.SelectedTab = mtbGeral;
            }
            if (e.Control && e.KeyCode == Keys.D2)
            {
                metroTabControl1.SelectedTab = mtbUsuario;
            }
            if (e.Control && e.KeyCode == Keys.D3)
            {
                metroTabControl1.SelectedTab = mtbServicos;
            }
            if (e.Control && e.KeyCode == Keys.D4)
            {
                metroTabControl1.SelectedTab = mtbCategorias;
            }
            if (e.Control && e.KeyCode == Keys.D5)
            {
                metroTabControl1.SelectedTab = mtbRegistro;
            }

            //Teclas de Atalho para a guia Serviços
            if (metroTabControl1.SelectedTab == mtbServicos )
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
            //Teclas de Atalhos para a guia Categoria.
            if (metroTabControl1.SelectedTab == mtbCategorias)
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
          }
      }
}