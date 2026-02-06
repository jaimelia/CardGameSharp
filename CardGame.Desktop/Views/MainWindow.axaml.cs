using Avalonia.Controls;
using CardGame.Desktop.ViewModels;

namespace CardGame.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}

