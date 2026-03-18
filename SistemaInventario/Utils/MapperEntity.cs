using Domain;
using SistemaInventario.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaInventario.Utils
{
    public static class MapperEntity
    {

        public static Categoria mapperCategoria(CategoriaViewModel categoriaViewModel)
        {
            return new Categoria
            {
                Id = categoriaViewModel.Id,
                Nombre = categoriaViewModel.Nombre
            };
        }

        public static List<Categoria> mapperCategoria(List<CategoriaViewModel> categoriasViewModel)
        {
            return categoriasViewModel.Select(c => mapperCategoria(c)).ToList();
        }

        public static CategoriaViewModel mapperCategoriaViewModel(Categoria categoria)
        {
            return new CategoriaViewModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre
            };
        }

        public static List<CategoriaViewModel> mapperCategoriaViewModel(List<Categoria> categorias)
        {
            return categorias.Select(c => mapperCategoriaViewModel(c)).ToList();
        }

        public static Producto mapperProducto(ProductoViewModel productoViewModel)
        {
            return new Producto
            {
                Id = productoViewModel.Id,
                Nombre = productoViewModel.Nombre,
                Precio = productoViewModel.Precio,
                Categoria = new Categoria { Nombre = productoViewModel.categoria },
                Stock = productoViewModel.Stock
            };
        }

        public static List<Producto> mapperProducto(List<ProductoViewModel> productosViewModel)
        {
            return productosViewModel.Select(p => mapperProducto(p)).ToList();
        }

        public static ProductoViewModel mapperProductoViewModel(Producto producto)
        {
            return new ProductoViewModel
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                categoria = producto.Categoria != null ? producto.Categoria.Nombre : string.Empty,
                Stock = producto.Stock
            };
        }
        public static List<ProductoViewModel> mapperProductoViewModel(List<Producto> productos)
        {
            return productos.Select(p => mapperProductoViewModel(p)).ToList();
        }
    }
}