using Avalonia.Controls;
using ConfuseFinder.ViewModels;
using Huskui.Avalonia.Controls;

namespace ConfuseFinder.Views
{
    public partial class MainWindow : AppWindow
    {
        public MainWindow(MainWindowViewModel mainWindowViewModel)
        {
            InitializeComponent();
            DataContext = mainWindowViewModel;
        }
    }
}