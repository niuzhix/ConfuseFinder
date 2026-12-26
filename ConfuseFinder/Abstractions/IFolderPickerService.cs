using System.Threading.Tasks;

namespace ConfuseFinder.Abstractions;

public interface IFolderPickerService
{
    Task<string?> PickFolderAsync();
}