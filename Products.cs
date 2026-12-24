using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StockBook
{
    public class Products : Views
    {
        TextBox product, category, price, quantity, search;
        DataGridView grid = new DataGridView();
        Label editor, count;
        Button add, update, delete;
        int selectedId;

        public Products(string user)
        {
            Setup("Products", 950, 566);
            Label account = Caption(user, 430, 0, 370, 60, 10);
            account.TextAlign = ContentAlignment.MiddleRight;
            account.BackColor = navy;
            account.ForeColor = Color.White;
            account.BringToFront();
            ActionButton("Log out", 820, 12, 102, teal, (s, e) => Close());

            editor = Caption("New product", 28, 81, 240, 38, 15);
            product = Field("Product name", 28, 133, 232, 60);
            category = Field("Category", 28, 204, 232, 40);
            price = Field("Price (BDT)", 28, 275, 110, 12);
            quantity = Field("Quantity", 150, 275, 110, 10);
            add = ActionButton("Add product", 28, 354, 232, teal, Save_Click);
            update = ActionButton("Update", 28, 402, 110, teal, Save_Click);
            delete = ActionButton("Delete", 150, 402, 110, red, Delete_Click);
            ActionButton("Clear fields", 28, 450, 232, navy, (s, e) => ClearFields());

            count = Caption("Products", 294, 81, 220, 38, 15);
            search = Field("Search by name or category", 523, 70, 274, 60);
            ActionButton("Search", 810, 90, 112, navy, (s, e) => LoadProducts());
            ActionButton("Show all", 810, 450, 112, navy, ShowAll_Click);
            search.KeyDown += Search_KeyDown;
            Caption("Select a row to edit or delete it.", 294, 450, 410, 36, 10);

            grid.SetBounds(294, 144, 628, 290);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.WhiteSmoke;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.Gainsboro;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 35;
            grid.DefaultCellStyle.SelectionBackColor = teal;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            Controls.Add(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            Load += (s, e) => LoadProducts();
        }

        private void ClearFields()
        {
            selectedId = 0;
            grid.ClearSelection();
            editor.Text = "New product";
            product.Clear();
            category.Clear();
            price.Clear();
            quantity.Clear();
            add.Enabled = true;
            update.Enabled = delete.Enabled = false;
            status.Text = "";
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                if (selectedId != 0) ClearFields();
                return;
            }
            DataGridViewRow row = grid.SelectedRows[0];
            selectedId = (int)row.Cells["ProductId"].Value;
            editor.Text = "Edit product #" + selectedId;
            product.Text = row.Cells["ProductName"].Value.ToString();
            category.Text = row.Cells["Category"].Value.ToString();
            price.Text = row.Cells["Price"].Value.ToString();
            quantity.Text = row.Cells["Quantity"].Value.ToString();
            add.Enabled = false;
            update.Enabled = delete.Enabled = true;
            status.Text = "";
        }

        private void ShowAll_Click(object sender, EventArgs e)
        {
            search.Clear();
            LoadProducts();
        }

        private void Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadProducts();
            }
        }

        private void LoadProducts(string message = "")
        {
            try
            {
                DataTable table = DataAccess.Read(
                    "SELECT ProductId, ProductName, Category, Price, Quantity " +
                    "FROM dbo.Products WHERE @word = N'' OR CHARINDEX(@word, ProductName) > 0 " +
                    "OR CHARINDEX(@word, Category) > 0 ORDER BY ProductId DESC",
                    new SqlParameter("@word", search.Text.Trim()));
                grid.DataSource = table;
                grid.Columns[0].HeaderText = "ID";
                grid.Columns[0].FillWeight = 48;
                grid.Columns[1].HeaderText = "Product";
                grid.Columns[1].FillWeight = 155;
                grid.Columns[2].FillWeight = 125;
                grid.Columns[3].HeaderText = "BDT";
                grid.Columns[3].DefaultCellStyle.Format = "0.00";
                grid.Columns[4].HeaderText = "Qty";
                grid.Columns[4].FillWeight = 65;
                count.Text = "Products (" + table.Rows.Count + ")";
                ClearFields();
                status.ForeColor = teal;
                status.Text = table.Rows.Count == 0 && message == "" ? "No products found." : message;
            }
            catch (SqlException)
            {
                status.ForeColor = red;
                status.Text = "Could not refresh the list. Check SQL Server and click Show all.";
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            decimal cost;
            int units;
            status.ForeColor = red;
            if (product.Text.Trim() == "" || category.Text.Trim() == "")
            {
                status.Text = "Enter a product name and category.";
                return;
            }
            if (!decimal.TryParse(price.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
                                  null, out cost) || cost <= 0 || cost > 99999999.99m ||
                decimal.Round(cost, 2) != cost)
            {
                status.Text = "Enter a price from 0.01 to 99999999.99 with up to two decimal places.";
                return;
            }
            if (!int.TryParse(quantity.Text, out units) || units < 0)
            {
                status.Text = "Quantity must be a whole number of zero or more.";
                return;
            }

            string sql = "INSERT INTO dbo.Products (ProductName, Category, Price, Quantity) " +
                         "VALUES (@name, @category, @price, @quantity)";
            string message = product.Text.Trim() + " added.";
            if (selectedId != 0)
            {
                sql = "UPDATE dbo.Products SET ProductName = @name, Category = @category, " +
                      "Price = @price, Quantity = @quantity WHERE ProductId = @id";
                message = product.Text.Trim() + " updated.";
            }
            ChangeProduct(sql, message, new SqlParameter("@id", selectedId),
                new SqlParameter("@name", product.Text.Trim()),
                new SqlParameter("@category", category.Text.Trim()),
                new SqlParameter("@price", cost), new SqlParameter("@quantity", units));
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            string name = grid.SelectedRows[0].Cells["ProductName"].Value.ToString();
            DialogResult choice = MessageBox.Show(this,
                "Delete " + name + " from inventory?", "Confirm deletion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (choice == DialogResult.Yes)
                ChangeProduct("DELETE FROM dbo.Products WHERE ProductId = @id",
                    name + " deleted.", new SqlParameter("@id", selectedId));
        }

        private void ChangeProduct(string sql, string message, params SqlParameter[] values)
        {
            try
            {
                int rows = DataAccess.Execute(sql, values);
                search.Clear();
                LoadProducts(rows == 1 ? message : "This record no longer exists.");
            }
            catch (SqlException)
            {
                status.ForeColor = red;
                status.Text = "Could not save the change. Check SQL Server and try again.";
            }
        }
    }
}
