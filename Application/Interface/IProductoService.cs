using Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IProductoService
    {
        Task<ResultT<List<Domain.Producto>>> GetAllProductos();
        Task<ResultT<Domain.Producto>> GetProductoById(int id);
        Task<ResultT<Domain.Producto>> CreateProducto(Domain.Producto producto);
        Task<ResultT<Domain.Producto>> UpdateProducto(Domain.Producto producto);
        Task<Result> DeleteProductoById(int id);
        Task<ResultT<List<Domain.Producto>>> GetProductosByName(string name);
        Task<ResultT<List<Domain.Producto>>> GetProductosByCategoriaId(int categoriaId);
    }
}
