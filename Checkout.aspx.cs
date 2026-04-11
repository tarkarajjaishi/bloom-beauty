using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Checkout : Page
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
                LoadCheckout();
            }
        }

        private void LoadCheckout()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            // Load cart items
            string sql = @"SELECT ci.Id AS CartItemId, ci.ProductId, ci.Quantity,
                           p.Name AS ProductName, p.Price, (ci.Quantity * p.Price) AS Subtotal
                           FROM CartItems ci
                           INNER JOIN Products p ON ci.ProductId = p.Id
                           WHERE ci.UserId = @UserId AND p.IsDeleted = 0
                           ORDER BY ci.AddedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));

            if (dt.Rows.Count == 0)
            {
                pnlCheckout.Visible = false;
                pnlEmpty.Visible = true;
                return;
            }

            rptItems.DataSource = dt;
            rptItems.DataBind();

            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Subtotal"]);
            }
            litTotal.Text = total.ToString("N2");

            // Pre-fill shipping address from user profile
            string addressSql = "SELECT Address FROM Users WHERE Id = @UserId AND IsDeleted = 0";
            object address = DbHelper.ExecuteScalar(addressSql, new SqlParameter("@UserId", userId));
            if (address != null && address != DBNull.Value)
            {
                txtShippingAddress.Text = address.ToString();
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            // Get cart items
            string cartSql = @"SELECT ci.ProductId, ci.Quantity, p.Name AS ProductName, p.Price,
                               (ci.Quantity * p.Price) AS Subtotal
                               FROM CartItems ci
                               INNER JOIN Products p ON ci.ProductId = p.Id
                               WHERE ci.UserId = @UserId AND p.IsDeleted = 0";
            DataTable cartItems = DbHelper.ExecuteQuery(cartSql, new SqlParameter("@UserId", userId));

            if (cartItems.Rows.Count == 0)
            {
                lblError.Text = "<i class='fa fa-exclamation-circle'></i> Your cart is empty.";
                lblError.Visible = true;
                return;
            }

            // Calculate total
            decimal totalAmount = 0;
            foreach (DataRow row in cartItems.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Subtotal"]);
            }

            string shippingAddress = txtShippingAddress.Text.Trim();

            // Use a connection + transaction to ensure atomicity
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert into Orders
                        string insertOrderSql = @"INSERT INTO Orders (UserId, TotalAmount, Status, ShippingAddress)
                                                   VALUES (@UserId, @TotalAmount, 'Pending', @ShippingAddress);
                                                   SELECT SCOPE_IDENTITY();";
                        int newOrderId;
                        using (SqlCommand cmd = new SqlCommand(insertOrderSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@ShippingAddress", shippingAddress);
                            newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert each cart item into OrderItems
                        foreach (DataRow item in cartItems.Rows)
                        {
                            string insertItemSql = @"INSERT INTO OrderItems (OrderId, ProductId, ProductName, Price, Quantity)
                                                      VALUES (@OrderId, @ProductId, @ProductName, @Price, @Quantity)";
                            using (SqlCommand cmd = new SqlCommand(insertItemSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OrderId", newOrderId);
                                cmd.Parameters.AddWithValue("@ProductId", item["ProductId"]);
                                cmd.Parameters.AddWithValue("@ProductName", item["ProductName"]);
                                cmd.Parameters.AddWithValue("@Price", item["Price"]);
                                cmd.Parameters.AddWithValue("@Quantity", item["Quantity"]);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Delete all CartItems for this user
                        string deleteSql = "DELETE FROM CartItems WHERE UserId = @UserId";
                        using (SqlCommand cmd = new SqlCommand(deleteSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        // Send order confirmation email notification
                        SendOrderConfirmationEmail(userId, newOrderId, totalAmount);

                        // Redirect to order details with success
                        Response.Redirect("OrderDetails.aspx?id=" + newOrderId + "&success=1");
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        lblError.Text = "<i class='fa fa-exclamation-circle'></i> An error occurred while placing your order. Please try again.";
                        lblError.Visible = true;
                    }
                }
            }
        }

        private void SendOrderConfirmationEmail(int userId, int orderId, decimal totalAmount)
        {
            try
            {
                // Get user email
                DataRow user = DbHelper.ExecuteQuerySingle(
                    "SELECT Email, FullName FROM Users WHERE Id=@id",
                    new SqlParameter("@id", userId));
                if (user == null) return;

                string toEmail = user["Email"].ToString();
                string fullName = user["FullName"].ToString();

                // Get order items for email body
                DataTable items = DbHelper.ExecuteQuery(
                    "SELECT ProductName, Price, Quantity FROM OrderItems WHERE OrderId=@oid",
                    new SqlParameter("@oid", orderId));

                // Build email body
                string itemsList = "";
                foreach (DataRow item in items.Rows)
                {
                    itemsList += string.Format("  - {0} x{1} = Rs. {2:N2}\n",
                        item["ProductName"], item["Quantity"],
                        Convert.ToDecimal(item["Price"]) * Convert.ToInt32(item["Quantity"]));
                }

                string subject = "Bloom Beauty - Order #" + orderId + " Confirmed!";
                string body = string.Format(
                    "Dear {0},\n\n" +
                    "Thank you for your order! Your order has been placed successfully.\n\n" +
                    "Order #: {1}\n" +
                    "Total: Rs. {2:N2}\n\n" +
                    "Items:\n{3}\n" +
                    "We will notify you when your order is shipped.\n\n" +
                    "Thank you for shopping with Bloom Beauty!\n" +
                    "- Bloom Beauty Team",
                    fullName, orderId, totalAmount, itemsList);

                // Configure SMTP (using Gmail as example - configurable via web.config)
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
                // Email sending is non-critical - log but don't fail the order
                // Order is already committed, so we just skip email on failure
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
