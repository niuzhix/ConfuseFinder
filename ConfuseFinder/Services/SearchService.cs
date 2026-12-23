using ConfuseFinder.Abstractions;
using ConfuseFinder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ConfuseFinder.Services;

public sealed class SearchService : ISearchService
{
    private const string FilePattern = "*.cpp";
    private const int MaxParallel = 4;   // 限制进程数

    public async IAsyncEnumerable<SearchResult> SearchPatternAsync(
        string root,
        string pattern,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(pattern))
            yield break;

        byte[] patternBytes = Encoding.UTF8.GetBytes(pattern);

        var channel = Channel.CreateUnbounded<SearchResult>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        // 异步搜索
        var producer = Task.Run(async () =>
        {
            try
            {
                var options = new EnumerationOptions
                {
                    RecurseSubdirectories = true,
                    IgnoreInaccessible = true
                };

                var files = Directory.EnumerateFiles(root, FilePattern, options);

                await Parallel.ForEachAsync(files,
                    new ParallelOptions
                    {
                        CancellationToken = ct,
                        MaxDegreeOfParallelism = MaxParallel
                    },
                    async (file, token) =>
                    {
                        try
                        {
                            byte[] buf = await File.ReadAllBytesAsync(file, token)
                                                   .ConfigureAwait(false);
                            var hits = ScanMatches(file, buf, patternBytes, token);

                            // 异步写
                            foreach (var hit in hits)
                            {
                                await channel.Writer.WriteAsync(hit, token)
                                             .ConfigureAwait(false);
                            }
                        }
                        catch (OperationCanceledException) { throw; }
                        catch { /* 跳过被占用/无权限文件 */ }
                    });
            }
            finally
            {
                channel.Writer.TryComplete();
            }
        }, ct);

        try
        {
            await foreach (var r in channel.Reader.ReadAllAsync(ct).ConfigureAwait(false))
                yield return r;
        }
        finally
        {
            await producer.ConfigureAwait(false);
        }
    }

    // 同步搜索
    private static List<SearchResult> ScanMatches(
        string file, byte[] buf, byte[] pattern, CancellationToken ct)
    {
        var hits = new List<SearchResult>();
        ReadOnlySpan<byte> span = buf;
        int lineStart = 0;
        int lineNumber = 0;

        while (lineStart < span.Length)
        {
            ct.ThrowIfCancellationRequested();

            int relEnd = span[lineStart..].IndexOf((byte)'\n');
            ReadOnlySpan<byte> line = relEnd < 0
                ? span[lineStart..]
                : span.Slice(lineStart, relEnd);

            lineNumber++;

            // SIMD 查找
            if (line.IndexOf(pattern) >= 0)
            {
                ReadOnlySpan<byte> trimmed = line;
                if (!trimmed.IsEmpty && trimmed[^1] == (byte)'\r')
                    trimmed = trimmed[..^1];

                hits.Add(new SearchResult(
                    file, lineNumber, Encoding.UTF8.GetString(trimmed).Trim()));
            }

            if (relEnd < 0) break;
            lineStart += relEnd + 1;
        }

        return hits;
    }
}