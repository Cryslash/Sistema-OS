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
        public Tela_de_Impressao_Entrada(Modelo_Cliente cliente, Modelo_Equipamento equipamento, Modelo_Dados_Empresa dados, int num)
        {
            
            InitializeComponent();

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportEmbeddedResource =
                "Interface_UI.Reports.FolhaEntrada.rdlc";            
            reportViewer.LocalReport.EnableExternalImages = true;

            Microsoft.Reporting.WinForms.ReportParameter[] pr = new
            Microsoft.Reporting.WinForms.ReportParameter[21];

            pr[0] = new Microsoft.Reporting.WinForms.ReportParameter("Cliente", cliente.Nome + " " + cliente.Cpf);
            pr[1] = new Microsoft.Reporting.WinForms.ReportParameter("Endereco", cliente.Endereco);
            pr[2] = new Microsoft.Reporting.WinForms.ReportParameter("Bairro", cliente.Bairro);
            pr[3] = new Microsoft.Reporting.WinForms.ReportParameter("Cidade_Estado", cliente.Cidade + "/" + cliente.Estado);
            pr[4] = new Microsoft.Reporting.WinForms.ReportParameter("Cep", "cep: " + cliente.Cep);
            pr[5] = new Microsoft.Reporting.WinForms.ReportParameter("Fone1", "tel.: " + cliente.Cel);
            pr[6] = new Microsoft.Reporting.WinForms.ReportParameter("Fone2", "tel(2): " + cliente.Fone);
            pr[7] = new Microsoft.Reporting.WinForms.ReportParameter("Email", "email: " + cliente.Email);
            pr[8] = new Microsoft.Reporting.WinForms.ReportParameter("ObsIniciais", equipamento.OBS);
            pr[9] = new Microsoft.Reporting.WinForms.ReportParameter("Numero", Convert.ToString(num));
            pr[10] = new Microsoft.Reporting.WinForms.ReportParameter("Data", DateTime.Now.ToString());
            pr[11] = new Microsoft.Reporting.WinForms.ReportParameter("Equipamento", equipamento.Nome + " - " + equipamento.Marca +
                                                                 " " + equipamento.Modelo + " NS: " + equipamento.Serial);            
            pr[12] = new Microsoft.Reporting.WinForms.ReportParameter("ChkList", equipamento.ChkList);
            pr[13] = new Microsoft.Reporting.WinForms.ReportParameter("Nome_Empresa", dados.Nome);
            pr[14] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_1", dados.Endereco_1);
            pr[15] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Endereco_2", dados.Endereco_2);
            pr[16] = new Microsoft.Reporting.WinForms.ReportParameter("Lema", dados.Lema);
            pr[17] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Telefone", dados.Telefone);
            pr[18] = new Microsoft.Reporting.WinForms.ReportParameter("Empresa_Email", dados.Email);
            pr[19] = new Microsoft.Reporting.WinForms.ReportParameter("Logo", "file://" + dados.Logo);          
            pr[20] = new Microsoft.Reporting.WinForms.ReportParameter("Clausulas",dados.Clausulas);



            // pr[20] = new Microsoft.Reporting.WinForms.ReportParameter("Clausulas", dados.Clausulas);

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

        private void Tela_de_Impressao_Entrada_FormClosing(object sender, FormClosingEventArgs e)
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
