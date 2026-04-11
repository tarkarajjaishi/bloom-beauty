using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string sql = "SELECT Id, Username, PasswordHash, Role FROM Users WHERE Username = @Username AND IsDeleted = 0";
            DataRow user = DbHelper.ExecuteQuerySingle(sql, new SqlParameter("@Username", username));

            if (user == null)
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visible = true;
                return;
            }

            string storedHash = user["PasswordHash"].ToString();
            if (!PasswordHelper.VerifyPassword(password, storedHash))
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visible = true;
                return;
            }

            string role = user["Role"].ToString();

            var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now, DateTime.Now.AddMinutes(30), false, role);
            string encrypted = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted);
            Response.Cookies.Add(cookie);

            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrEmpty(returnUrl))
            {
                Response.Redirect(returnUrl);
            }
            else
            {
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}
