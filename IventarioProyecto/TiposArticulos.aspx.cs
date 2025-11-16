using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace IventarioProyecto
{
    public partial class TiposArticulos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM tipoArticulo", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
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
                "INSERT INTO tipoArticulo (descripcion) VALUES (@descripcion)", conexion))
            {
                comando.Parameters.AddWithValue("@descripcion", tdescripcion.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Tipo de artículo ingresado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al ingresar: " + ex.Message);
                }
            }
        }

        protected void beliminar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "DELETE tipoArticulo WHERE id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", tid.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Tipo de artículo eliminado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al eliminar: " + ex.Message);
                }
            }
        }

        protected void bmodificar_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE tipoArticulo SET descripcion = @descripcion WHERE id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", tid.Text.Trim());
                comando.Parameters.AddWithValue("@descripcion", tdescripcion.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    LlenarGrid();
                    JavaScriptHelper.MostrarAlerta(this, "Tipo de artículo actualizado correctamente.");
                }
                catch (Exception ex)
                {
                    JavaScriptHelper.MostrarAlerta(this, "Error al actualizar: " + ex.Message);
                }
            }
        }
    }
}
