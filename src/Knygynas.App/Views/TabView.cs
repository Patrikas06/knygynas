namespace Knygynas.App.Views;

/// <summary>Bendra skirtuko turinio klasė.</summary>
internal abstract class TabView : UserControl
{
    /// <summary>Iš naujo perskaito duomenis iš duomenų bazės.</summary>
    public abstract void Reload();
}
