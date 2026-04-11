using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty.Admin
{
    public partial class AddProduct : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            string sql = "SELECT Id, Name FROM Categories WHERE IsDeleted=0 ORDER BY Name";
            DataTable dt = DbHelper.ExecuteQuery(sql);

            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Category --", ""));

            foreach (DataRow row in dt.Rows)
            {
                ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem(row["Name"].ToString(), row["Id"].ToString()));
            }
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
            int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
            string imageUrl = txtImageUrl.Text.Trim();

            if (string.IsNullOrEmpty(imageUrl))
            {
                imageUrl = "~/Images/no-image.png";
            }

            try
            {
                string sql = @"INSERT INTO Products (Name, Description, Price, CategoryId, ImageUrl, IsDeleted, CreatedDate)
                               VALUES (@Name, @Description, @Price, @CategoryId, @ImageUrl, 0, GETDATE())";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Description", description),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@CategoryId", categoryId),
                    new SqlParameter("@ImageUrl", imageUrl));

                Response.Redirect("ManageProducts.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "<i class='fa fa-exclamation-circle'></i> Error: " + ex.Message;
                lblMessage.Visible = true;
            }
        }

        private int GetCurrentUserId()
        {
            object result = DbHelper.ExecuteScalar("SELECT Id FROM Users WHERE Username=@u AND IsDeleted=0", new SqlParameter("@u", User.Identity.Name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
