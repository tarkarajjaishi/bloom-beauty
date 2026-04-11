using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty.Admin
{
    public partial class AddCategory : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string name = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string imageUrl = txtImageUrl.Text.Trim();

            if (string.IsNullOrEmpty(imageUrl))
            {
                imageUrl = "~/Images/no-image.png";
            }

            try
            {
                string sql = @"INSERT INTO Categories (Name, Description, ImageUrl, IsDeleted)
                               VALUES (@Name, @Description, @ImageUrl, 0)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Description", description),
                    new SqlParameter("@ImageUrl", imageUrl));

                Response.Redirect("ManageCategories.aspx");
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
