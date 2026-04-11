using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BloomBeauty
{
    public partial class Products : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();

                // Check for category filter from query string
                string catId = Request.QueryString["cat"];
                if (!string.IsNullOrEmpty(catId))
                {
                    ddlCategory.SelectedValue = catId;
                }

                BindProducts();
            }
        }

        private void LoadCategories()
        {
            string sql = "SELECT Id, Name FROM Categories WHERE IsDeleted = 0 ORDER BY Name";
            DataTable dt = DbHelper.ExecuteQuery(sql);

            ddlCategory.Items.Clear();
            ddlCategory.Items.Add(new ListItem("All Categories", "0"));

            foreach (DataRow row in dt.Rows)
            {
                ddlCategory.Items.Add(new ListItem(row["Name"].ToString(), row["Id"].ToString()));
            }
        }

        private void BindProducts()
        {
            string sql;
            List<SqlParameter> parameters = new List<SqlParameter>();

            int categoryId = 0;
            int.TryParse(ddlCategory.SelectedValue, out categoryId);

            if (categoryId > 0)
            {
                sql = "SELECT Id, Name, Description, Price, ImageUrl FROM Products WHERE IsDeleted = 0 AND CategoryId = @CategoryId ORDER BY CreatedDate DESC";
                parameters.Add(new SqlParameter("@CategoryId", categoryId));
            }
            else
            {
                sql = "SELECT Id, Name, Description, Price, ImageUrl FROM Products WHERE IsDeleted = 0 ORDER BY CreatedDate DESC";
            }

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters.ToArray());

            if (dt.Rows.Count > 0)
            {
                dlProducts.DataSource = dt;
                dlProducts.DataBind();
                dlProducts.Visible = true;
                pnlEmpty.Visible = false;
                lblProductCount.Text = dt.Rows.Count + " product(s) found";
            }
            else
            {
                dlProducts.Visible = false;
                pnlEmpty.Visible = true;
                lblProductCount.Text = "";
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindProducts();
        }
    }
}
