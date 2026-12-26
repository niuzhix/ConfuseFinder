using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConfuseFinder.Abstractions;
using System.Threading.Tasks;

namespace ConfuseFinder.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        IFolderPickerService _folderPickerService;

        [ObservableProperty]
        private string? _folderPath;

        public MainWindowViewModel(IFolderPickerService folderPickerService)
        {
            _folderPickerService = folderPickerService;
        }

        public MainWindowViewModel() { }

        [RelayCommand]
        private async Task SelectFolder()
        {
            FolderPath = await _folderPickerService.PickFolderAsync();
        }
    }
}
