using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty
{
    public partial class ProductDetails : Page
    {
        private int productId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out productId) || productId <= 0)
            {
                pnlProduct.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct();
                LoadReviews();
                SetupReviewPanel();
            }
        }

        private void LoadProduct()
        {
            string sql = @"SELECT p.Id, p.Name, p.Description, p.Price, p.ImageUrl, p.CategoryId,
                           c.Name AS CategoryName
                           FROM Products p
                           INNER JOIN Categories c ON p.CategoryId = c.Id
                           WHERE p.Id = @Id AND p.IsDeleted = 0";
            DataRow row = DbHelper.ExecuteQuerySingle(sql, new SqlParameter("@Id", productId));

            if (row == null)
            {
                pnlProduct.Visible = false;
                pnlNotFound.Visible = true;
                return;
            }

            Page.Title = row["Name"].ToString();
            litProductName.Text = row["Name"].ToString();
            litBreadcrumbName.Text = row["Name"].ToString();
            litDescription.Text = row["Description"].ToString();
            litPrice.Text = Convert.ToDecimal(row["Price"]).ToString("N2");
            litCategoryName.Text = row["CategoryName"].ToString();

            imgProduct.ImageUrl = row["ImageUrl"].ToString();
            imgProduct.AlternateText = row["Name"].ToString();

            lnkCategory.Text = row["CategoryName"].ToString();
            lnkCategory.NavigateUrl = "Products.aspx?cat=" + row["CategoryId"].ToString();
        }

        private void LoadReviews()
        {
            string sql = @"SELECT r.Rating, r.Comment, r.CreatedDate, u.FullName
                           FROM Reviews r
                           INNER JOIN Users u ON r.UserId = u.Id
                           WHERE r.ProductId = @ProductId
                           ORDER BY r.CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@ProductId", productId));

            if (dt.Rows.Count > 0)
            {
                rptReviews.DataSource = dt;
                rptReviews.DataBind();
                pnlNoReviews.Visible = false;
            }
            else
            {
                rptReviews.DataSource = null;
                rptReviews.DataBind();
                pnlNoReviews.Visible = true;
            }
        }

        private void SetupReviewPanel()
        {
            if (Request.IsAuthenticated)
            {
                pnlWriteReview.Visible = true;
                pnlLoginToReview.Visible = false;
            }
            else
            {
                pnlWriteReview.Visible = false;
                pnlLoginToReview.Visible = true;
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            int quantity = int.Parse(ddlQuantity.SelectedValue);

            // Check if item already exists in cart
            string checkSql = "SELECT Id, Quantity FROM CartItems WHERE UserId = @UserId AND ProductId = @ProductId";
            DataRow existing = DbHelper.ExecuteQuerySingle(checkSql,
                new SqlParameter("@UserId", userId),
                new SqlParameter("@ProductId", productId));

            if (existing != null)
            {
                // Update quantity
                int newQty = Convert.ToInt32(existing["Quantity"]) + quantity;
                string updateSql = "UPDATE CartItems SET Quantity = @Quantity WHERE Id = @Id";
                DbHelper.ExecuteNonQuery(updateSql,
                    new SqlParameter("@Quantity", newQty),
                    new SqlParameter("@Id", existing["Id"]));
            }
            else
            {
                // Insert new cart item
                string insertSql = "INSERT INTO CartItems (UserId, ProductId, Quantity) VALUES (@UserId, @ProductId, @Quantity)";
                DbHelper.ExecuteNonQuery(insertSql,
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@ProductId", productId),
                    new SqlParameter("@Quantity", quantity));
            }

            lblCartMessage.Text = "<span class='text-success'><i class='fa fa-check-circle'></i> Added to cart successfully!</span>";
            lblCartMessage.Visible = true;
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated) return;
            if (!int.TryParse(Request.QueryString["id"], out productId) || productId <= 0) return;

            int userId = GetCurrentUserId();
            if (userId <= 0) return;

            int rating = int.Parse(ddlRating.SelectedValue);
            string comment = txtComment.Text.Trim();

            // Check if user already reviewed this product
            string checkSql = "SELECT COUNT(*) FROM Reviews WHERE ProductId = @ProductId AND UserId = @UserId";
            int existingCount = Convert.ToInt32(DbHelper.ExecuteScalar(checkSql,
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@UserId", userId)));

            if (existingCount > 0)
            {
                lblReviewMessage.Text = "<span class='text-warning'><i class='fa fa-exclamation-circle'></i> You have already reviewed this product.</span>";
                lblReviewMessage.Visible = true;
                return;
            }

            string insertSql = "INSERT INTO Reviews (ProductId, UserId, Rating, Comment) VALUES (@ProductId, @UserId, @Rating, @Comment)";
            DbHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Rating", rating),
                new SqlParameter("@Comment", comment));

            lblReviewMessage.Text = "<span class='text-success'><i class='fa fa-check-circle'></i> Review submitted successfully!</span>";
            lblReviewMessage.Visible = true;

            txtComment.Text = "";
            LoadReviews();
        }

        private int GetCurrentUserId()
        {
            if (!Request.IsAuthenticated) return 0;

            string username = Context.User.Identity.Name;
            string sql = "SELECT Id FROM Users WHERE Username = @Username AND IsDeleted = 0";
            object result = DbHelper.ExecuteScalar(sql, new SqlParameter("@Username", username));

            if (result != null && result != DBNull.Value)
                return Convert.ToInt32(result);

            return 0;
        }

        protected string GenerateStars(int rating)
        {
            string stars = "";
            for (int i = 1; i <= 5; i++)
            {
                if (i <= rating)
                    stars += "<i class='fa fa-star'></i>";
                else
                    stars += "<i class='fa fa-star-o'></i>";
            }
            return stars;
        }
    }
}
