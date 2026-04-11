using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class OrderDetails : Page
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
                LoadOrderDetails();

                // Show success message if redirected from checkout
                if (Request.QueryString["success"] == "1")
                {
                    pnlSuccess.Visible = true;
                }
            }
        }

        private void LoadOrderDetails()
        {
            int orderId;
            if (!int.TryParse(Request.QueryString["id"], out orderId) || orderId <= 0)
            {
                pnlOrder.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            int userId = GetCurrentUserId();
            if (userId <= 0)
            {
                pnlOrder.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            // Load order and verify ownership (admins/managers can view any order)
            string orderSql = @"SELECT Id, TotalAmount, Status, ShippingAddress, CreatedDate, UserId,
                                ISNULL(PaymentMethod, 'Cash on Delivery') AS PaymentMethod,
                                ISNULL(PaymentStatus, 'Pending') AS PaymentStatus
                                FROM Orders WHERE Id = @OrderId";
            DataRow order = DbHelper.ExecuteQuerySingle(orderSql, new SqlParameter("@OrderId", orderId));

            bool isAdmin = Context.User.IsInRole("Admin") || Context.User.IsInRole("Manager");
            if (order == null || (!isAdmin && Convert.ToInt32(order["UserId"]) != userId))
            {
                pnlOrder.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            // Set page title
            Page.Title = "Order #" + order["Id"].ToString();

            // Populate order info
            litOrderId.Text = order["Id"].ToString();
            litOrderNum.Text = order["Id"].ToString();
            litOrderDate.Text = Convert.ToDateTime(order["CreatedDate"]).ToString("MMMM dd, yyyy 'at' hh:mm tt");
            // Payment info
            string payMethod = order["PaymentMethod"].ToString();
            string payStatus = order["PaymentStatus"].ToString();
            string payIcon = payMethod == "eSewa"
                ? "<img src='Images/esewa-logo.svg' alt='eSewa' style='height:25px; vertical-align:middle;' /> "
                : "<i class='fa fa-money'></i> ";
            litPaymentMethod.Text = payIcon + payMethod;

            string payBadgeClass = payStatus == "Paid" ? "badge-success" : "badge-warning";
            litPaymentStatus.Text = " <span class='badge " + payBadgeClass + "'>" + payStatus + "</span>";

            litAddress.Text = order["ShippingAddress"] != DBNull.Value ? order["ShippingAddress"].ToString() : "N/A";
            litTotal.Text = Convert.ToDecimal(order["TotalAmount"]).ToString("N2");

            // Status badge
            string status = order["Status"].ToString();
            string badgeClass = GetStatusBadgeClass(status);
            litStatus.Text = "<span class='badge " + badgeClass + "'>" + status + "</span>";

            // Build timeline
            BuildTimeline(status);

            // Load order items
            string itemsSql = @"SELECT ProductName, Price, Quantity, (Price * Quantity) AS Subtotal
                                FROM OrderItems WHERE OrderId = @OrderId";
            DataTable items = DbHelper.ExecuteQuery(itemsSql, new SqlParameter("@OrderId", orderId));

            rptItems.DataSource = items;
            rptItems.DataBind();
        }

        private void BuildTimeline(string status)
        {
            if (status == "Cancelled")
            {
                pnlTimeline.Visible = false;
                pnlCancelled.Visible = true;
                return;
            }

            pnlTimeline.Visible = true;
            pnlCancelled.Visible = false;

            // Determine which steps are completed or active
            string[] steps = { "Pending", "Confirmed", "Shipped", "Delivered" };
            int currentIndex = Array.IndexOf(steps, status);

            // Pending
            if (currentIndex == 0)
                timelinePending.Attributes["class"] = "timeline-item active";
            else if (currentIndex > 0)
                timelinePending.Attributes["class"] = "timeline-item completed";

            // Confirmed
            if (currentIndex == 1)
                timelineConfirmed.Attributes["class"] = "timeline-item active";
            else if (currentIndex > 1)
                timelineConfirmed.Attributes["class"] = "timeline-item completed";

            // Shipped
            if (currentIndex == 2)
                timelineShipped.Attributes["class"] = "timeline-item active";
            else if (currentIndex > 2)
                timelineShipped.Attributes["class"] = "timeline-item completed";

            // Delivered
            if (currentIndex == 3)
                timelineDelivered.Attributes["class"] = "timeline-item completed";
        }

        private string GetStatusBadgeClass(string status)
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
