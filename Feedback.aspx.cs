using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace BloomBeauty
{
    public partial class Feedback : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendFeedback_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string message = txtMessage.Text.Trim();

            string sql = @"INSERT INTO Feedback (Name, Email, Subject, Message)
                           VALUES (@Name, @Email, @Subject, @Message)";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Email", email),
                new SqlParameter("@Subject", subject),
                new SqlParameter("@Message", message));

            // Clear form
            txtName.Text = "";
            txtEmail.Text = "";
            txtSubject.Text = "";
            txtMessage.Text = "";

            // Show success message
            pnlForm.Visible = false;
            pnlSuccess.Visible = true;
        }

        protected void btnSendAnother_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = true;
            pnlSuccess.Visible = false;
        }
    }
}
