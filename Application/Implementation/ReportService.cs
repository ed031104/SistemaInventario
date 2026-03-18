using Application.Common;
using Application.Interface;
using Domain;
using Infraestructure.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementation
{
    public class ReportService : IReportService
    {
        private readonly IGenericRepository<Producto> _repository;
        public ReportService(IGenericRepository<Producto> repository)
        {
            _repository = repository;
        }
        public async Task<ResultT<DataTable>> GetProductosStockBajoByCategoria(int categoriaId, int stockMinimo)
        {
            try
            {
                if (categoriaId <= 0)
                {
                    return ResultT<DataTable>.Failure("El ID de la categoría debe ser mayor que cero.");
                }

                var productosResult = await _repository.Consult(p => p.IdCategoria == categoriaId && p.Stock < stockMinimo);

                // Crear un DataTable para almacenar los resultados
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Id", typeof(int));
                dataTable.Columns.Add("Nombre", typeof(string));
                dataTable.Columns.Add("Precio", typeof(float));
                dataTable.Columns.Add("Stock", typeof(int));
                dataTable.Columns.Add("Categoria", typeof(string));
                dataTable.Columns.Add("TotalInversion", typeof(float));

                foreach (var producto in productosResult.ToList())
                {
                    DataRow row = dataTable.NewRow();
                    row["Id"] = producto.Id;
                    row["Nombre"] = producto.Nombre;
                    row["Precio"] = producto.Precio;
                    row["Stock"] = producto.Stock;
                    row["Categoria"] = producto.Categoria != null ? producto.Categoria.Nombre : "Sin categoría";
                    row["TotalInversion"] = producto.Precio * producto.Stock; // Calcular la inversión total
                    dataTable.Rows.Add(row);
                }

                return ResultT<DataTable>.Success(dataTable);
            }
            catch (Exception ex)
            {
                return ResultT<DataTable>.Failure($"Error al validar el ID de la categoría: {ex.Message}");
            }
        }
    }
}
