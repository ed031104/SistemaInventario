using Application.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IReportService
    {
        Task<ResultT<DataTable>> GetProductosStockBajoByCategoria(int categoriaId, int stockMinimo);
    }
}
