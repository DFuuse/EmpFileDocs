using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmpDocs
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string username = Session["user"].ToString();

            string cs = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cs);
            conn.Open();

            string q = $"SELECT Role FROM Users WHERE Username='{username}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string role = cmd.ExecuteScalar().ToString();

            if (role != "admin")
            {
                liAdmin.Visible = false;
                liUpload.Visible = false;
            }
            else
            {
                liAdmin.Visible = true;
                liUpload.Visible = true;
            }
        }
    }
}