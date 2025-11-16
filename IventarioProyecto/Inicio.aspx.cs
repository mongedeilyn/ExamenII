using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace IventarioProyecto
{
    public partial class Inicio : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection(
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString
        );

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarTipo();
                cargarBodega();
                cargarArticulo();
            }
        }

        void cargarTipo()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tipoArticulo", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvTipos.DataSource = dt;
                gvTipos.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("Error cargarTipo: " + ex.Message);
            }
        }

        void cargarBodega()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Bodega", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvBodegas.DataSource = dt;
                gvBodegas.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("Error cargarBodega: " + ex.Message);
            }
        }

        void cargarArticulo()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Articulo", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvArticulos.DataSource = dt;
                gvArticulos.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("Error cargarArticulo: " + ex.Message);
            }
        }
    }
}
