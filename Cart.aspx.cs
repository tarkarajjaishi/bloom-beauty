using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty
{
    public partial class Cart : Page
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
                BindCart();
            }
        }

        private void BindCart()
        {
            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            string sql = @"SELECT ci.Id AS CartItemId, ci.Quantity, p.Name AS ProductName,
                           p.Price, p.ImageUrl, (ci.Quantity * p.Price) AS Subtotal
                           FROM CartItems ci
                           INNER JOIN Products p ON ci.ProductId = p.Id
                           WHERE ci.UserId = @UserId AND p.IsDeleted = 0
                           ORDER BY ci.AddedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@UserId", userId));

            if (dt.Rows.Count > 0)
            {
                gvCart.DataSource = dt;
                gvCart.DataKeyNames = new string[] { "CartItemId" };
                gvCart.DataBind();

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    total += Convert.ToDecimal(row["Subtotal"]);
                }
                litTotal.Text = total.ToString("N2");

                pnlCart.Visible = true;
                pnlEmpty.Visible = false;
            }
            else
            {
                pnlCart.Visible = false;
                pnlEmpty.Visible = true;
            }
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int cartItemId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Increase")
            {
                // Cap quantity at 10
                object currentQtyObj = DbHelper.ExecuteScalar(
                    "SELECT Quantity FROM CartItems WHERE Id = @Id",
                    new SqlParameter("@Id", cartItemId));
                if (currentQtyObj != null && Convert.ToInt32(currentQtyObj) >= 10)
                {
                    lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> Maximum quantity per item is 10.";
                    lblMessage.CssClass = "alert alert-warning d-block";
                    lblMessage.Visible = true;
                }
                else
                {
                    string sql = "UPDATE CartItems SET Quantity = Quantity + 1 WHERE Id = @Id";
                    DbHelper.ExecuteNonQuery(sql, new SqlParameter("@Id", cartItemId));
                }
                BindCart();
            }
            else if (e.CommandName == "Decrease")
            {
                // Get current quantity
                object result = DbHelper.ExecuteScalar(
                    "SELECT Quantity FROM CartItems WHERE Id = @Id",
                    new SqlParameter("@Id", cartItemId));

                if (result != null)
                {
                    int currentQty = Convert.ToInt32(result);
                    if (currentQty <= 1)
                    {
                        // Remove item if quantity would go to 0
                        DbHelper.ExecuteNonQuery(
                            "DELETE FROM CartItems WHERE Id = @Id",
                            new SqlParameter("@Id", cartItemId));
                    }
                    else
                    {
                        DbHelper.ExecuteNonQuery(
                            "UPDATE CartItems SET Quantity = Quantity - 1 WHERE Id = @Id",
                            new SqlParameter("@Id", cartItemId));
                    }
                }
                BindCart();
            }
            else if (e.CommandName == "RemoveItem")
            {
                DbHelper.ExecuteNonQuery(
                    "DELETE FROM CartItems WHERE Id = @Id",
                    new SqlParameter("@Id", cartItemId));
                lblMessage.Text = "<i class='fa fa-check-circle'></i> Item removed from cart.";
                lblMessage.Visible = true;
                BindCart();
            }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("Checkout.aspx");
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
