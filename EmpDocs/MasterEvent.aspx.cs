using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmpDocs
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cs);
            conn.Open();

            if (!IsPostBack)
            {
                loadgrid();
            }
            Label1.Text = Session["user"].ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string doc = TextBox1.Text;

            string query = $"Insert into DocumentNames values ('{doc}')";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            loadgrid();
           

        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            
            if (e.CommandName == "EditRow")
            {
                string query = "SELECT DocumentName FROM DocumentNames WHERE DocumentNameId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtEditDoc.Text = dr["DocumentName"].ToString();
                    hfId.Value = id.ToString();
                }

                dr.Close();

                ScriptManager.RegisterStartupScript(this, GetType(), "Popup",
                "var myModal = new bootstrap.Modal(document.getElementById('editModal')); myModal.show();",
                true);

            }

            
            else if (e.CommandName == "DeleteRow")
            {
                string query = "DELETE FROM DocumentNames WHERE DocumentNameId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                loadgrid(); 
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfId.Value);
            string name = txtEditDoc.Text;

            string query = "UPDATE DocumentNames SET DocumentName=@name WHERE DocumentNameId=@id";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            loadgrid();

            
            ScriptManager.RegisterStartupScript(this, GetType(), "hide",
                "$('#editModal').modal('hide');", true);
        }
        public void loadgrid()
        {
            string q = $"SELECT * FROM DocumentNames";
            SqlDataAdapter da = new SqlDataAdapter( q, conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}