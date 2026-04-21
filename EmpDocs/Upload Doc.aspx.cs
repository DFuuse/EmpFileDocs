using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmpDocs
{
    public partial class Upload_Doc : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cs);
            conn.Open();

            if (!IsPostBack)
            {
                BindUsers();
                BindDocumentNames();
            }
            Label1.Text = Session["user"].ToString();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
                string user = DropDownList1.SelectedValue;
                string docname = DropDownList2.SelectedValue;

                string ext = Path.GetExtension(FileUpload1.FileName).ToLower();

                if (ext == ".pdf")
                {
                   
                    FileUpload1.SaveAs(Server.MapPath("Docs/") + Path.GetFileName(FileUpload1.FileName));
                    string attachment = "Docs/" + Path.GetFileName(FileUpload1.FileName);

                    string q = $"EXEC InsertDocument '{user}','{docname}','{attachment}'";
                    SqlCommand cmd = new SqlCommand(q, conn);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    Response.Write("<script>alert('Only PDF files allowed');</script>");
                }
            }
            
        
        public void BindUsers()
        {
            string query = "SELECT UserId, Username FROM Users";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DropDownList1.DataSource = dt;
            DropDownList1.DataTextField = "Username";   
            DropDownList1.DataValueField = "UserId";    
            DropDownList1.DataBind();

           
            DropDownList1.Items.Insert(0, new ListItem("-- Select User --", "0"));
        }
        public void BindDocumentNames()
        {
            string query = "SELECT DocumentNameId, DocumentName FROM DocumentNames";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            DropDownList2.DataSource = dt;
            DropDownList2.DataTextField = "DocumentName";   
            DropDownList2.DataValueField = "DocumentNameId"; 
            DropDownList2.DataBind();

           
            DropDownList2.Items.Insert(0, new ListItem("-- Select Document --", "0"));
        }
    }
}