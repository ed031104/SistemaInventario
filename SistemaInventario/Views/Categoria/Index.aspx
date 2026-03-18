<%@ Page Async="true" EnableEventValidation="true" Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="SistemaInventario.Views.Categoria.Index" MasterPageFile="~/Site.Master" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Gestión de categorías</h2>
    
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
<div class="mb-3">
    <asp:HiddenField ID="hfId" runat="server" />

    <div>
        <label>Nombre</label>
        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
    </div>

    <br />

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
        CssClass="btn btn-primary"
        OnClick="btnGuardar_Click" />

    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar"
        CssClass="btn btn-warning"
        OnClick="btnActualizar_Click"
        Visible="false" />

</div>

<hr />

<asp:GridView ID="gvProductos"
    runat="server"
    AutoGenerateColumns="false"
    CssClass="table table-bordered"
    OnRowCommand="gvProductos_RowCommand"
    OnRowDataBound="gvProductos_RowDataBound">

    <Columns>

        <asp:BoundField DataField="Id" HeaderText="ID" />

        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />

        <asp:TemplateField HeaderText="Acciones">
            <ItemTemplate>

                <asp:Button
                    id="btnEditar"
                    runat="server"
                    Text="Editar"
                    CssClass="btn btn-sm btn-warning"
                    CommandName="Editar"
                    CommandArgument='<%# Eval("Id") %>' />

                <asp:Button
                    id="btnEliminar"
                    runat="server"
                    Text="Eliminar"
                    CssClass="btn btn-sm btn-danger"
                    CommandName="Eliminar"
                    CommandArgument='<%# Eval("Id") %>' />

            </ItemTemplate>
        </asp:TemplateField>

    </Columns>

</asp:GridView>

</asp:Content>