using System.Windows;
using EclipseSC.Desktop.ViewModels;

namespace EclipseSC.Desktop;

public partial class StartupManagerWindow : Window
{
    private readonly StartupManagerViewModel _viewModel;

    public StartupManagerWindow(StartupManagerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.LoadAsync();
        Closed += (_, _) => _viewModel.Dispose();
    }
}
