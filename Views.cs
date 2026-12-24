using System;
using System.Drawing;
using System.Windows.Forms;

namespace StockBook
{
    // Shared layout for the account and product forms.
    public class Views : Form
    {
        protected Color navy = Color.FromArgb(24, 45, 67);
        protected Color teal = Color.FromArgb(0, 115, 102);
        protected Color red = Color.FromArgb(172, 49, 56);
        protected Label status = new Label();

        protected void Setup(string title, int width, int height)
        {
            Text = "StockBook - " + title;
            Font = new Font("Segoe UI", 10);
            ForeColor = navy;
            BackColor = Color.White;
            ClientSize = new Size(width, height);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label bar = Caption("     StockBook", 0, 0, width, 60, 16);
            bar.BackColor = navy;
            bar.ForeColor = Color.White;
            status = Caption("", 28, height - 48, width - 56, 40, 10);
            status.ForeColor = red;
        }

        protected Label Caption(string text, int x, int y, int w, int h, int size)
        {
            Label label = new Label();
            label.Text = text;
            label.SetBounds(x, y, w, h);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI", size, FontStyle.Bold);
            Controls.Add(label);
            return label;
        }

        protected TextBox Field(string title, int x, int y, int width, int limit)
        {
            Caption(title, x, y, width, 24, 10);
            TextBox box = new TextBox();
            box.SetBounds(x, y + 28, width, 28);
            box.MaxLength = limit;
            Controls.Add(box);
            return box;
        }

        protected Button ActionButton(string text, int x, int y, int width,
                                      Color color, EventHandler click)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, width, 36);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Click += click;
            Controls.Add(button);
            button.BringToFront();
            return button;
        }
    }
}
