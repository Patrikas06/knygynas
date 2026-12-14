using Knygynas.Core;

namespace Knygynas.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Ui.ShowError(e.Exception);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        AppServices services;
        try
        {
            services = new AppServices(Path.Combine(AppContext.BaseDirectory, "knygynas.db"));
        }
        catch (Exception ex)
        {
            Ui.ShowError(ex);
            return;
        }

        // Atsijungus grįžtama į prisijungimo langą.
        while (true)
        {
            using var login = new LoginForm(services);
            if (login.ShowDialog() != DialogResult.OK) return;

            using var main = new MainForm(services, login.User!);
            Application.Run(main);
            if (!main.LoggedOut) return;
        }
    }
}
