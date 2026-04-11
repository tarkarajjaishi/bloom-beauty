using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty.Admin
{
    public partial class ManageOrders : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindOrders();
            }
        }

        private void BindOrders()
        {
            string filterStatus = ddlFilterStatus.SelectedValue;

            string sql;
            SqlParameter[] parameters;

            if (filterStatus == "All")
            {
                sql = @"SELECT o.Id, o.TotalAmount, o.Status, o.CreatedDate,
                        u.FullName,
                        (SELECT COUNT(*) FROM OrderItems oi WHERE oi.OrderId = o.Id) AS ItemCount
                        FROM Orders o
                        INNER JOIN Users u ON o.UserId = u.Id
                        ORDER BY o.CreatedDate DESC";
                parameters = new SqlParameter[] { };
            }
            else
            {
                sql = @"SELECT o.Id, o.TotalAmount, o.Status, o.CreatedDate,
                        u.FullName,
                        (SELECT COUNT(*) FROM OrderItems oi WHERE oi.OrderId = o.Id) AS ItemCount
                        FROM Orders o
                        INNER JOIN Users u ON o.UserId = u.Id
                        WHERE o.Status = @Status
                        ORDER BY o.CreatedDate DESC";
                parameters = new SqlParameter[] { new SqlParameter("@Status", filterStatus) };
            }

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();

            lblOrderCount.Text = dt.Rows.Count + " order(s) found";

            // Set the current status in each row's dropdown
            foreach (GridViewRow row in gvOrders.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList ddlStatus = (DropDownList)row.FindControl("ddlStatus");
                    string currentStatus = DataBinder.Eval(dt.Rows[row.RowIndex], "Status").ToString();
                    if (ddlStatus.Items.FindByValue(currentStatus) != null)
                    {
                        ddlStatus.SelectedValue = currentStatus;
                    }
                }
            }
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindOrders();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateStatus")
            {
                int orderId = Convert.ToInt32(e.CommandArgument);

                // Find the row that triggered the command
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                DropDownList ddlStatus = (DropDownList)row.FindControl("ddlStatus");
                string newStatus = ddlStatus.SelectedValue;

                string sql = "UPDATE Orders SET Status=@Status WHERE Id=@Id";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@Id", orderId));

                BindOrders();

                lblMessage.Text = "<i class='fa fa-check-circle'></i> Order #" + orderId + " status updated to " + newStatus + ".";
                lblMessage.CssClass = "alert alert-success d-block";
                lblMessage.Visible = true;
            }
        }

        protected string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Pending": return "badge-warning";
                case "Confirmed": return "badge-info";
                case "Shipped": return "badge-primary";
                case "Delivered": return "badge-success";
                case "Cancelled": return "badge-danger";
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
