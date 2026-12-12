using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TiendaDI.Modelo;
using TiendaDI.Informes;
using Microsoft.EntityFrameworkCore;

namespace TiendaDI
{
    public partial class FrmVentasClientes : Form
    {
        private ReportViewer rvInforme = new ReportViewer();

        private List<LineaVentaCliente> datos = new List<LineaVentaCliente>();
        private ReportParameter[] parametros = new ReportParameter[0];
        private DateTime desdeVisto;
        private DateTime hastaVisto;

        public FrmVentasClientes()
        {
            InitializeComponent();
            rvInforme.Dock = DockStyle.Fill;
            Controls.Add(rvInforme);
            rvInforme.BringToFront();
        }

        private void FrmVentasClientes_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = new DateTime(2026, 9, 1);
            dtpHasta.Value = new DateTime(2026, 10, 31);
            cmbEstado.SelectedIndex = 0;

            rvInforme.LocalReport.ReportEmbeddedResource = "TiendaDI.Informes.InformeClientes.rdlc";
            rvInforme.SetDisplayMode(DisplayMode.PrintLayout);
            rvInforme.ZoomMode = ZoomMode.PageWidth;

            btnVer_Click(this, EventArgs.Empty);
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (desde > hasta)
            {
                MessageBox.Show("La fecha Desde no puede ser despues de la fecha Hasta.");
                return;
            }

            string? estado = cmbEstado.Text == "Todos" ? null : cmbEstado.Text;

            DateOnly dDesde = DateOnly.FromDateTime(desde);
            DateOnly dHasta = DateOnly.FromDateTime(hasta);

            using (var db = new TiendaDIContext())
            {
                var consulta = from p in db.Pedidos
                               join c in db.Clientes on p.ClienteId equals c.Id
                               join lp in db.LineasPedido on p.Id equals lp.PedidoId
                               join pr in db.Productos on lp.ProductoId equals pr.Id
                               join cat in db.Categorias on pr.CategoriaId equals cat.Id
                               where p.Fecha >= dDesde && p.Fecha <= dHasta
                               orderby c.Nombre + " " + c.Apellidos, p.Fecha
                               select new
                               {
                                   PedidoId = p.Id,
                                   p.Fecha,
                                   p.Estado,
                                   Cliente = c.Nombre + " " + c.Apellidos,
                                   c.Ciudad,
                                   Producto = pr.Nombre,
                                   Categoria = cat.Nombre,
                                   lp.Cantidad,
                                   Importe = lp.Cantidad * lp.PrecioUnitario
                               };

                if (estado != null)
                    consulta = consulta.Where(x => x.Estado == estado);

                System.Diagnostics.Debug.WriteLine(consulta.ToQueryString());

                datos = consulta.ToList()
                    .Select(x => new LineaVentaCliente
                    {
                        PedidoId = x.PedidoId,
                        Fecha = x.Fecha.ToDateTime(TimeOnly.MinValue),
                        Estado = x.Estado,
                        Cliente = x.Cliente,
                        Ciudad = x.Ciudad,
                        Producto = x.Producto,
                        Categoria = x.Categoria,
                        Cantidad = x.Cantidad,
                        Importe = x.Importe
                    })
                    .ToList();
            }

            rvInforme.LocalReport.DataSources.Clear();
            rvInforme.LocalReport.DataSources.Add(new ReportDataSource("dsClientes", datos));

            parametros = new[]
            {
                new ReportParameter("pPeriodo", desde.ToString("dd/MM/yyyy") + " al " + hasta.ToString("dd/MM/yyyy")),
                new ReportParameter("pEstado", cmbEstado.Text)
            };
            desdeVisto = desde;
            hastaVisto = hasta;

            rvInforme.LocalReport.SetParameters(parametros);
            rvInforme.RefreshReport();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Exportar("PDF");
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            rvInforme.PrintDialog();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            Exportar("EXCELOPENXML");
        }

        private void Exportar(string formato)
        {
            string extension = formato == "PDF" ? "pdf" : "xlsx";

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = formato == "PDF" ? "Documento PDF|*.pdf" : "Libro de Excel|*.xlsx";
                dlg.FileName = $"VentasClientes_{desdeVisto:yyyyMMdd}_{hastaVisto:yyyyMMdd}.{extension}";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var informe = new LocalReport();
                informe.ReportEmbeddedResource = "TiendaDI.Informes.InformeClientes.rdlc";
                informe.DataSources.Add(new ReportDataSource("dsClientes", datos));
                informe.SetParameters(parametros);

                byte[] contenido = informe.Render(formato);
                File.WriteAllBytes(dlg.FileName, contenido);

                if (MessageBox.Show("Informe generado correctamente. ¿Quieres abrirlo?", "Exportar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
                }
            }
        }
    }
}