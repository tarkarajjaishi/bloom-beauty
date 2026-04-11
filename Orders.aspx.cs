using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Orders : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                BindOrders();
            }
        }

        private void BindOrders()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            string sql = @"SELECT o.Id, o.TotalAmount, o.Status, o.CreatedDate,
                           ISNULL(o.PaymentMethod, 'Cash on Delivery') AS PaymentMethod,
                           ISNULL(o.PaymentStatus, 'Pending') AS PaymentStatus,
                           (SELECT COUNT(*) FROM OrderItems oi WHERE oi.OrderId = o.Id) AS ItemCount
                           FROM Orders o
                           WHERE o.UserId = @UserId
                           ORDER BY o.CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));

            if (dt.Rows.Count > 0)
            {
                gvOrders.DataSource = dt;
                gvOrders.DataBind();
                pnlOrders.Visible = true;
                pnlEmpty.Visible = false;
            }
            else
            {
                pnlOrders.Visible = false;
                pnlEmpty.Visible = true;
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
            object result = DbHelper.ExecuteScalar(
                "SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0",
                new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
