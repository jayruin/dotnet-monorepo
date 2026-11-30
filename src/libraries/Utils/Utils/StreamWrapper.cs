using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Utils;

internal abstract class StreamWrapper : Stream
{
    protected abstract Stream InnerStream { get; }

    public override bool CanRead => InnerStream.CanRead;
    public override bool CanSeek => InnerStream.CanSeek;
    public override bool CanTimeout => InnerStream.CanTimeout;
    public override bool CanWrite => InnerStream.CanWrite;
    public override long Length => InnerStream.Length;
    public override long Position { get => InnerStream.Position; set => InnerStream.Position = value; }
    public override int ReadTimeout { get => InnerStream.ReadTimeout; set => InnerStream.ReadTimeout = value; }
    public override int WriteTimeout { get => InnerStream.WriteTimeout; set => InnerStream.WriteTimeout = value; }

    public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state) => InnerStream.BeginRead(buffer, offset, count, callback, state);

    public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state) => InnerStream.BeginWrite(buffer, offset, count, callback, state);

    public sealed override void Close()
    {
        InnerStream.Close();
        base.Close();
    }

    public override void CopyTo(Stream destination, int bufferSize) => InnerStream.CopyTo(destination, bufferSize);

    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) => InnerStream.CopyToAsync(destination, bufferSize, cancellationToken);

    public async sealed override ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        Dispose(false);
        GC.SuppressFinalize(this);
    }

    public override int EndRead(IAsyncResult asyncResult) => InnerStream.EndRead(asyncResult);

    public override void EndWrite(IAsyncResult asyncResult) => InnerStream.EndWrite(asyncResult);

    public override void Flush() => InnerStream.Flush();

    public override Task FlushAsync(CancellationToken cancellationToken) => InnerStream.FlushAsync(cancellationToken);

    public override int Read(byte[] buffer, int offset, int count) => InnerStream.Read(buffer, offset, count);

    public override int Read(Span<byte> buffer) => InnerStream.Read(buffer);

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => InnerStream.ReadAsync(buffer, offset, count, cancellationToken);

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => InnerStream.ReadAsync(buffer, cancellationToken);

    public override int ReadByte() => InnerStream.ReadByte();

    public override long Seek(long offset, SeekOrigin origin) => InnerStream.Seek(offset, origin);

    public override void SetLength(long value) => InnerStream.SetLength(value);

    public override void Write(byte[] buffer, int offset, int count) => InnerStream.Write(buffer, offset, count);

    public override void Write(ReadOnlySpan<byte> buffer) => InnerStream.Write(buffer);

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => InnerStream.WriteAsync(buffer, offset, count, cancellationToken);

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) => InnerStream.WriteAsync(buffer, cancellationToken);

    public override void WriteByte(byte value) => InnerStream.WriteByte(value);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            InnerStream.Dispose();
        }
        base.Dispose(disposing);
    }

    protected virtual ValueTask DisposeAsyncCore() => InnerStream.DisposeAsync();
}
