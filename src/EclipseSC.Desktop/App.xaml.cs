using System.Windows;
using System.Windows.Threading;
using EclipseSC.Application.Startup;
using EclipseSC.Application.SystemOverview;
using EclipseSC.Desktop.ViewModels;
using EclipseSC.Infrastructure.Windows.Startup;
using EclipseSC.Infrastructure.Windows.SystemOverview;

namespace EclipseSC.Desktop;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        var provider = new WindowsSystemOverviewProvider();
        var useCase = new GetSystemOverview(provider);
        var startupProvider = new WindowsStartupInventoryProvider();
        var startupUseCase = new GetStartupInventory(startupProvider);
        var viewModel = new DashboardViewModel(useCase);
        var window = new MainWindow(viewModel, startupUseCase);
        MainWindow = window;
        window.Show();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        System.Diagnostics.Trace.TraceError(e.Exception.ToString());
        MessageBox.Show(
            "Произошла непредвиденная ошибка. Eclipse SC будет закрыт, чтобы избежать работы в нестабильном состоянии.",
            "Eclipse SC",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
        Shutdown(-1);
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        System.Diagnostics.Trace.TraceError(e.Exception.ToString());
        e.SetObserved();
    }
}
