using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StockBook
{
    public class Login : Views
    {
        TextBox username, password, confirm;
        bool registering;

        public Login(bool signUp = false)
        {
            registering = signUp;
            string title = signUp ? "Sign up" : "Sign in";
            Setup(title, 410, signUp ? 472 : 400);
            Caption(title, 28, 74, 350, 40, 17);
            username = Field("Username", 28, 124, 354, 30);
            password = Field("Password (at least 8 characters)", 28, 196, 354, 128);
            password.UseSystemPasswordChar = true;
            if (signUp)
            {
                confirm = Field("Confirm password", 28, 268, 354, 128);
                confirm.UseSystemPasswordChar = true;
            }
            int y = signUp ? 362 : 290;
            AcceptButton = ActionButton(title, 28, y, 170, teal, Submit_Click);
            ActionButton(signUp ? "Back" : "Sign up", 212, y, 170, navy, Switch_Click);
        }

        private void Switch_Click(object sender, EventArgs e)
        {
            if (registering)
            {
                Close();
                return;
            }
            using (Login form = new Login(true))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                username.Text = form.username.Text.Trim();
                password.Clear();
                password.Focus();
                status.ForeColor = teal;
                status.Text = "Account created. Sign in to continue.";
            }
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            status.ForeColor = red;
            string name = username.Text.Trim();
            string pass = password.Text;
            if (name.Length < 3 || pass.Length < 8 || string.IsNullOrWhiteSpace(pass))
            {
                status.Text = "Use at least 3 characters for the username and 8 for the password.";
                return;
            }
            try
            {
                if (registering)
                {
                    if (pass != confirm.Text)
                    {
                        status.Text = "Passwords do not match.";
                        return;
                    }
                    DataAccess.Register(name, pass);
                    DialogResult = DialogResult.OK;
                    return;
                }
                password.Clear();
                if (!DataAccess.LoginValid(name, pass))
                {
                    status.Text = "Incorrect username or password.";
                    return;
                }
                status.Text = "";
                Hide();
                using (Products form = new Products(name))
                    form.ShowDialog();
                username.Clear();
                Show();
                username.Focus();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    status.Text = "That username is already taken.";
                else
                    status.Text = "Check SQL Server and the StockBookLab database.";
            }
        }
    }
}
