using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ConfuseFinder.Abstractions;

namespace ConfuseFinder.Services
{
    public class FolderPickerService(Func<TopLevel?> topLevelAccessor) : IFolderPickerService
    {
        private readonly Func<TopLevel?> _topLevelAccessor = topLevelAccessor;

        public async Task<string?> PickFolderAsync()
        {
            var topLevel = _topLevelAccessor();
            if (topLevel?.StorageProvider is not { CanPickFolder: true } storageProvider)
                return null;

            var folders = await storageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "请选择文件夹",
                AllowMultiple = false
            });

            if (folders.Count == 0) return null;

            var folder = folders[0];
            return folder.Path.IsAbsoluteUri ? folder.Path.LocalPath : folder.Path.ToString();
        }
    }
}