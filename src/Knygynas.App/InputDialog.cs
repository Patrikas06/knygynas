namespace Knygynas.App;

/// <summary>Paprasta įvedimo forma: laukų sąrašas ir mygtukai.</summary>
internal sealed class InputDialog : Form
{
    private readonly TableLayoutPanel _table = new() { ColumnCount = 2, AutoSize = true, Padding = new Padding(12) };
    private readonly Func<bool> _save;

    /// <param name="title">Lango antraštė.</param>
    /// <param name="save">Išsaugo duomenis; grąžinus false langas lieka atidarytas.</param>
    /// <param name="fields">Laukų pavadinimai ir valdikliai.</param>
    public InputDialog(string title, Func<bool> save, params (string Label, Control Input)[] fields)
    {
        _save = save;
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        foreach (var (label, input) in fields)
        {
            input.Width = 260;
            _table.Controls.Add(Ui.Label(label));
            _table.Controls.Add(input);
        }

        var ok = new Button { Text = "Išsaugoti", AutoSize = true };
        var cancel = new Button { Text = "Atšaukti", AutoSize = true, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) =>
        {
            if (_save()) DialogResult = DialogResult.OK;
        };

        var buttons = Ui.Bar(DockStyle.None, ok, cancel);
        _table.Controls.Add(buttons);
        _table.SetColumnSpan(buttons, 2);

        Controls.Add(_table);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}
