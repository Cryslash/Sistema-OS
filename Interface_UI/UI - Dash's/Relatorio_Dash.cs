using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Interface_UI
{
    public partial class Relatorio_Dash : Form
    {
        public Relatorio_Dash()
        {
            InitializeComponent();
        }
        Relatorio_BLL relatorio = null;        

        private List<string> Ultimos_Seis_Meses()
        {
            List<string> lista = new List<string>();

            for (int i = 0; i <= 5; i++)
            {
                lista.Add(DateTime.Now.AddMonths(-i).ToString("MMM/yy")); //"MM/yyyy"
            }
            return lista;
        }
        private void Encher_Paineis()
        {
            relatorio = new Relatorio_BLL();
            lbConcluidos.Text = relatorio.Painel_RelatoriosDAL("Concluído");
            lbCancelados.Text = relatorio.Painel_RelatoriosDAL("Cancelado");
            lbSemConserto.Text = relatorio.Painel_RelatoriosDAL("Sem Conserto");
            lbTotalEntradas.Text = "0";
            lbReceita.Text = "0";
        }
        private void Desenhar_Grafico_Servico_Mes()
        {
            relatorio = new Relatorio_BLL();
            DataTable tabela = relatorio.Grafico_Top_five_ServicosQTD_MesDAL();
            foreach (DataRow row in tabela.Rows)
            {
                chtServicosMes.Series["Servicos"].Points.AddXY(row["Serviço"], row["QTD."]);
            }
            try
            {
                chtServicosMes.Series["Servicos"].Points[0].Color = Color.FromArgb(147, 147, 147);                          
                chtServicosMes.Series["Servicos"].Points[1].Color = Color.FromArgb(242, 82, 68);
                chtServicosMes.Series["Servicos"].Points[2].Color = Color.FromArgb(101, 199, 142);
                chtServicosMes.Series["Servicos"].Points[3].Color = Color.FromArgb(37, 55, 69);
                chtServicosMes.Series["Servicos"].Points[4].Color = Color.FromArgb(250, 218, 75);
            }
            catch { }
        }
        private void Desenhar_Grafico_Servicos_Lucrativos_Mes()
        {
            relatorio = new Relatorio_BLL();
            DataTable tabela = relatorio.Grafico_Servicos_Lucrativos_MesDAL();
            foreach (DataRow row in tabela.Rows)
            {
                chtServicosLucrativos.Series["Servicos"].Points.AddXY(row["Serviço"], row["Valor"].ToString().Replace(",","."));
            }     
        }
        private void Desenhar_Grafico_Top_Five()
        {
            relatorio = new Relatorio_BLL();
            DataTable tabela = relatorio.Grafico_Top_Five_ServicosDAL();
            foreach (DataRow row in tabela.Rows)
            {
                string valor = "R$ " + row["Valor"].ToString();
                chtTopServicos.Series["Servicos"].Points.AddXY(row["Serviço"], valor);
            }
        }
        private void Desenhar_Grafico_Top_Five_QTD()
        {
            relatorio = new Relatorio_BLL();
            DataTable tabela = relatorio.Grafico_Top_Five_Servicos_QTDDAL();            
            foreach (DataRow row in tabela.Rows)
            {                
                chtTopServicosQTD.Series["Servicos"].Points.AddXY(row["Serviço"], row["QTD."]);
            }
            try
            {
                chtTopServicosQTD.Series["Servicos"].Points[0].Color = Color.FromArgb(147, 147, 147);                
                chtTopServicosQTD.Series["Servicos"].Points[1].Color = Color.FromArgb(242, 82, 68);
                chtTopServicosQTD.Series["Servicos"].Points[2].Color = Color.FromArgb(101, 199, 142);
                chtTopServicosQTD.Series["Servicos"].Points[3].Color = Color.FromArgb(37, 55, 69);
                chtTopServicosQTD.Series["Servicos"].Points[4].Color = Color.FromArgb(250, 218, 75);
            }
            catch { }
        }
        private void Desenhar_Grafico_OS()
        {
            relatorio = new Relatorio_BLL();
            List<string> lista = Ultimos_Seis_Meses();            
            string[] emissao = relatorio.Grafico_Qtd_OS_Ultimos_Seis_MesesDAL();
            string[] conserto = relatorio.Grafico_Consertos_Ultimos_Seis_MesesDAL();
          
            Series serie2 = new Series();
            serie2.ChartType = SeriesChartType.Area;
            serie2.Name = "Consertadas";
            //serie2.Color = Color.SkyBlue;
            serie2.BorderWidth = 3;            
            chtAberturaOS.Series.Add(serie2);

            for (int i = 0; i <= 5; i++)
            {
                chtAberturaOS.Series["Emitidas"].Points.AddXY(lista[5-i], emissao[5-i]);
                chtAberturaOS.Series["Consertadas"].Points.AddXY(lista[5-i], conserto[5-i]);
            }            
        }
        private void Desenhar_Grafico_Receita()
        {
            try
            {
                List<string> lista = Ultimos_Seis_Meses();
                relatorio = new Relatorio_BLL();
                string[] s = relatorio.Grafico_Balanco_Ultimos_Seis_MesesServicosDAL();
                string[] s2 = relatorio.Grafico_Balanco_Ultimos_Seis_MesesItensDAL();
                string[] s3 = relatorio.Grafico_Balanco_Ultimos_Seis_MesesTotalDAL();
                string[] s4 = relatorio.Grafico_Balanco_Ultimos_Seis_MesesDescontosDAL();
                for (int i = 0; i <= 5; i++)
                {
                    chtReceita.Series["Servicos"].Points.AddXY(lista[5 - i], s[5 - i].Replace(",", "."));
                    chtReceita.Series["Itens"].Points.AddXY(lista[5 - i], s2[5 - i].Replace(",", "."));
                    chtReceita.Series["Total"].Points.AddXY(lista[5 - i], Convert.ToString(Convert.ToDecimal(s3[5 - i]) - Convert.ToDecimal(s4[5 - i])).Replace(",", "."));
                    chtReceita.Series["Descontos"].Points.AddXY(lista[5 - i], s4[5 - i].Replace(",", "."));
                }

                foreach (System.Windows.Forms.DataVisualization.Charting.DataPoint point in chtReceita.Series["Total"].Points)
                {
                    if (point.YValues.Length > 0 && (double)point.YValues.GetValue(0) == 0)
                    {
                        point.IsEmpty = true;
                    }
                    else
                    {
                        point.IsEmpty = false;
                    }
                }
                foreach (System.Windows.Forms.DataVisualization.Charting.DataPoint point in chtReceita.Series["Descontos"].Points)
                {
                    if (point.YValues.Length > 0 && (double)point.YValues.GetValue(0) == 0)
                    {
                        point.IsEmpty = true;
                    }
                    else
                    {
                        point.IsEmpty = false;
                    }
                }
                foreach (System.Windows.Forms.DataVisualization.Charting.DataPoint point in chtReceita.Series["Servicos"].Points)
                {
                    if (point.YValues.Length > 0 && (double)point.YValues.GetValue(0) == 0)
                    {
                        point.IsEmpty = true;
                    }
                    else
                    {
                        point.IsEmpty = false;
                    }
                }
                foreach (System.Windows.Forms.DataVisualization.Charting.DataPoint point in chtReceita.Series["Itens"].Points)
                {
                    if (point.YValues.Length > 0 && (double)point.YValues.GetValue(0) == 0)
                    {
                        point.IsEmpty = true;
                    }
                    else
                    {
                        point.IsEmpty = false;
                    }
                }
            }
            catch
            { }            
        }        
        private void Relatorio_Dash_Load(object sender, EventArgs e)
        {
            Desenhar_Grafico_Servico_Mes();
            Desenhar_Grafico_Servicos_Lucrativos_Mes();
            Desenhar_Grafico_OS();
            Desenhar_Grafico_Top_Five();
            Desenhar_Grafico_Receita();
            Desenhar_Grafico_Top_Five_QTD();
            Encher_Paineis();
            lbTotalEntradas.Text = relatorio.Painel_Total_EntradasDAL();
            
            lblReceitaPeca.Text = "R$ " + Convert.ToDecimal(relatorio.Painel_ReceitaPecasDAL()).ToString("0.00");
            lblReceitaServicos.Text = "R$ " + Convert.ToDecimal(relatorio.Painel_ReceitaServicosDAL()).ToString("0.00");
            lblDescontos.Text = "R$ -" + Convert.ToDecimal(relatorio.Painel_DescontosDAL()).ToString("0.00");
            lbReceita.Text = "R$ " + Convert.ToString(Convert.ToDecimal(lblReceitaPeca.Text.Replace("R$ ","")) + Convert.ToDecimal(lblReceitaServicos.Text.Replace("R$ ", "")) -
                             Convert.ToDecimal(relatorio.Painel_DescontosDAL()));
        }

        private void Relatorio_Dash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1)
            {
                tabControl1.SelectedTab = mtbEsseMes;
            }
            if (e.Control && e.KeyCode == Keys.D2)
            {
                tabControl1.SelectedTab = mtbUltimosSeisMeses;
            }
        }
        //Anular o CTRL + TAB.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab))
            {
                //       Fazer nada !!
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pEsseMes_Click(object sender, EventArgs e)
        {
            pLine.Size = new Size(pEsseMes.Width -5, 5);
            pLine.Location = new Point(pEsseMes.Location.X + 5, 0);
            tabControl1.SelectedTab = mtbEsseMes;
        }

        private void pUltimosSeisMeses_Click(object sender, EventArgs e)
        {
            pLine.Size = new Size(pUltimosSeisMeses.Width -5, 5);
            pLine.Location = new Point(pUltimosSeisMeses.Location.X + 5, 0);
            tabControl1.SelectedTab = mtbUltimosSeisMeses;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            pEsseMes_Click(sender, e);
        }

        private void label11_Click(object sender, EventArgs e)
        {
            pUltimosSeisMeses_Click(sender, e);
        }
    }
}