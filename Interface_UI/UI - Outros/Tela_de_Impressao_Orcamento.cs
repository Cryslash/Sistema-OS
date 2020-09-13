using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interface_UI
{
    public partial class Tela_de_Impressao_Orcamento : Form
    {
        bool sendMail = false;
        string cpf = string.Empty;
        //public Tela_de_Impressao_Orcamento (Modelo_Cliente modelo,Modelo_Equipamento orcamento, Modelo_Dados_Empresa dados_empresa,
        // int num, string obs, List<Item_Servico> itemservico, int prev, bool send)
        public Tela_de_Impressao_Orcamento(Modelo_Cliente cliente, Modelo_Equipamento equipamento, Modelo_Dados_Orcamento orcamento, Modelo_Dados_Empresa dados_empresa,
                                  List<Item_Servico> itemservico, bool send)
        {
            InitializeComponent();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Interface_UI.Reports.Orcamento.rdlc";
            reportViewer1.LocalReport.EnableExternalImages = true;

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
            Microsoft.Reporting.WinForms.ReportParameter[25];

            if (cliente.Cpf == "0")
            { cliente.Cpf = "";}
            if (cliente.Endereco == "")
            { cliente.Endereco = "Endereço 1:"; }
            if (cliente.Bairro == "")
            { cliente.Bairro = "Endereço 2:"; }
            if (cliente.Cidade == "")
            { cliente.Cidade = ""; }
            else { cliente.Cidade += "/"; }
            if (cliente.Cep == "0")
            { cliente.Cep = ""; }
            if (cliente.Fone == "0")
            { cliente.Fone = ""; }

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("Cliente", cliente.Nome+" "+cliente.Cpf);            
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("Endereco", cliente.Endereco);            
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("Bairro", cliente.Bairro);            
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("Cidade_Estado", cliente.Cidade + cliente.Estado);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("Fone1", "tel.: "+ cliente.Cel);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("Fone2", "tel(2): "+ cliente.Fone);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("Email", "email: "+ cliente.Email);
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("Cep", "cep: " + cliente.Cep);
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("Data", DateTime.Now.ToString());            
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("Equipamento", equipamento.Nome + " - " + equipamento.Marca +
                                                                 " " +equipamento.Modelo+ " NS: " +equipamento.Serial);       
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("ChkList",equipamento.ChkList);            
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("ObsIniciais", equipamento.OBS);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("Observacoes", orcamento.Parecer);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("Numero", orcamento.Id.ToString());            
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("Previsao", "O prazo estimado para conclusão é de " + Convert.ToString(orcamento.Previsao) +
                                                                 " dias úteis, a partir da autorização desse orçamento.");
            p[23] = new Microsoft.Reporting.WinForms.ReportParameter("Tecnico", "(Técnico Responsável: "+orcamento.Tecnico+")");
            p[24] = new Microsoft.Reporting.WinForms.ReportParameter("Desconto", orcamento.Desconto.ToString());
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("Nome_Empresa", dados_empresa.Nome);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_1", dados_empresa.Endereco_1);
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_2", dados_empresa.Endereco_2);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("Lema", dados_empresa.Lema);
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Telefone", dados_empresa.Telefone);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Email", dados_empresa.Email);
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("Logo", "file://" + dados_empresa.Logo);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("Clausulas", dados_empresa.Clausulas);
            
            reportViewer1.LocalReport.SetParameters(p);

            var obj = itemservico[0].GetType();
            var properties = obj.GetProperties();            
            var dataSet = new DataSet();
            var dataTable = new DataTable();
            var columns = new DataColumn[properties.Length];
              for (int i = 0; i < properties.Length; i++)
               {
                 columns[i] = new DataColumn(properties[i].Name, properties[i].PropertyType);
               }
              dataTable.Columns.AddRange(columns);

              foreach (var item in itemservico)
              {
                var dataRow = dataTable.NewRow();
                var itemProperties = item.GetType().GetProperties();
                for (int i = 0; i < itemProperties.Length; i++)
                {
                    dataRow[i] = itemProperties[i].GetValue(item, null);
                }
                dataTable.Rows.Add(dataRow);
              }
            dataSet.Tables.Add(dataTable);
            ReportDataSource datasource = new ReportDataSource("DataSet1", dataSet.Tables[0]);

            reportViewer1.LocalReport.Refresh();
            this.reportViewer1.LocalReport.DataSources.Add(datasource);
            reportViewer1.RefreshReport();

            sendMail = send;
            cpf = cliente.Cpf;
        }

        private void Tela_de_Impressao_Load(object sender, EventArgs e)
        {            
            this.reportViewer1.RefreshReport();
            if (sendMail == true)
            {
                Clientes_BLL bll = new Clientes_BLL();
                DataTable tabela = bll.Pesquisar_Cliente_CPFDAL(cpf);
                Mail mail = new Mail();
                string email = Convert.ToString(tabela.Rows[0][11]);
                mail.sendMail(reportViewer1, email);

                MessageBox.Show("Email enviado com sucesso.", "Mensagem do Sistema",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void reportViewer1_Print(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.Copies = 2;
        }
        private Form retornar_fPrincipal()
        {
            Form F = null;
            foreach (Form f in Application.OpenForms.OfType<fPrincipal>())
            {
                if (f.Name == "fPrincipal")
                    F = f;
            }
            return F;
        }

        private void Tela_de_Impressao_Orcamento_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form f = retornar_fPrincipal();

            foreach (Panel p in f.Controls.OfType<Panel>())
            {
                if (p.Name == "pLeftBar")
                {
                    foreach (Button b in p.Controls.OfType<Button>())
                    {
                        if (b.Name == "btnInicio")
                            b.PerformClick();
                    }
                }
            }
        }
    }
}