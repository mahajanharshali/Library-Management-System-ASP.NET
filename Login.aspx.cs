using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibraryManagement.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.Cookies["LibraryUser"] != null)
            {
                txtUser.Text = Request.Cookies["LibraryUser"]["Username"];
                txtPass.Attributes["value"] = Request.Cookies["LibraryUser"]["Password"];
                chkRemember.Checked = true;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            string connStr = ConfigurationManager.ConnectionStrings["LibraryDb"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Create session
                    Session["UserId"] = dt.Rows[0]["UserId"].ToString();
                    Session["Username"] = dt.Rows[0]["Username"].ToString();
                    Session["Role"] = dt.Rows[0]["Role"].ToString();

                    // Create cookie if Remember Me checked
                    if (chkRemember.Checked)
                    {
                        Response.Cookies["LibraryUser"]["Username"] = username;
                        Response.Cookies["LibraryUser"]["Password"] = password;
                        Response.Cookies["LibraryUser"].Expires = DateTime.Now.AddDays(7);
                    }

                    Response.Redirect("Book.aspx");
                }
                else
                {
                    lblMsg.Text = "Invalid username or password!";
                }
            }
        }
    }
}