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
    public partial class Book : System.Web.UI.Page

    {

        string connStr = ConfigurationManager.ConnectionStrings["LibraryDb"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                BindBooks();
                string role = Session["Role"].ToString();
                if (role == "Student")
                {
                    btnAdd.Visible = false;
                    GridBooks.Columns[4].Visible = false; // CommandField column
                }
            }
        }

        private void BindBooks()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Books"; 
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridBooks.DataSource = dt;
                GridBooks.DataBind();
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Books(Title, Author, Available) VALUES(@t,@a,1)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@a", txtAuthor.Text.Trim());
                con.Open(); cmd.ExecuteNonQuery(); con.Close();
                BindBooks();
            }
        }
        // RowEditing
        protected void GridBooks_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridBooks.EditIndex = e.NewEditIndex; 
            BindBooks();
        }


        // Update
        protected void GridBooks_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int bookId = Convert.ToInt32(GridBooks.DataKeys[e.RowIndex].Value);
            string title = ((System.Web.UI.WebControls.TextBox)GridBooks.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string author = ((System.Web.UI.WebControls.TextBox)GridBooks.Rows[e.RowIndex].Cells[2].Controls[0]).Text;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "UPDATE Books SET Title=@t, Author=@a WHERE BookId=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@t", title);
                cmd.Parameters.AddWithValue("@a", author);
                cmd.Parameters.AddWithValue("@id", bookId);
                con.Open(); cmd.ExecuteNonQuery(); con.Close();
                GridBooks.EditIndex = -1;
                BindBooks();
            }
        }

        // Cancel Edit
        protected void GridBooks_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            GridBooks.EditIndex = -1;
            BindBooks();
        }

        // Delete
        protected void GridBooks_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int bookId = Convert.ToInt32(GridBooks.DataKeys[e.RowIndex].Value);
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Books WHERE BookId=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", bookId);
                con.Open(); cmd.ExecuteNonQuery(); con.Close();
                BindBooks();
            }

        }

        protected void GridBooks_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Borrow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int bookId = Convert.ToInt32(GridBooks.DataKeys[index].Value);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE Books SET Available=0 WHERE BookId=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", bookId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                BindBooks();
            }
        }
    }
}