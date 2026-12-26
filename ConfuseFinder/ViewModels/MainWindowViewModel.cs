using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConfuseFinder.Abstractions;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ConfuseFinder.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        IFolderPickerService _folderPickerService;
        ISearchService _searchService;

        [ObservableProperty]
        private string? _folderPath;

        [ObservableProperty]
        private string? _searchText;

        [ObservableProperty]
        private string? console;

        public MainWindowViewModel(IFolderPickerService folderPickerService, ISearchService searchService)
        {
            _folderPickerService = folderPickerService;
            _searchService = searchService;
        }

        public MainWindowViewModel() { }

        [RelayCommand]
        private async Task SelectFolder()
        {
            FolderPath = await _folderPickerService.PickFolderAsync();
        }

        [RelayCommand]
        private async Task Search()
        {
            var cts = new CancellationTokenSource();
            
            try
            {
                await foreach (var filehit in _searchService.SearchPatternAsync(FolderPath, SearchText, cts.Token))
                {
                    Console += $"{filehit.FilePath}:{filehit.LineNumber}: {filehit.LineContent}\n";
                }
            }
            catch
            {
                Console += "error";
            }
        }
    }
}
