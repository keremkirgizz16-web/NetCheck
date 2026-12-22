using NetCheck.Helpers;

namespace NetCheck.Controls;

/// <summary>Temaya uygun standart kontrolleri üretir.</summary>
public static class Ui
{
    public static Button Button(string text, EventHandler onClick, bool primary = true)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(110, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Theme.Accent : Theme.CardAlt,
            ForeColor = Theme.Text,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += onClick;
        return button;
    }

    public static Label Label(string text, float size = 10, bool muted = false, bool bold = false) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = muted ? Theme.Muted : Theme.Text,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        Margin = new Padding(0, 8, 8, 0)
    };

    public static TextBox TextBox(string text, int width) => new()
    {
        Text = text,
        Width = width,
        BackColor = Theme.CardAlt,
        ForeColor = Theme.Text,
        BorderStyle = BorderStyle.FixedSingle,
        Margin = new Padding(0, 6, 12, 0)
    };

    public static DataGridView Grid(params string[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            BackgroundColor = Theme.Card,
            GridColor = Theme.Border,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            EnableHeadersVisualStyles = false
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Card,
            ForeColor = Theme.Text,
            SelectionBackColor = Theme.CardAlt,
            SelectionForeColor = Theme.Text,
            WrapMode = DataGridViewTriState.True,
            Padding = new Padding(6, 4, 6, 4)
        };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.CardAlt,
            ForeColor = Theme.Muted,
            SelectionBackColor = Theme.CardAlt,
            Padding = new Padding(6)
        };
        foreach (var column in columns) grid.Columns.Add(column, column);
        return grid;
    }
}
