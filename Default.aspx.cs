using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty
{
    public partial class Default : Page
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
            string sql = "SELECT TOP 6 Id, Name, Description, ImageUrl FROM Categories WHERE IsDeleted = 0 ORDER BY CreatedDate DESC";
            DataTable dt = DbHelper.ExecuteQuery(sql);
            dlCategories.DataSource = dt;
            dlCategories.DataBind();
        }
    }
}
