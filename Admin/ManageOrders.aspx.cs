using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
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
                        ISNULL(o.PaymentMethod, 'Cash on Delivery') AS PaymentMethod,
                        ISNULL(o.PaymentStatus, 'Pending') AS PaymentStatus,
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
                        ISNULL(o.PaymentMethod, 'Cash on Delivery') AS PaymentMethod,
                        ISNULL(o.PaymentStatus, 'Pending') AS PaymentStatus,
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
                    string currentStatus = dt.Rows[row.RowIndex]["Status"].ToString();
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

                // Send email notification to customer about status change
                SendStatusUpdateEmail(orderId, newStatus);

                BindOrders();

                lblMessage.Text = "<i class='fa fa-check-circle'></i> Order #" + orderId + " status updated to " + newStatus + ". Email notification sent.";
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

        private void SendStatusUpdateEmail(int orderId, string newStatus)
        {
            try
            {
                DataRow order = DbHelper.ExecuteQuerySingle(
                    @"SELECT o.TotalAmount, u.Email, u.FullName
                      FROM Orders o INNER JOIN Users u ON o.UserId = u.Id
                      WHERE o.Id = @id",
                    new SqlParameter("@id", orderId));
                if (order == null) return;

                string toEmail = order["Email"].ToString();
                string fullName = order["FullName"].ToString();

                string statusMessage = "";
                switch (newStatus)
                {
                    case "Confirmed": statusMessage = "Your order has been confirmed and is being prepared."; break;
                    case "Shipped": statusMessage = "Your order has been shipped and is on its way!"; break;
                    case "Delivered": statusMessage = "Your order has been delivered. Enjoy your products!"; break;
                    case "Cancelled": statusMessage = "Your order has been cancelled. If you have questions, please contact us."; break;
                    default: statusMessage = "Your order status has been updated to: " + newStatus; break;
                }

                string subject = "Bloom Beauty - Order #" + orderId + " " + newStatus;
                string body = string.Format(
                    "Dear {0},\n\n{1}\n\nOrder #: {2}\nTotal: Rs. {3:N2}\n\n" +
                    "You can view your order details by logging into your account.\n\n" +
                    "Thank you for shopping with Bloom Beauty!\n- Bloom Beauty Team",
                    fullName, statusMessage, orderId, order["TotalAmount"]);

                string smtpHost = System.Configuration.ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com";
                int smtpPort = int.Parse(System.Configuration.ConfigurationManager.AppSettings["SmtpPort"] ?? "587");
                string smtpUser = System.Configuration.ConfigurationManager.AppSettings["SmtpUser"] ?? "";
                string smtpPass = System.Configuration.ConfigurationManager.AppSettings["SmtpPass"] ?? "";
                string fromEmail = System.Configuration.ConfigurationManager.AppSettings["FromEmail"] ?? "noreply@bloombeauty.com";

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail, "Bloom Beauty");
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;

                    using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                    {
                        smtp.EnableSsl = true;
                        if (!string.IsNullOrEmpty(smtpUser))
                        {
                            smtp.Credentials = new NetworkCredential(smtpUser, smtpPass);
                        }
                        smtp.Send(mail);
                    }
                }
            }
            catch (Exception)
            {
                // Email is non-critical - don't fail the status update
            }
        }

        private int GetCurrentUserId()
        {
            object result = DbHelper.ExecuteScalar("SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0", new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
