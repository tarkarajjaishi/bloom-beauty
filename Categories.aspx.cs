using System;
using System.Data;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Categories : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        private void BindCategories()
        {
            string sql = "SELECT Id, Name, Description, ImageUrl FROM Categories WHERE IsDeleted = 0 ORDER BY Name";
            DataTable dt = DbHelper.ExecuteQuery(sql);
            dlCategories.DataSource = dt;
            dlCategories.DataBind();
        }
    }
}
