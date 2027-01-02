namespace ConfuseFinder.Models;

public sealed record SearchPattern
(
    string Root,
    string Pattern,
    bool Sensitive
);