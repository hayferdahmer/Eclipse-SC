using System.Windows;
using EclipseSC.Desktop.ViewModels;

namespace EclipseSC.Desktop;

public partial class MainWindow : Window
{
    private readonly DashboardViewModel _viewModel;

    public MainWindow(DashboardViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.LoadAsync();
        Closed += (_, _) => _viewModel.Dispose();
    }
}
