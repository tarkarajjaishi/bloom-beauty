using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class CategoryProducts : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            int catIdValue;
            if (!int.TryParse(Request.QueryString["id"], out catIdValue) || catIdValue <= 0)
            {
                Response.Redirect("Categories.aspx");
                return;
            }

            DataRow cat = DbHelper.ExecuteQuerySingle(
                "SELECT Name, Description FROM Categories WHERE Id=@id AND IsDeleted=0",
                new SqlParameter("@id", catIdValue));

            if (cat == null)
            {
                Response.Redirect("Categories.aspx");
                return;
            }

            Page.Title = cat["Name"].ToString();
            banner.Title = cat["Name"].ToString();
            banner.Subtitle = cat["Description"].ToString();

            DataTable dt = DbHelper.ExecuteQuery(
                "SELECT Id, Name, Description, Price, ImageUrl FROM Products WHERE CategoryId=@cid AND IsDeleted=0 ORDER BY CreatedDate DESC",
                new SqlParameter("@cid", catIdValue));

            if (dt.Rows.Count > 0)
            {
                dlProducts.DataSource = dt;
                dlProducts.DataBind();
            }
            else
            {
                pnlProducts.Visible = false;
                pnlEmpty.Visible = true;
            }
        }
    }
}
