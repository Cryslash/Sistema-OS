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
        public Tela_de_Impressao_Orcamento (Modelo_Cliente modelo,Modelo_Equipamento modelo2, Modelo_Dados_Empresa modelo3,
                                  int num, string obs, List<Item_Servico> itemservico, int prev, bool send)
        {
            InitializeComponent();

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Interface_UI.Reports.Orcamento.rdlc";
            reportViewer1.LocalReport.EnableExternalImages = true;

            Microsoft.Reporting.WinForms.ReportParameter[] p = new
            Microsoft.Reporting.WinForms.ReportParameter[23];

            if (modelo.Cpf == "0")
            { modelo.Cpf = "";}
            if (modelo.Endereco == "")
            { modelo.Endereco = "Endereço 1:"; }
            if (modelo.Bairro == "")
            { modelo.Bairro = "Endereço 2:"; }
            if (modelo.Cidade == "")
            { modelo.Cidade = ""; }
            else { modelo.Cidade += "/"; }
            if (modelo.Cep == "0")
            { modelo.Cep = ""; }
            if (modelo.Fone == "0")
            { modelo.Fone = ""; }

            p[0] = new Microsoft.Reporting.WinForms.ReportParameter("Cliente", modelo.Nome+" "+modelo.Cpf);            
            p[1] = new Microsoft.Reporting.WinForms.ReportParameter("Endereco", modelo.Endereco);            
            p[2] = new Microsoft.Reporting.WinForms.ReportParameter("Bairro", modelo.Bairro);            
            p[3] = new Microsoft.Reporting.WinForms.ReportParameter("Cidade_Estado", modelo.Cidade + modelo.Estado);
            p[4] = new Microsoft.Reporting.WinForms.ReportParameter("Fone1", "tel.: "+ modelo.Cel);
            p[5] = new Microsoft.Reporting.WinForms.ReportParameter("Fone2", "tel(2): "+ modelo.Fone);
            p[6] = new Microsoft.Reporting.WinForms.ReportParameter("Email", "email: "+ modelo.Email);
            p[7] = new Microsoft.Reporting.WinForms.ReportParameter("Observacoes", obs);
            p[8] = new Microsoft.Reporting.WinForms.ReportParameter("Numero", Convert.ToString(num));
            p[9] = new Microsoft.Reporting.WinForms.ReportParameter("Data", DateTime.Now.ToString());
            p[10] = new Microsoft.Reporting.WinForms.ReportParameter("Equipamento", modelo2.Nome+" - "+modelo2.Marca+ 
                                                                 " " +modelo2.Modelo+ " NS: " +modelo2.Serial);        
            p[11] = new Microsoft.Reporting.WinForms.ReportParameter("ChkList",modelo2.ChkList);
            p[12] = new Microsoft.Reporting.WinForms.ReportParameter("ObsIniciais", modelo2.OBS);
            p[13] = new Microsoft.Reporting.WinForms.ReportParameter("Previsao", "O prazo estimado para conclusão do serviço é de "+Convert.ToString(prev)+
                                                                 " dias úteis, contados, a partir da autorização desse orçamento.");            
            p[14] = new Microsoft.Reporting.WinForms.ReportParameter("Cep", "cep: "+ modelo.Cep);            
            p[15] = new Microsoft.Reporting.WinForms.ReportParameter("Nome_Empresa", modelo3.Nome);
            p[16] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_1", modelo3.Endereco_1);
            p[17] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_2", modelo3.Endereco_2);
            p[18] = new Microsoft.Reporting.WinForms.ReportParameter("Lema", modelo3.Lema);
            p[19] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Telefone", modelo3.Telefone);
            p[20] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Email", modelo3.Email);
            p[21] = new Microsoft.Reporting.WinForms.ReportParameter("Logo", "file://" + modelo3.Logo);
            p[22] = new Microsoft.Reporting.WinForms.ReportParameter("Clausulas", modelo3.Clausulas);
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
            cpf = modelo.Cpf;
        }

        private void Tela_de_Impressao_Load(object sender, EventArgs e)
        {            
            this.reportViewer1.RefreshReport();
            if (sendMail == true)
            {
                Clientes_BLL bll = new Clientes_BLL();
                DataTable tabela = bll.Pesquisar_Cliente_CPFDAL(cpf);
                Mail mail = new Mail();
                string email = Convert.ToString(tabela.Rows[0][10]);
                mail.sendMail(reportViewer1, email);

                MessageBox.Show("Email enviado com sucesso.", "Mensagem do Sistema",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void reportViewer1_Print(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.Copies = 2;
        }      
    }
}