using System;
using System.IO;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;

namespace Utils;

internal sealed class WriteFunctionReadableStream : StreamWrapper
{
    private readonly Task _writeTask;

    public WriteFunctionReadableStream(Func<Stream, CancellationToken, Task> writeAsync, CancellationToken cancellationToken)
    {
        Pipe pipe = new();
        _writeTask = Task.Run(async () =>
        {
            Stream writeStream = pipe.Writer.AsStream();
            await using (writeStream.ConfigureAwait(false))
            {
                await writeAsync(writeStream, cancellationToken).ConfigureAwait(false);
            }
        }, cancellationToken);
        Stream readStream = pipe.Reader.AsStream();
        InnerStream = readStream;
    }

    protected override Stream InnerStream { get; }

    protected async override ValueTask DisposeAsyncCore()
    {
        await base.DisposeAsyncCore().ConfigureAwait(false);
        await _writeTask.ConfigureAwait(false);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _writeTask.GetAwaiter().GetResult();
        }
    }
}
