using System.Windows;
using SnsorPulse.ViewModels;

namespace SnsorPulse.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.Saved += () => { DialogResult = true; Close(); };
        viewModel.CancelRequested += () => { DialogResult = false; Close(); };
    }
}
