using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConfuseFinder.Abstractions;
using ConfuseFinder.Models;
using System.Collections.ObjectModel;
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

        [ObservableProperty]
        private SearchResult? _selectedItem;

        private CancellationTokenSource cancellationToken;

        public ObservableCollection<SearchResult> Results { get; } = new();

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
            Results.Clear();
            cancellationToken = new CancellationTokenSource();
            
            try
            {
                await foreach (var filehit in _searchService.SearchPatternAsync(FolderPath, SearchText, cancellationToken.Token))
                {
                    Results.Add(filehit);
                }
            }
            catch
            {
                Console += "error";
            }
        }

        [RelayCommand]
        private async Task Cancel()
        {
            cancellationToken.Cancel();
        }
    }
}
