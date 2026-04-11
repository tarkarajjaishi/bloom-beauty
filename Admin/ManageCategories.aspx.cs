using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty.Admin
{
    public partial class ManageCategories : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        private void BindCategories()
        {
            string sql = @"SELECT c.Id, c.Name, c.Description, c.ImageUrl,
                           (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id AND p.IsDeleted = 0) AS ProductCount
                           FROM Categories c
                           WHERE c.IsDeleted = 0
                           ORDER BY c.Name";
            DataTable dt = DbHelper.ExecuteQuery(sql);
            gvCategories.DataSource = dt;
            gvCategories.DataBind();
        }

        protected void gvCategories_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            BindCategories();
        }

        protected void gvCategories_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            BindCategories();
        }

        protected void gvCategories_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int categoryId = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvCategories.Rows[e.RowIndex];

            TextBox txtName = (TextBox)row.FindControl("txtEditName");
            TextBox txtDescription = (TextBox)row.FindControl("txtEditDescription");

            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> Category name cannot be empty.";
                lblMessage.CssClass = "alert alert-danger d-block";
                lblMessage.Visible = true;
                return;
            }

            string sql = "UPDATE Categories SET Name=@Name, Description=@Description WHERE Id=@Id";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", description),
                new SqlParameter("@Id", categoryId));

            gvCategories.EditIndex = -1;
            BindCategories();

            lblMessage.Text = "<i class='fa fa-check-circle'></i> Category updated successfully.";
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        protected void gvCategories_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int categoryId = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);

            string sql = "UPDATE Categories SET IsDeleted=1 WHERE Id=@Id";
            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@Id", categoryId));

            BindCategories();

            lblMessage.Text = "<i class='fa fa-check-circle'></i> Category deleted successfully.";
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private int GetCurrentUserId()
        {
            object result = DbHelper.ExecuteScalar("SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0", new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
