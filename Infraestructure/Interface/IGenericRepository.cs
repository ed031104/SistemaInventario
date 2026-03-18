using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Interface
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        // <summary>
        // Obtiene una entidad que cumpla con el filtro especificado.
        // </summary>
        // <param name="filter">Una expresión lambda que define el criterio de filtrado para la entidad.</param>
        // <returns>Una tarea que representa la operación asincrónica, con el resultado de la entidad que cumple con el filtro.</returns>
        Task<TEntity> Get(Expression<Func<TEntity, bool>> filter);//como parametro una expresion labda para filtrar siempre sera regla pasar el filtro al usar este metdo

        // <summary>
        // Crea una nueva entidad en el repositorio.
        // </summary>
        // <param name="entity">La entidad que se desea crear.</param>
        // <returns>Una tarea que representa la operación asincrónica, con el resultado de la entidad creada.</returns>
        Task<TEntity> Create(TEntity entity);

        // <summary>
        // Actualiza una entidad existente en el repositorio.
        // </summary>
        // <param name="entity">La entidad que se desea actualizar.</param>
        // <returns>Una tarea que representa la operación asincrónica, con el resultado de un valor booleano que indica si la actualización fue exitosa.</returns>
        Task<bool> Update(TEntity entity);

        // <summary>
        // Elimina una entidad del repositorio.
        // </summary>
        // <param name="entity">La entidad que se desea eliminar.</param>
        // <returns>Una tarea que representa la operación asincrónica, con el resultado de un valor booleano que indica si la eliminación fue exitosa.</returns>
        Task<bool> Delete(TEntity entity);

        // <summary>
        // Consulta entidades en el repositorio que cumplan con el filtro especificado.
        // </summary>
        // <param name="filter">Una expresión lambda que define el criterio de filtrado para las entidades. Si se omite, se devolverán todas las entidades.</param>
        // <returns>Una tarea que representa la operación asincrónica, con el resultado de una consulta de entidades que cumplen con el filtro.</returns>
        Task<IQueryable<TEntity>> Consult(Expression<Func<TEntity, bool>> filter = null);
    }
}
