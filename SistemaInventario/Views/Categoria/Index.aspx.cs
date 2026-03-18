using Application.Interface;
using SistemaInventario.Models;
using SistemaInventario.Utils;
using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaInventario.Views.Categoria
{
    public partial class Index : System.Web.UI.Page
    {
        private readonly ICategoriaService _categoriaService;

        public Index()
        {
            _categoriaService = IoC.Get<ICategoriaService>();
        }


        protected async void Page_Init(object sender, EventArgs e)
        {
            await CargarProductos();
        }

        private async Task CargarProductos()
        {
            var response = await _categoriaService.GetAllCategorias();
            List<CategoriaViewModel> categoriaViewModels = MapperEntity.mapperCategoriaViewModel(response.Value);
            gvProductos.DataSource = categoriaViewModels;
            gvProductos.DataBind();
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            var categoria = new Domain.Categoria
            {
                Nombre = txtNombre.Text,
            };

            var response = await _categoriaService.CreateCategoria(categoria);

            if(!response.IsSuccess)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'No se pudo crear la categoría.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
            }

            Limpiar();
            await CargarProductos();
        }

        protected async void btnActualizar_Click(object sender, EventArgs e)
        {
            var categoria = new Domain.Categoria
            {
                Id = int.Parse(hfId.Value),
                Nombre = txtNombre.Text
            };

            await _categoriaService.UpdateCategoria(categoria);

            Limpiar();
            await CargarProductos();

            btnActualizar.Visible = false;
            btnGuardar.Visible = true;
        }

        protected async void gvProductos_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Editar")
            {
                var response = (await _categoriaService.GetCategoriaById(id));
                var categoria = response.Value;

                hfId.Value = categoria.Id.ToString();
                txtNombre.Text = categoria.Nombre;
                
                btnGuardar.Visible = false;
                btnActualizar.Visible = true;
            }

            if (e.CommandName == "Eliminar")
            {
                await _categoriaService.DeleteCategoria(id);
                await CargarProductos();
            }
        }

        private void Limpiar()
        {
            txtNombre.Text = "";
            hfId.Value = "";
        }

        protected void gvProductos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var id = DataBinder.Eval(e.Row.DataItem, "Id").ToString();

                Button btnEditar = (Button)e.Row.FindControl("btnEditar");
                Button btnEliminar = (Button)e.Row.FindControl("btnEliminar");

            }
        }
    }
}