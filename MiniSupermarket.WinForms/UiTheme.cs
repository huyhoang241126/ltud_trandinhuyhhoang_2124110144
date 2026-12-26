namespace MiniSupermarket.WinForms
{
    /// <summary>Bộ màu và kiểu dáng dùng chung cho mọi màn hình.</summary>
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(22, 132, 86);       // xanh SafeFood
        public static readonly Color PrimaryDark = Color.FromArgb(17, 61, 46);    // nền sidebar
        public static readonly Color PrimaryHover = Color.FromArgb(28, 90, 68);
        public static readonly Color Background = Color.FromArgb(244, 247, 245);
        public static readonly Color Text = Color.FromArgb(33, 43, 38);
        private static readonly Color Blue = Color.FromArgb(37, 99, 175);
        private static readonly Color Red = Color.FromArgb(200, 55, 55);
        private static readonly Color Gray = Color.FromArgb(96, 110, 104);

        public static void Apply(Form form)
        {
            form.BackColor = Background;
            ApplyChildren(form);
        }

        private static void ApplyChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case DataGridView grid: StyleGrid(grid); continue;
                    case Button button: StyleButton(button); continue;
                    case TextBox box: box.BorderStyle = BorderStyle.FixedSingle; continue;
                    case Panel panel:   // gồm cả TableLayoutPanel, FlowLayoutPanel
                        if (panel.BackColor == Color.White || panel.BackColor == SystemColors.Control)
                            panel.BackColor = Background;
                        break;
                }
                ApplyChildren(control);
            }
        }

        public static void StyleButton(Button button)
        {
            var color = button.Name switch
            {
                "btnAdd" or "btnCheckout" or "btnLogin" or "btnRunReport" => Primary,
                "btnUpdate" or "btnSearch" or "btnPrint" => Blue,
                "btnDelete" or "btnClearCart" or "btnRemoveItem" => Red,
                _ => Gray
            };
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.Height = Math.Max(button.Height, 34);
            button.Width = Math.Max(button.Width, 110);
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(225, 232, 228);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = header.SelectionBackColor = Primary;
            header.ForeColor = header.SelectionForeColor = Color.White;
            header.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            header.Padding = new Padding(4, 6, 4, 6);
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            // Tiêu đề và dòng cao theo cỡ chữ để không bị cắt chữ
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.RowTemplate.Height = grid.Font.Height + 10;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 236, 220);
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 249);
        }
    }
}
