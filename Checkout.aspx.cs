using System;
using System.Data;
using System.Data.SqlClient;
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

        private int GetCurrentUserId()
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0",
                new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
