using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty.Admin
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadRecentOrders();
            }
        }

        private void LoadStats()
        {
            // Total Users
            object totalUsers = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE IsDeleted=0");
            litTotalUsers.Text = totalUsers != null ? totalUsers.ToString() : "0";

            // Total Products
            object totalProducts = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Products WHERE IsDeleted=0");
            litTotalProducts.Text = totalProducts != null ? totalProducts.ToString() : "0";

            // Total Categories
            object totalCategories = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Categories WHERE IsDeleted=0");
            litTotalCategories.Text = totalCategories != null ? totalCategories.ToString() : "0";

            // Total Orders
            object totalOrders = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Orders");
            litTotalOrders.Text = totalOrders != null ? totalOrders.ToString() : "0";

            // Pending Orders
            object pendingOrders = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Orders WHERE Status='Pending'");
            litPendingOrders.Text = pendingOrders != null ? pendingOrders.ToString() : "0";

            // Total Revenue
            object totalRevenue = DbHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE Status<>'Cancelled'");
            if (totalRevenue != null && totalRevenue != DBNull.Value)
            {
                litTotalRevenue.Text = Convert.ToDecimal(totalRevenue).ToString("N2");
            }
            else
            {
                litTotalRevenue.Text = "0.00";
            }
        }

        private void LoadRecentOrders()
        {
            string sql = @"SELECT TOP 5 o.Id, o.TotalAmount, o.Status, o.CreatedDate,
                           u.FullName
                           FROM Orders o
                           INNER JOIN Users u ON o.UserId = u.Id
                           ORDER BY o.CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql);

            if (dt.Rows.Count > 0)
            {
                rptRecentOrders.DataSource = dt;
                rptRecentOrders.DataBind();
                pnlNoOrders.Visible = false;
            }
            else
            {
                rptRecentOrders.Visible = false;
                pnlNoOrders.Visible = true;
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
