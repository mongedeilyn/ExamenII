<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Articulos.aspx.cs" Inherits="IventarioProyecto.Articulos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="css/Estilo.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <ul>
                <li><a href="Inicio.aspx">Inicio</a></li>
                <li><a href="TiposArticulos.aspx">Tipo Articulos</a></li>
                <li><a href="Bodega.aspx">Bodegas</a></li>
                <li><a class="active" href="Articulos.aspx">Articulos</a></li>
            </ul>
        </div>

        <div>
            <h2>Catálogo de Artículos</h2>
        </div>

        <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>

        <div>
            <label>ID:</label>
            <asp:TextBox ID="tid" runat="server"></asp:TextBox>
            <br />

            <label>Descripción:</label>
            <asp:TextBox ID="tdescripcion" runat="server"></asp:TextBox>
            <br />

            <label>Precio:</label>
            <asp:TextBox ID="tprecio" runat="server"></asp:TextBox>
            <br />

            <label>Cantidad:</label>
            <asp:TextBox ID="tcantidad" runat="server"></asp:TextBox>
            <br />

            <label>Bodega:</label>
            <asp:DropDownList ID="dbodega" runat="server"></asp:DropDownList>
            <br />

            <label>Tipo Artículo:</label>
            <asp:DropDownList ID="dtipo" runat="server"></asp:DropDownList>
            <br />
        </div>

        <div>
            <asp:Button ID="bguardar" runat="server" Text="Guardar" OnClick="bguardar_Click" />
            <asp:Button ID="bmodificar" runat="server" Text="Modificar" OnClick="bmodificar_Click" />
            <asp:Button ID="beliminar" runat="server" Text="Eliminar" OnClick="beliminar_Click" />
        </div>

    </form>
</body>
</html>
