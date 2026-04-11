using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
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

            DataTable dt = GetCartItems(userId);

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
            litSubtotal.Text = total.ToString("N2");
            litEsewaAmount.Text = total.ToString("N2");

            // Pre-fill shipping address from user profile
            string addressSql = "SELECT Address FROM Users WHERE Id = @UserId AND IsDeleted = 0";
            object address = DbHelper.ExecuteScalar(addressSql, new SqlParameter("@UserId", userId));
            if (address != null && address != DBNull.Value)
            {
                txtShippingAddress.Text = address.ToString();
            }
        }

        private DataTable GetCartItems(int userId)
        {
            string sql = @"SELECT ci.Id AS CartItemId, ci.ProductId, ci.Quantity,
                           p.Name AS ProductName, p.Price, (ci.Quantity * p.Price) AS Subtotal
                           FROM CartItems ci
                           INNER JOIN Products p ON ci.ProductId = p.Id
                           WHERE ci.UserId = @UserId AND p.IsDeleted = 0
                           ORDER BY ci.AddedDate DESC";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));
        }

        protected void rblPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            string method = rblPaymentMethod.SelectedValue;
            pnlCOD.Visible = (method == "Cash on Delivery");
            pnlEsewa.Visible = (method == "eSewa");
            lblPaymentDisplay.Text = method;

            // Recalculate total for eSewa display
            int userId = GetCurrentUserId();
            if (userId > 0)
            {
                DataTable dt = GetCartItems(userId);
                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    total += Convert.ToDecimal(row["Subtotal"]);
                }
                litEsewaAmount.Text = total.ToString("N2");
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            // Get cart items and validate they still exist
            DataTable cartItems = GetCartItems(userId);

            if (cartItems.Rows.Count == 0)
            {
                lblError.Text = "<i class='fa fa-exclamation-circle'></i> Your cart is empty.";
                lblError.Visible = true;
                return;
            }

            // Validate shipping address
            string shippingAddress = txtShippingAddress.Text.Trim();
            if (string.IsNullOrEmpty(shippingAddress))
            {
                lblError.Text = "<i class='fa fa-exclamation-circle'></i> Please enter a shipping address.";
                lblError.Visible = true;
                return;
            }

            // Get payment method
            string paymentMethod = rblPaymentMethod.SelectedValue;
            string paymentStatus = "Pending";

            // Validate eSewa payment details
            if (paymentMethod == "eSewa")
            {
                string esewaPhone = txtEsewaPhone.Text.Trim();
                string esewaPin = txtEsewaPin.Text.Trim();

                if (string.IsNullOrEmpty(esewaPhone) || !Regex.IsMatch(esewaPhone, @"^98\d{8}$"))
                {
                    lblError.Text = "<i class='fa fa-exclamation-circle'></i> Please enter a valid eSewa mobile number (starting with 98, 10 digits).";
                    lblError.Visible = true;
                    return;
                }

                if (string.IsNullOrEmpty(esewaPin) || esewaPin.Length < 4)
                {
                    lblError.Text = "<i class='fa fa-exclamation-circle'></i> Please enter your eSewa transaction PIN (at least 4 digits).";
                    lblError.Visible = true;
                    return;
                }

                // Simulate eSewa payment processing (in production, this would call eSewa API)
                paymentStatus = "Paid";
            }

            // Calculate total
            decimal totalAmount = 0;
            foreach (DataRow row in cartItems.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Subtotal"]);
            }

            // Validate total is positive
            if (totalAmount <= 0)
            {
                lblError.Text = "<i class='fa fa-exclamation-circle'></i> Invalid order total.";
                lblError.Visible = true;
                return;
            }

            // Use a connection + transaction to ensure atomicity
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Verify all products still exist and not deleted
                        foreach (DataRow item in cartItems.Rows)
                        {
                            int productId = Convert.ToInt32(item["ProductId"]);
                            using (SqlCommand checkCmd = new SqlCommand(
                                "SELECT COUNT(*) FROM Products WHERE Id=@Id AND IsDeleted=0", conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@Id", productId);
                                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (exists == 0)
                                {
                                    transaction.Rollback();
                                    lblError.Text = "<i class='fa fa-exclamation-circle'></i> Product '" +
                                        item["ProductName"] + "' is no longer available. Please update your cart.";
                                    lblError.Visible = true;
                                    return;
                                }
                            }
                        }

                        // 2. Insert into Orders with payment info
                        string insertOrderSql = @"INSERT INTO Orders (UserId, TotalAmount, Status, ShippingAddress, PaymentMethod, PaymentStatus)
                                                   VALUES (@UserId, @TotalAmount, 'Pending', @ShippingAddress, @PaymentMethod, @PaymentStatus);
                                                   SELECT SCOPE_IDENTITY();";
                        int newOrderId;
                        using (SqlCommand cmd = new SqlCommand(insertOrderSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@ShippingAddress", shippingAddress);
                            cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                            cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
                            newOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Insert each cart item into OrderItems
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

                        // 4. Delete all CartItems for this user
                        string deleteSql = "DELETE FROM CartItems WHERE UserId = @UserId";
                        using (SqlCommand cmd = new SqlCommand(deleteSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        // Send order confirmation email notification
                        SendOrderConfirmationEmail(userId, newOrderId, totalAmount, paymentMethod);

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

        private void SendOrderConfirmationEmail(int userId, int orderId, decimal totalAmount, string paymentMethod)
        {
            try
            {
                DataRow user = DbHelper.ExecuteQuerySingle(
                    "SELECT Email, FullName FROM Users WHERE Id=@id",
                    new SqlParameter("@id", userId));
                if (user == null) return;

                string toEmail = user["Email"].ToString();
                string fullName = user["FullName"].ToString();

                DataTable items = DbHelper.ExecuteQuery(
                    "SELECT ProductName, Price, Quantity FROM OrderItems WHERE OrderId=@oid",
                    new SqlParameter("@oid", orderId));

                string itemsList = "";
                foreach (DataRow item in items.Rows)
                {
                    itemsList += string.Format("  - {0} x{1} = Rs. {2:N2}\n",
                        item["ProductName"], item["Quantity"],
                        Convert.ToDecimal(item["Price"]) * Convert.ToInt32(item["Quantity"]));
                }

                string paymentInfo = paymentMethod == "eSewa"
                    ? "Payment: Paid via eSewa"
                    : "Payment: Cash on Delivery";

                string subject = "Bloom Beauty - Order #" + orderId + " Confirmed!";
                string body = string.Format(
                    "Dear {0},\n\n" +
                    "Thank you for your order! Your order has been placed successfully.\n\n" +
                    "Order #: {1}\n" +
                    "Total: Rs. {2:N2}\n" +
                    "{3}\n\n" +
                    "Items:\n{4}\n" +
                    "We will notify you when your order is shipped.\n\n" +
                    "Thank you for shopping with Bloom Beauty!\n" +
                    "- Bloom Beauty Team",
                    fullName, orderId, totalAmount, paymentInfo, itemsList);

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
                // Email sending is non-critical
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
