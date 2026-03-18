
using Application.Interface;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SistemaInventario.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaInventario.Views.Report
{
    public partial class Index : System.Web.UI.Page
    {
        private int categoria { get; set; }
        private int stockMinimo { get; set; }

        private readonly IReportService _reportService;
        public Index()
        {
            _reportService = IoC.Get<IReportService>();
        }
 
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                categoria = Request.QueryString["categoria"] != null ? int.Parse(Request.QueryString["categoria"]) : 0;
                stockMinimo = Request.QueryString["stockMinimo"] != null ? int.Parse(Request.QueryString["stockMinimo"]) : 0;
                await cargarReporte();
            }
        }

        private async Task cargarReporte()
        {
            string path = Server.MapPath("~/CrystalReports/Report/ReporteProductoStockBajo.rpt");
            if (!File.Exists(path))
            {
                Response.Write("El archivo de reporte no se encontró.");
                return;
            }

            var reponse = await _reportService.GetProductosStockBajoByCategoria(categoria, stockMinimo);
            DataTable tb = reponse.Value;
            ReportDocument reportDocument = new ReportDocument();
            reportDocument.Load(path);

            reportDocument.SetDataSource(tb);

            string timestamp = DateTime.Now.ToString("yyyy_MM_dd_HHmmss");
            string fileName = $"reporte_productos_stock_bajo_{timestamp}.pdf";

            try
            {
                using (Stream stream = reportDocument.ExportToStream(ExportFormatType.PortableDocFormat))
                {
                    byte[] pdfBytes = new byte[stream.Length];
                    stream.Read(pdfBytes, 0, pdfBytes.Length);

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", $"inline; filename={fileName}");
                    Response.BinaryWrite(pdfBytes);
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();

                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Export error: " + ex.Message.Replace("'", "") + "');</script>");
            }
            finally
            {
                reportDocument.Close();
                reportDocument.Dispose();
            }
        }
    }
}