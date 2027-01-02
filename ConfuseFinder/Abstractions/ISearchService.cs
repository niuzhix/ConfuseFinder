using ConfuseFinder.Models;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace ConfuseFinder.Abstractions;

public interface ISearchService
{
    IAsyncEnumerable<SearchResult> SearchPatternAsync(SearchPattern pattern, CancellationToken ct = default);
}