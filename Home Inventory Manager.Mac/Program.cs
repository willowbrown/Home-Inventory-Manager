using System.Data.SQLite;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Home_Inventory_Manager
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            // The Inventory table was first made with a link to an "Images" table that never existed.
            // The Windows app's SQLite never checks such links; this newer SQLite does unless told not to.
            SQLiteConnection.Changed += (sender, e) =>
            {
                if (e.EventType != SQLiteConnectionEventType.Opened || sender is not SQLiteConnection conn) return;
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "PRAGMA foreign_keys = OFF";
                cmd.ExecuteNonQuery();
            };

            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
    }

    internal sealed class App : Application
    {
        public override void Initialize()
        {
            Name = "Home Inventory Manager";   // shown in the macOS app menu
            RequestedThemeVariant = ThemeVariant.Light;
            Styles.Add(new FluentTheme());
            Styles.Add(new StyleInclude(new Uri("avares://HomeInventoryManager/"))
            {
                Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml"),
            });
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }
}
