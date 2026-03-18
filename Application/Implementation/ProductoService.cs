using Application.Common;
using Application.Interface;
using Domain;
using Infraestructure.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementation
{
    public class ProductoService : IProductoService
    {
        private readonly IGenericRepository<Producto> _repositoryProducto;
        private readonly IGenericRepository<Categoria> _repositoryCategoria;

        public ProductoService(IGenericRepository<Producto> repositoryProducto, IGenericRepository<Categoria> respositoryCategoria)
        {
            _repositoryProducto = repositoryProducto;
            _repositoryCategoria = respositoryCategoria;
        }

        public async Task<ResultT<Producto>> CreateProducto(Producto producto)
        {
            try
            {

                if (producto == null)
                {
                    return ResultT<Producto>.Failure("El producto no puede ser nulo.");
                }

                var createdProducto = await _repositoryProducto.Create(producto);

                if (createdProducto == null)
                {
                    return ResultT<Producto>.Failure("No se pudo crear el producto.");
                }

                return ResultT<Producto>.Success(createdProducto);
            }
            catch (Exception ex)
            {
                return ResultT<Producto>.Failure($"Error al crear el producto: {ex.Message}");
            }
        }

        public async Task<Result> DeleteProductoById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Result.Fail("El ID del producto debe ser mayor que cero.");
                }

                var existingProducto = await _repositoryProducto.Get(p => p.Id == id);
                if (existingProducto == null)
                {
                    return Result.Fail("El producto no existe.");
                }

                bool deleted = await _repositoryProducto.Delete(existingProducto);
                if (!deleted)
                {
                    return Result.Fail("No se pudo eliminar el producto.");
                }
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail($"Error al eliminar el producto: {ex.Message}");
            }
        }

        public async Task<ResultT<List<Producto>>> GetAllProductos()
        {
            try
            {
                var productos = await _repositoryProducto.Consult();
                if (productos == null)
                {
                    return ResultT<List<Producto>>.Failure("No se encontraron productos.");
                }
                return ResultT<List<Producto>>.Success(productos.ToList());
            }
            catch (Exception ex)
            {
                return ResultT<List<Producto>>.Failure($"Error al obtener los productos: {ex.Message}");
            }
        }

        public async Task<ResultT<Producto>> GetProductoById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ResultT<Producto>.Failure("El ID del producto debe ser mayor que cero.");
                }

                var producto = await _repositoryProducto.Get(p => p.Id == id);

                if (producto == null)
                {
                    return ResultT<Producto>.Failure("El producto no existe.");
                }

                return ResultT<Producto>.Success(producto);
            }
            catch (Exception ex)
            {
                return ResultT<Producto>.Failure($"Error al obtener el producto: {ex.Message}");
            }
        }

        public async Task<ResultT<List<Producto>>> GetProductosByCategoriaId(int categoriaId)
        {
            try
            {
                if (categoriaId <= 0)
                {
                    return ResultT<List<Producto>>.Failure("El ID de la categoría debe ser mayor que cero.");
                }

                var searchCategoria = await _repositoryCategoria.Get(c => c.Id == categoriaId);
                if (searchCategoria == null)
                {
                    return ResultT<List<Producto>>.Failure("La categoría no existe.");
                }

                var productos = await _repositoryProducto.Consult(p => p.IdCategoria == categoriaId);
                if (productos == null || !productos.Any())
                {
                    return ResultT<List<Producto>>.Failure("No se encontraron productos para la categoría especificada.");
                }

                return ResultT<List<Producto>>.Success(productos.ToList());

            }
            catch (Exception ex)
            {
                return ResultT<List<Producto>>.Failure($"Error al obtener los productos por categoría: {ex.Message}");
            }
        }

        public async Task<ResultT<List<Producto>>> GetProductosByName(string name)
        {
            try
            {
                if(string.IsNullOrEmpty(name))
                {
                    return ResultT<List<Producto>>.Failure("El nombre del producto no puede ser nulo o vacío.");
                }

                var productos = await _repositoryProducto.Consult(p => p.Nombre.Contains(name));

                return ResultT<List<Producto>>.Success(productos.ToList());
            }
            catch (Exception ex)
            {
                return ResultT<List<Producto>>.Failure($"Error al obtener los productos por nombre: {ex.Message}");
            }
        }

        public async Task<ResultT<Producto>> UpdateProducto(Producto producto)
        {
            try
            {
                var existingProducto = await _repositoryProducto.Get(p => p.Id == producto.Id);
                if(existingProducto == null)
                {
                    return ResultT<Producto>.Failure("El producto no existe.");
                }

                existingProducto.Nombre = producto.Nombre;
                existingProducto.Precio = producto.Precio;
                existingProducto.Stock = producto.Stock;
                existingProducto.IdCategoria = producto.IdCategoria;

                bool updatedProducto = await _repositoryProducto.Update(existingProducto);
                return updatedProducto
                    ? ResultT<Producto>.Success(existingProducto)
                    : ResultT<Producto>.Failure("No se pudo actualizar el producto.");
            }
            catch (Exception ex)
            {
                return ResultT<Producto>.Failure($"Error al actualizar el producto: {ex.Message}");
            }
        }
    }
}
