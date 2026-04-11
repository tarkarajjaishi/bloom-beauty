using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty.Admin
{
    public partial class ManageUsers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        private void BindUsers()
        {
            string sql = @"SELECT Id, Username, FullName, Email, Role, CreatedDate
                           FROM Users
                           WHERE IsDeleted = 0
                           ORDER BY CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql);

            gvUsers.DataSource = dt;
            gvUsers.DataBind();

            // Set the current role in each row's dropdown
            foreach (GridViewRow row in gvUsers.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddlRole = (DropDownList)row.FindControl("ddlRole");
                    string currentRole = dt.Rows[row.RowIndex]["Role"].ToString();
                    if (ddlRole.Items.FindByValue(currentRole) != null)
                    {
                        ddlRole.SelectedValue = currentRole;
                    }
                }
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateRole")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                int currentUserId = GetCurrentUserId();

                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                DropDownList ddlRole = (DropDownList)row.FindControl("ddlRole");
                string newRole = ddlRole.SelectedValue;

                // Prevent changing your own role (to avoid lockout)
                if (userId == currentUserId && newRole != "Admin")
                {
                    lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> You cannot change your own role. This would lock you out of the admin panel.";
                    lblMessage.CssClass = "alert alert-danger d-block";
                    lblMessage.Visible = true;
                    return;
                }

                string sql = "UPDATE Users SET Role=@Role WHERE Id=@Id";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Role", newRole),
                    new SqlParameter("@Id", userId));

                BindUsers();

                lblMessage.Text = "<i class='fa fa-check-circle'></i> User role updated successfully.";
                lblMessage.CssClass = "alert alert-success d-block";
                lblMessage.Visible = true;
            }
            else if (e.CommandName == "DeleteUser")
            {
                int userId = Convert.ToInt32(e.CommandArgument);
                int currentUserId = GetCurrentUserId();

                // Prevent deleting yourself
                if (userId == currentUserId)
                {
                    lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> You cannot delete your own account.";
                    lblMessage.CssClass = "alert alert-danger d-block";
                    lblMessage.Visible = true;
                    return;
                }

                string sql = "UPDATE Users SET IsDeleted=1 WHERE Id=@Id";
                DbHelper.ExecuteNonQuery(sql, new SqlParameter("@Id", userId));

                BindUsers();

                lblMessage.Text = "<i class='fa fa-check-circle'></i> User deleted successfully.";
                lblMessage.CssClass = "alert alert-success d-block";
                lblMessage.Visible = true;
            }
        }

        protected string GetRoleBadgeClass(string role)
        {
            switch (role)
            {
                case "Admin": return "badge-danger";
                case "Manager": return "badge-warning";
                case "User": return "badge-info";
                default: return "badge-secondary";
            }
        }

        private int GetCurrentUserId()
        {
            object result = DbHelper.ExecuteScalar("SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0", new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
