using System.Globalization;
using LongitudinalLab.Models;
using LongitudinalLab.Services;
using LongitudinalLab.Views;

namespace LongitudinalLab;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var ru = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentCulture = ru;
        CultureInfo.DefaultThreadCurrentUICulture = ru;
        Thread.CurrentThread.CurrentCulture = ru;
        Thread.CurrentThread.CurrentUICulture = ru;

        ApplicationConfiguration.Initialize();

        Application.ThreadException += (s, e) =>
            MessageBox.Show("Непредвиденная ошибка: " + e.Exception.Message, "Лонгитуд", MessageBoxButtons.OK, MessageBoxIcon.Error);

        LabData data;
        try { data = JsonStorage.LoadOrSeed(); }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть базу данных:\n" + ex.Message, "Лонгитуд", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        var repo = new LabRepository(data);

        while (true)
        {
            using var login = new LoginForm(repo);
            if (login.ShowDialog() != DialogResult.OK) return;
            repo.SignIn(login.User);
            using var main = new MainForm(repo, login.User);
            Application.Run(main);
            repo.SignOut();
            if (!main.LoggedOut) return;
        }
    }
}
