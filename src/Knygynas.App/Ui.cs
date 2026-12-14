using Knygynas.Core;

namespace Knygynas.App;

/// <summary>Bendri sąsajos elementai ir klaidų rodymas.</summary>
internal static class Ui
{
    /// <summary>Įvykdo veiksmą; klaidą parodo pranešimu. Grąžina true, jei pavyko.</summary>
    public static bool Run(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return false;
        }
    }

    public static void ShowError(Exception ex)
    {
        if (ex is AppException)
        {
            MessageBox.Show(ex.Message, "Dėmesio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "klaidos.log"), $"{DateTime.Now:s} {ex}\n");
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        MessageBox.Show($"Įvyko netikėta klaida:\n{ex.Message}", "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirm(string question) =>
        MessageBox.Show(question, "Patvirtinkite", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static Button Button(string text, Action onClick)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
        button.Click += (_, _) => Run(onClick);
        return button;
    }

    public static Label Label(string text) =>
        new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) };

    public static FlowLayoutPanel Bar(DockStyle dock, params Control[] controls)
    {
        var panel = new FlowLayoutPanel { Dock = dock, AutoSize = true, Padding = new Padding(4) };
        panel.Controls.AddRange(controls);
        return panel;
    }

    public static DataGridView Grid(params (string Header, int Weight)[] columns)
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
            BackgroundColor = SystemColors.Window
        };
        foreach (var (header, weight) in columns)
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header, FillWeight = weight });
        return grid;
    }

    /// <summary>Užpildo lentelę; kiekvienos eilutės objektas išsaugomas jos Tag lauke.</summary>
    public static void Fill<T>(DataGridView grid, IEnumerable<T> items, Func<T, object[]> cells)
    {
        grid.Rows.Clear();
        foreach (T item in items)
        {
            int index = grid.Rows.Add(cells(item));
            grid.Rows[index].Tag = item;
        }
    }

    public static T Selected<T>(DataGridView grid) =>
        grid.CurrentRow?.Tag is T item ? item : throw new AppException("Pirmiausia pasirinkite eilutę.");
}
