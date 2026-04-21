using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmpDocs
{
    
    public partial class EmpGrid : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cs);
            conn.Open();

           
            
                loadempgrid();
            Label1.Text = Session["user"].ToString();
            
        }

        public void loadempgrid()
        {
            string username = Session["user"].ToString();

            string query = @"SELECT 
                                    d.DocumentId,
                                    dn.DocumentName,
                                    d.FilePath
                                FROM Documents d
                                JOIN DocumentNames dn ON d.DocumentNameId = dn.DocumentNameId
                                JOIN Users u ON d.UserId = u.UserId
                                WHERE u.Username = @uname;";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            da.SelectCommand.Parameters.AddWithValue("@uname", username);

            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string query = "SELECT FilePath FROM Documents WHERE DocumentId=@id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);



            string filePath = cmd.ExecuteScalar().ToString();

            string fullPath = Server.MapPath(filePath);

            if (e.CommandName == "ViewFile")
            {
                Response.ContentType = "application/pdf";
                Response.TransmitFile(fullPath);
                Response.End();
            }
            else if (e.CommandName == "DownloadFile")
            {
                Response.ContentType = "application/octet-stream";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(fullPath));
                Response.TransmitFile(fullPath);
                Response.End();
            }
        }
    }
}