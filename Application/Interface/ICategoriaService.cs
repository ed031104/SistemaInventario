using Application.Common;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ICategoriaService
    {
        Task<ResultT<List<Categoria>>> GetAllCategorias();
        Task<ResultT<Categoria>> GetCategoriaById(int id);
        Task<ResultT<Categoria>> CreateCategoria(Categoria categoria);
        Task<ResultT<Categoria>> UpdateCategoria(Categoria categoria);
        Task<Result> DeleteCategoria(int id);
        Task<ResultT<List<Categoria>>> GetCategoriasByName(string name);
    }
}
