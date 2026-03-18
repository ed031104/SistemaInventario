using Application.Common;
using Application.Interface;
using Domain;
using Infraestructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Implementation
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IGenericRepository<Categoria> _categoriaRepository;
        public CategoriaService(IGenericRepository<Categoria> repository)
        {
            _categoriaRepository = repository;
        }

        public async Task<ResultT<Categoria>> CreateCategoria(Categoria categoria)
        {
            try
            {
                if (string.IsNullOrEmpty(categoria.Nombre))
                {
                    return ResultT<Categoria>.Failure();
                }
                var searchCategoria = await _categoriaRepository.Get(c => categoria.Nombre.Equals(c.Nombre));
                if (searchCategoria != null)
                {
                    return ResultT<Categoria>.Failure();
                }

                var createdCategoria = await _categoriaRepository.Create(categoria);
                return ResultT<Categoria>.Success(createdCategoria);
            }
            catch (Exception ex)
            {
                return ResultT<Categoria>.Failure(ex.Message);
            }
        }

        public async Task<Result> DeleteCategoria(int id)
        {
            try
            {
                var searchCategoria = await _categoriaRepository.Get(c => c.Id == id);
                if (searchCategoria == null)
                { return ResultT<Categoria>.Failure(); }

                var deletedCategoria = await _categoriaRepository.Delete(searchCategoria);
                return deletedCategoria ? Result.Ok() : Result.Fail();
            }
            catch (Exception e)
            {
                return ResultT<Categoria>.Failure(e.Message);
            }
        }

        public async Task<ResultT<List<Categoria>>> GetAllCategorias()
        {
            try
            {
                var categorias = await _categoriaRepository.Consult();

                if (categorias == null)
                {
                    return ResultT<List<Categoria>>.Failure();
                }
                return ResultT<List<Categoria>>.Success(categorias.ToList());
            }
            catch (Exception e)
            {
                return ResultT<List<Categoria>>.Failure(e.Message);
            }
        }

        public async Task<ResultT<Categoria>> GetCategoriaById(int id)
        {
            try
            {
                var categoria = await _categoriaRepository.Get(c => c.Id == id);
                if (categoria == null)
                {
                    return ResultT<Categoria>.Failure();
                }
                return ResultT<Categoria>.Success(categoria);
            }
            catch (Exception e)
            {
                return ResultT<Categoria>.Failure(e.Message);
            }
        }

        public async Task<ResultT<List<Categoria>>> GetCategoriasByName(string name)
        {
            try
            {
                if (string.IsNullOrEmpty(name))
                {
                    return ResultT<List<Categoria>>.Failure();
                }

                var categorias = await _categoriaRepository.Consult(c => c.Nombre.Contains(name));

                if (categorias == null)
                {
                    return ResultT<List<Categoria>>.Failure();
                }

                return ResultT<List<Categoria>>.Success(categorias.ToList());
            }
            catch (Exception e)
            {
                return ResultT<List<Categoria>>.Failure(e.Message);
            }
        }

        public async Task<ResultT<Categoria>> UpdateCategoria(Categoria categoria)
        {
            try
            {
                if (categoria == null || string.IsNullOrEmpty(categoria.Nombre))
                {
                    return ResultT<Categoria>.Failure();
                }

                var searchCategoria = await _categoriaRepository.Get(c => c.Id == categoria.Id);

                if (searchCategoria == null)
                {
                    return ResultT<Categoria>.Failure();
                }

                searchCategoria.Nombre = categoria.Nombre;

                bool updatedCategoria = await _categoriaRepository.Update(searchCategoria);

                return updatedCategoria
                        ? ResultT<Categoria>.Success(categoria)
                        : ResultT<Categoria>.Failure();
            }
            catch (Exception e)
            {
                return ResultT<Categoria>.Failure(e.Message);
            }
        }
    }
}
