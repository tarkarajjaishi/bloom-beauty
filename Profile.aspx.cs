using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            string sql = "SELECT FullName, Username, Email, Phone, Address FROM Users WHERE Username = @Username AND IsDeleted = 0";
            DataRow user = DbHelper.ExecuteQuerySingle(sql, new SqlParameter("@Username", User.Identity.Name));

            if (user != null)
            {
                txtFullName.Text = user["FullName"].ToString();
                txtUsername.Text = user["Username"].ToString();
                txtEmail.Text = user["Email"].ToString();
                txtPhone.Text = user["Phone"] != DBNull.Value ? user["Phone"].ToString() : "";
                txtAddress.Text = user["Address"] != DBNull.Value ? user["Address"].ToString() : "";
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            // Check if the new email is taken by another user
            string checkEmailSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND Username <> @Username AND IsDeleted = 0";
            int emailCount = (int)DbHelper.ExecuteScalar(checkEmailSql,
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Username", User.Identity.Name));

            if (emailCount > 0)
            {
                lblError.Text = "This email is already used by another account.";
                lblError.Visible = true;
                lblSuccess.Visible = false;
                return;
            }

            string sql = @"UPDATE Users SET FullName = @FullName, Email = @Email, Phone = @Phone, Address = @Address
                           WHERE Username = @Username AND IsDeleted = 0";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Phone", string.IsNullOrEmpty(txtPhone.Text.Trim()) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                new SqlParameter("@Address", string.IsNullOrEmpty(txtAddress.Text.Trim()) ? (object)DBNull.Value : txtAddress.Text.Trim()),
                new SqlParameter("@Username", User.Identity.Name));

            lblSuccess.Text = "Profile updated successfully!";
            lblSuccess.Visible = true;
            lblError.Visible = false;
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            // Verify current password
            string sql = "SELECT PasswordHash FROM Users WHERE Username = @Username AND IsDeleted = 0";
            DataRow user = DbHelper.ExecuteQuerySingle(sql, new SqlParameter("@Username", User.Identity.Name));

            if (user == null)
            {
                lblPasswordError.Text = "User not found.";
                lblPasswordError.Visible = true;
                lblPasswordSuccess.Visible = false;
                return;
            }

            string storedHash = user["PasswordHash"].ToString();
            if (!PasswordHelper.VerifyPassword(currentPassword, storedHash))
            {
                lblPasswordError.Text = "Current password is incorrect.";
                lblPasswordError.Visible = true;
                lblPasswordSuccess.Visible = false;
                return;
            }

            // Update password
            string newHash = PasswordHelper.HashPassword(newPassword);
            string updateSql = "UPDATE Users SET PasswordHash = @PasswordHash WHERE Username = @Username AND IsDeleted = 0";
            DbHelper.ExecuteNonQuery(updateSql,
                new SqlParameter("@PasswordHash", newHash),
                new SqlParameter("@Username", User.Identity.Name));

            lblPasswordSuccess.Text = "Password changed successfully!";
            lblPasswordSuccess.Visible = true;
            lblPasswordError.Visible = false;

            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmNewPassword.Text = "";
        }
    }
}
