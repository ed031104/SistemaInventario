using Application.Interface;
using SistemaInventario.Models;
using SistemaInventario.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaInventario.Views.Producto
{
    public partial class Index : System.Web.UI.Page
    {

        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;
        public Index()
        {
            _productoService = IoC.Get<IProductoService>();
            _categoriaService = IoC.Get<ICategoriaService>();
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await CargarCategorias();
                await CargarProductos();
            }
        }



        protected void btnReport_Click(object sender, EventArgs e)
        {

        }

        protected async void btnActualizar_Click(object sender, EventArgs e)
        {
            #region validaciones
            if (float.Parse(txtPrecio.Text) < 0)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El precio no puede ser negativo.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                return;
            }

            if (int.Parse(txtStock.Text) < 0)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El stock no puede ser negativo.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                return;
            }
            if (!int.TryParse(txtStock.Text, out int stock))
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El stock debe ser un número entero.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                return;
            }
            if (!float.TryParse(txtPrecio.Text, out float precio))
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El precio debe ser un número válido.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                return;
            }
            #endregion
            
            btnActualizar.Enabled = false;
            Domain.Producto producto = new Domain.Producto
            {
                Id = int.Parse(hfId.Value),
                Nombre = txtNombre.Text,
                Precio = float.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text),
                IdCategoria = int.Parse(cboCategoria.SelectedValue)
            };
            var response = await _productoService.UpdateProducto(producto);
            Limpiar();
            await CargarProductos();
            btnGuardar.Visible = true;
            btnActualizar.Visible = false;
            btnActualizar.Enabled = true;
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            int idCategoria = int.Parse(cboCategoria.SelectedValue);
            btnGuardar.Enabled = false;

            #region validaciones
            if (!int.TryParse(txtStock.Text, out int stock))
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El stock debe ser un número entero.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }
            if (!float.TryParse(txtPrecio.Text, out float precio))
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El precio debe ser un número válido.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }
            if (idCategoria <= 0)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'Debe seleccionar una categoría.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtPrecio.Text) ||
                string.IsNullOrEmpty(txtPrecio.Text) || string.IsNullOrEmpty(txtStock.Text)
                )
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'Todos los campos son obligatorios.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }
            if (float.Parse(txtPrecio.Text) < 0)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El precio no puede ser negativo.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }

            if (int.Parse(txtStock.Text) < 0)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'El stock no puede ser negativo.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }
            #endregion

            var producto = new Domain.Producto
            {
                Nombre = txtNombre.Text,
                Precio = float.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text),
                IdCategoria = idCategoria
            };

            var response = await _productoService.CreateProducto(producto);
            if (!response.IsSuccess)
            {
                string script = "swal.fire({icon: 'error', title: 'Error', text: 'No se pudo crear el producto.'});";
                ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);
                btnGuardar.Enabled = true;
                return;
            }

            string successScript = "swal.fire({icon: 'success', title: 'Éxito', text: 'Producto creado exitosamente.'});";
            ScriptManager.RegisterStartupScript(this, GetType(), "Success", successScript, true);

            await CargarProductos();
            Limpiar();
            btnGuardar.Enabled = true;
        }

        protected async void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Editar")
            {
                var response = (await _productoService.GetProductoById(id));
                var categoria = response.Value;

                hfId.Value = categoria.Id.ToString();
                txtNombre.Text = categoria.Nombre;
                txtPrecio.Text = categoria.Precio.ToString();
                txtStock.Text = categoria.Stock.ToString();
                cboCategoria.SelectedValue = categoria.IdCategoria.ToString();

                btnGuardar.Visible = false;
                btnActualizar.Visible = true;
            }

            if (e.CommandName == "Eliminar")
            {
                await _productoService.DeleteProductoById(id);
                await CargarProductos();
            }
        }

        protected void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        #region Metodos Privados
        private void Limpiar()
        {
            txtNombre.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtStock.Text = string.Empty;
            cboCategoria.SelectedIndex = 0;
        }

        private async Task CargarProductos()
        {
            var response = await _productoService.GetAllProductos();
            List<ProductoViewModel> productoViewModels = MapperEntity.mapperProductoViewModel(response.Value);
            gvProductos.DataSource = productoViewModels;
            gvProductos.DataBind();
        }

        private async Task CargarCategorias()
        {
            var response = await _categoriaService.GetAllCategorias();
            List<CategoriaViewModel> categoriaViewModels = MapperEntity.mapperCategoriaViewModel(response.Value);

            loadDataDropDown<CategoriaViewModel>(cboCategoria, categoriaViewModels, "Nombre", "ID");
            loadDataDropDown<CategoriaViewModel>(cboFilterCategoria, categoriaViewModels, "Nombre", "ID");
        }

        private void loadDataDropDown<T>(DropDownList dropDownList, List<T> datasource, string textField, string valueField)
        {
            dropDownList.DataSource = datasource;
            dropDownList.DataTextField = textField;
            dropDownList.DataValueField = valueField;
            dropDownList.DataBind();
        }
        #endregion

        protected void generateReport_Click(object sender, EventArgs e)
        {

        }
    }
}