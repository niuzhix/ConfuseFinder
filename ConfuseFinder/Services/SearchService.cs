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
        SearchPattern pattern,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(pattern.Root) || string.IsNullOrWhiteSpace(pattern.Pattern))
            yield break;

        byte[] patternBytes = Encoding.UTF8.GetBytes(pattern.Sensitive ? pattern.Pattern : pattern.Pattern.ToLower());

        var channel = Channel.CreateUnbounded<SearchResult>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        var producer = Task.Run(async () =>
        {
            try
            {
                var options = new EnumerationOptions
                {
                    RecurseSubdirectories = true,
                    IgnoreInaccessible = true
                };

                var files = Directory.EnumerateFiles(pattern.Root, FilePattern, options);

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
                            byte[] lower = (byte[])buf.Clone();

                            if (!pattern.Sensitive)
                            {
                                ToLowerAscii(lower);
                            }

                            if (!HasMatch(lower, patternBytes, token))
                                return;

                            string content = Encoding.UTF8.GetString(buf);

                            await channel.Writer.WriteAsync(
                                new SearchResult(file, content), token)
                                .ConfigureAwait(false);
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
    private static bool HasMatch(byte[] buf, byte[] pattern, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        ReadOnlySpan<byte> span = buf;
        return span.IndexOf(pattern) >= 0;
    }

    private static void ToLowerAscii(byte[] buf)
    {
        for (int i = 0; i < buf.Length; i++)
        {
            byte b = buf[i];
            if (b >= (byte)'A' && b <= (byte)'Z')
                buf[i] = (byte)(b + 32);
        }
    }
}