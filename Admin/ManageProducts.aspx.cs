using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty.Admin
{
    public partial class ManageProducts : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts();
            }
        }

        private void BindProducts()
        {
            string sql = @"SELECT p.Id, p.Name, p.Price, p.ImageUrl, p.CreatedDate,
                           c.Name AS CategoryName
                           FROM Products p
                           LEFT JOIN Categories c ON p.CategoryId = c.Id
                           WHERE p.IsDeleted = 0
                           ORDER BY p.CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql);
            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }

        protected void gvProducts_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvProducts.EditIndex = e.NewEditIndex;
            BindProducts();
        }

        protected void gvProducts_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvProducts.EditIndex = -1;
            BindProducts();
        }

        protected void gvProducts_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int productId = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvProducts.Rows[e.RowIndex];

            TextBox txtName = (TextBox)row.FindControl("txtEditName");
            TextBox txtPrice = (TextBox)row.FindControl("txtEditPrice");

            string name = txtName.Text.Trim();
            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
            {
                lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> Invalid price value.";
                lblMessage.CssClass = "alert alert-danger d-block";
                lblMessage.Visible = true;
                return;
            }

            string sql = "UPDATE Products SET Name=@Name, Price=@Price WHERE Id=@Id";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Price", price),
                new SqlParameter("@Id", productId));

            gvProducts.EditIndex = -1;
            BindProducts();

            lblMessage.Text = "<i class='fa fa-check-circle'></i> Product updated successfully.";
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productId = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);

            string sql = "UPDATE Products SET IsDeleted=1 WHERE Id=@Id";
            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@Id", productId));

            BindProducts();

            lblMessage.Text = "<i class='fa fa-check-circle'></i> Product deleted successfully.";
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
