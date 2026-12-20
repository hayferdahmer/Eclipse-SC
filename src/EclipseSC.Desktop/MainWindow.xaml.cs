using System.Windows;
using EclipseSC.Application.Startup;
using EclipseSC.Desktop.ViewModels;

namespace EclipseSC.Desktop;

public partial class MainWindow : Window
{
    private readonly DashboardViewModel _viewModel;
    private readonly GetStartupInventory _getStartupInventory;

    public MainWindow(DashboardViewModel viewModel, GetStartupInventory getStartupInventory)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _getStartupInventory = getStartupInventory;
        DataContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.LoadAsync();
        Closed += (_, _) => _viewModel.Dispose();
    }

    private void OpenStartupManager_Click(object sender, RoutedEventArgs e)
    {
        var startupViewModel = new StartupManagerViewModel(_getStartupInventory);
        var startupWindow = new StartupManagerWindow(startupViewModel) { Owner = this };
        startupWindow.Show();
    }
}
