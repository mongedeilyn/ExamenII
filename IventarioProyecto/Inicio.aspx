<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="IventarioProyecto.Inicio" %>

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
                <li><a class="active" href="Inicio.aspx">Inicio</a></li>
                <li><a href="TiposArticulos.aspx">Tipo Articulos</a></li>
                <li><a href="Bodega.aspx">Bodegas</a></li>
                <li><a href="Articulos.aspx">Articulos</a></li>
            </ul>
        </div>

        <h2>Tipos de Artículos</h2>
        <asp:GridView ID="gvTipos" runat="server"></asp:GridView>

        <h2>Bodegas</h2>
        <asp:GridView ID="gvBodegas" runat="server"></asp:GridView>

        <h2>Artículos</h2>
        <asp:GridView ID="gvArticulos" runat="server"></asp:GridView>

    </form>
</body>
</html>
