using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Drawing;

namespace EarthCove.Classes
{
    public class DynamicComponentCreation
    {
        public static Panel dynamic_Panel_Create(Panel dynamicPanel, int px, int py, int sx, int sy)
        {
            Panel panel = new Panel();
            panel.Location = new Point(px, py);
            panel.Size = new Size(sx, sy);
            panel.BorderStyle = BorderStyle.None;
            panel.BackColor = Color.White;
            dynamicPanel.Controls.Add(panel);
            return panel;
        }

        public static TextBox dynamic_TextBox_Create(Panel dynamicPanel, string text, int px, int py, int sx, int sy, int frontSize,int checker)
        {
            TextBox textBox = new TextBox();
            textBox.Text = text;
            textBox.Font = new Font("Century Gothic", frontSize, FontStyle.Regular);
            textBox.Location = new Point(px, py);
            textBox.Size = new Size(sx, sy);
            textBox.BackColor = Color.White;
            if (checker == 0) textBox.ReadOnly = true;
            dynamicPanel.Controls.Add(textBox);
            return textBox;
        }

        public static DataGridView dynamic_Data_GirdView(Panel dynamicPanel, int px, int py, int sx, int sy)
        {
            DataGridView DataGrid = new DataGridView
            {
                Location = new System.Drawing.Point(px, py),
                Size = new System.Drawing.Size(sx, sy),
                AllowUserToAddRows = false,  // Disable adding new rows manually
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            DataGrid.ScrollBars = ScrollBars.Vertical;
            dynamicPanel.Controls.Add(DataGrid);
            return DataGrid;
        }
        public static Button dynamic_Button_Create(Panel dynamicPanel, string text, int px, int py, int sx, int sy, int frontSize)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Century Gothic", frontSize, FontStyle.Regular);
            button.Location = new Point(px, py);
            button.Size = new Size(sx, sy);
            button.BackColor = Color.White;
            dynamicPanel.Controls.Add(button);
            return button;
        }

        public static void dynamic_Label_Create(Panel dynamicPanel, string text, int px, int py, int sx, int sy, int frontSize)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Arial", frontSize, FontStyle.Bold);
            label.Location = new Point(px, py);
            label.Size = new Size(sx, sy);
            dynamicPanel.Controls.Add(label);
        }
    }
}
