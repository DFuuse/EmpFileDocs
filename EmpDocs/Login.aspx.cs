using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmpDocs
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cs);
            conn.Open();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string user = TextBox1.Text;
            string password = TextBox2.Text;

            string query = "SELECT COUNT(*) FROM Users WHERE Username='" + user + "' AND Password='" + password + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                Session["user"] = user;
                Response.Redirect("EmpGrid.aspx");
            }
            else
            {

                Response.Write("<script>alert('Invalid Username or Password');</script>");
            }

        }
    }
}