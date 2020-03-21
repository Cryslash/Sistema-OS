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
    public partial class Tela_de_Impressao_Entrada : Form
    {
        public Tela_de_Impressao_Entrada(Modelo_Cliente modelo, Modelo_Equipamento modelo2, Modelo_Dados_Empresa modelo3, int num)
        {
            
            InitializeComponent();

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportEmbeddedResource =
                "Interface_UI.Reports.FolhaEntrada.rdlc";            
            reportViewer.LocalReport.EnableExternalImages = true;

            Microsoft.Reporting.WinForms.ReportParameter[] pr = new
            Microsoft.Reporting.WinForms.ReportParameter[20];

            pr[0] = new Microsoft.Reporting.WinForms.ReportParameter("Cliente", modelo.Nome + " " + modelo.Cpf);
            pr[1] = new Microsoft.Reporting.WinForms.ReportParameter("Endereco", modelo.Endereco);
            pr[2] = new Microsoft.Reporting.WinForms.ReportParameter("Bairro", modelo.Bairro);
            pr[3] = new Microsoft.Reporting.WinForms.ReportParameter("Cidade_Estado", modelo.Cidade + "/" + modelo.Estado);
            pr[4] = new Microsoft.Reporting.WinForms.ReportParameter("Cep", "cep: " + modelo.Cep);
            pr[5] = new Microsoft.Reporting.WinForms.ReportParameter("Fone1", "tel.: " + modelo.Cel);
            pr[6] = new Microsoft.Reporting.WinForms.ReportParameter("Fone2", "tel(2): " + modelo.Fone);
            pr[7] = new Microsoft.Reporting.WinForms.ReportParameter("Email", "email: " + modelo.Email);
            pr[8] = new Microsoft.Reporting.WinForms.ReportParameter("ObsIniciais", modelo2.OBS);
            pr[9] = new Microsoft.Reporting.WinForms.ReportParameter("Numero", Convert.ToString(num));
            pr[10] = new Microsoft.Reporting.WinForms.ReportParameter("Data", DateTime.Now.ToString());
            pr[11] = new Microsoft.Reporting.WinForms.ReportParameter("Equipamento", modelo2.Nome + " - " + modelo2.Marca +
                                                                 " " + modelo2.Modelo + " NS: " + modelo2.Serial);            
            pr[12] = new Microsoft.Reporting.WinForms.ReportParameter("ChkList", modelo2.ChkList);
            pr[13] = new Microsoft.Reporting.WinForms.ReportParameter("Nome_Empresa", modelo3.Nome);
            pr[14] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_1", modelo3.Endereco_1);
            pr[15] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_2", modelo3.Endereco_2);
            pr[16] = new Microsoft.Reporting.WinForms.ReportParameter("Lema", modelo3.Lema);
            pr[17] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Telefone", modelo3.Telefone);
            pr[18] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Email", modelo3.Email);
            pr[19] = new Microsoft.Reporting.WinForms.ReportParameter("Logo", "file://" + modelo3.Logo);

            reportViewer.LocalReport.SetParameters(pr);
            //            reportViewer.LocalReport.Refresh();                        
            reportViewer.RefreshReport();
        }

        private void Tela_de_Impressao_2_Load(object sender, EventArgs e)
        {            
            this.reportViewer.RefreshReport();            
        }

        private void reportViewer_Print(object sender, ReportPrintEventArgs e)
        {
            e.PrinterSettings.Copies = 2;
        }
    }
}
