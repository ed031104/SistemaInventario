<%@ Page Async="true" Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="SistemaInventario.Views.Producto.Index" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <header class="mx-5 pt-3">
        <h2>Gestión de Productos</h2>
    </header>


    <div class="mb-3 mx-5">
        <asp:HiddenField ID="hfId" runat="server" />

        <div style="display: grid; gap: 20px; grid-template-columns: 1fr 1fr 1fr">
            <div>
                <label>Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div>
                <label>Precio</label>
                <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div>
                <label>Stock</label>
                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div>
                <label>Categoría</label>
                <asp:DropDownList ID="cboCategoria" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

        </div>
        <br />

        <section class="d-flex justify-content-between">

            <div>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
                    CssClass="btn btn-primary"
                    OnClick="btnGuardar_Click" />

                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar"
                    CssClass="btn btn-warning"
                    OnClick="btnActualizar_Click"
                    Visible="false" />
            </div>

            <button id="btnReport"
                class="btn btn-success"
                data-bs-toggle="modal" data-bs-target="#Modal" data-bs-whatever="@fat"
                type="button">
                Generar Reporte</button>
        </section>

        <!-- dialog card-->
        <div class="modal fade" id="Modal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="exampleModalLabel">Reporte de productos con bajo stock
                        </h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div>
                            <div class="mb-3">
                                <label for="recipient-name" class="col-form-label">Cantidad de Stock mínimo</label>
                                <asp:TextBox
                                    ID="txtStockMinimo"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="Number"
                                    ClientIDMode="Static">
                                </asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label for="recipient-name" class="col-form-label">Categoría</label>
                                <asp:DropDownList
                                    ID="cboFilterCategoria"
                                    runat="server"
                                    CssClass="form-select"
                                    ClientIDMode="Static">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        <button  
                        id="generateReport" 
                        class="btn btn-primary"
                        onclick="showReport()">
                            Generar Reporte
                        </button>
                    </div>
                </div>
            </div>
        </div>

    </div>

    <hr />

    <div class="mx-5">
        <asp:GridView ID="gvProductos"
            runat="server"
            AutoGenerateColumns="false"
            CssClass="table table-bordered"
            OnRowCommand="gvProductos_RowCommand"
            OnRowDataBound="gvProductos_RowDataBound">

            <Columns>

                <asp:BoundField DataField="Id" HeaderText="ID" />

                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />

                <asp:BoundField DataField="Precio" HeaderText="Precio" />

                <asp:BoundField DataField="Stock" HeaderText="Stock" />

                <asp:BoundField DataField="Categoria" HeaderText="Categoría" />

                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>

                        <asp:Button
                            runat="server"
                            Text="Editar"
                            CssClass="btn btn-sm btn-warning"
                            CommandName="Editar"
                            CommandArgument='<%# Eval("Id") %>' />

                        <asp:Button
                            runat="server"
                            Text="Eliminar"
                            CssClass="btn btn-sm btn-danger"
                            CommandName="Eliminar"
                            CommandArgument='<%# Eval("Id") %>' />

                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>

        </asp:GridView>
    </div>

    <script>
        function showReport() {
            var categoria = document.getElementById("cboFilterCategoria").value;
            var stockMinimo = document.getElementById("txtStockMinimo").value;

            if (!categoria || !stockMinimo) {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Por favor, complete ambos campos para generar el reporte.'
                });
                return;
            }

            var url = "/Views/Report/Index?categoria=" + categoria + "&stockMinimo=" + stockMinimo;
            window.open(url, '_blank');
        }
    </script>

</asp:Content>