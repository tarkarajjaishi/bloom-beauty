using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string password = txtPassword.Text;

            // Check if username already exists
            string checkUserSql = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND IsDeleted = 0";
            int userCount = (int)DbHelper.ExecuteScalar(checkUserSql, new SqlParameter("@Username", username));
            if (userCount > 0)
            {
                lblError.Text = "Username is already taken. Please choose a different one.";
                lblError.Visible = true;
                return;
            }

            // Check if email already exists
            string checkEmailSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND IsDeleted = 0";
            int emailCount = (int)DbHelper.ExecuteScalar(checkEmailSql, new SqlParameter("@Email", email));
            if (emailCount > 0)
            {
                lblError.Text = "An account with this email already exists.";
                lblError.Visible = true;
                return;
            }

            // Hash password and insert user
            string hashedPassword = PasswordHelper.HashPassword(password);
            string role = "User";

            string insertSql = @"INSERT INTO Users (FullName, Username, Email, Phone, Address, PasswordHash, Role)
                                 VALUES (@FullName, @Username, @Email, @Phone, @Address, @PasswordHash, @Role)";

            DbHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Username", username),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone),
                new SqlParameter("@Address", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address),
                new SqlParameter("@PasswordHash", hashedPassword),
                new SqlParameter("@Role", role));

            // Auto-login after registration
            var ticket = new FormsAuthenticationTicket(1, username, DateTime.Now, DateTime.Now.AddMinutes(30), false, role);
            string encrypted = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted);
            Response.Cookies.Add(cookie);

            Response.Redirect("~/Default.aspx");
        }
    }
}
