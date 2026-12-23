namespace ConfuseFinder.Models;

public sealed record SearchResult
(
    string FilePath,
    int LineNumber,
    string LineContent
);