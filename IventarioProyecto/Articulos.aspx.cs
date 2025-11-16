using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace IventarioProyecto
{
    public partial class Articulos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarGrid();
                LlenarBodegas();
                LlenarTipos();
            }
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Articulo", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        protected void LlenarBodegas()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT id, nombre FROM Bodega", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                dbodega.DataSource = dr;
                dbodega.DataTextField = "nombre"; 
                dbodega.DataValueField = "id";   
                dbodega.DataBind();
            }
        }

        protected void LlenarTipos()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT id, descripcion FROM tipoArticulo", con))
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                dtipo.DataSource = dr;
                dtipo.DataTextField = "descripcion"; 
                dtipo.DataValueField = "id";         
                dtipo.DataBind();
            }
        }

        public static class JavaScriptHelper
        {
            public static void MostrarAlerta(Page page, string message)
            {
                string script = $"<script type='text/javascript'>alert('{message}');</script>";
                ClientScriptManager cs = page.ClientScript;
                cs.RegisterStartupScript(page.GetType(), "AlertScript", script);
            }
        }

        protected void bguardar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Articulo (descripcion, precio, cantidad, idbodega, idtipo) " +
                "VALUES (@descripcion, @precio, @cantidad, @idbodega, @idtipo)", conexion))
            {
                comando.Parameters.AddWithValue("@descripcion", tdescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@precio", tprecio.Text.Trim());
                comando.Parameters.AddWithValue("@cantidad", tcantidad.Text.Trim());
                comando.Parameters.AddWithValue("@idbodega", dbodega.SelectedValue);
                comando.Parameters.AddWithValue("@idtipo", dtipo.SelectedValue);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Artículo ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al ingresar artículo: " + ex.Message);
                }
            }
        }

        protected void beliminar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "DELETE Articulo WHERE id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", tid.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Artículo eliminado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al eliminar artículo: " + ex.Message);
                }
            }
        }

        protected void bmodificar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE Articulo SET descripcion=@descripcion, precio=@precio, cantidad=@cantidad, idbodega=@idbodega, idtipo=@idtipo WHERE id=@id", conexion))
            {
                comando.Parameters.AddWithValue("@id", tid.Text.Trim());
                comando.Parameters.AddWithValue("@descripcion", tdescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@precio", tprecio.Text.Trim());
                comando.Parameters.AddWithValue("@cantidad", tcantidad.Text.Trim());
                comando.Parameters.AddWithValue("@idbodega", dbodega.SelectedValue);
                comando.Parameters.AddWithValue("@idtipo", dtipo.SelectedValue);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Artículo actualizado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al actualizar artículo: " + ex.Message);
                }
            }
        }
    }
}
