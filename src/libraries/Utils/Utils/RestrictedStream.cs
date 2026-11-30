using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Utils;

internal sealed class RestrictedStream : StreamWrapper
{
    private readonly bool _restrictSeek;
    private readonly bool _restrictRead;
    private readonly bool _restrictWrite;

    public RestrictedStream(Stream stream, bool restrictSeek, bool restrictRead, bool restrictWrite)
    {
        InnerStream = stream;
        _restrictSeek = restrictSeek;
        _restrictRead = restrictRead;
        _restrictWrite = restrictWrite;
    }

    protected override Stream InnerStream { get; }

    public override bool CanRead => !_restrictRead && base.CanRead;
    public override bool CanSeek => !_restrictSeek && base.CanSeek;
    public override bool CanWrite => !_restrictWrite && base.CanWrite;
    public override long Position
    {
        get
        {
            ThrowIfNotSeekable();
            return base.Position;
        }

        set
        {
            ThrowIfNotSeekable();
            base.Position = value;
        }
    }
    public override int ReadTimeout
    {
        get
        {
            ThrowIfNotReadable();
            return base.ReadTimeout;
        }

        set
        {
            ThrowIfNotReadable();
            base.ReadTimeout = value;
        }
    }
    public override int WriteTimeout
    {
        get
        {
            ThrowIfNotWritable();
            return base.WriteTimeout;
        }

        set
        {
            ThrowIfNotWritable();
            base.WriteTimeout = value;
        }
    }

    public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        ThrowIfNotReadable();
        return base.BeginRead(buffer, offset, count, callback, state);
    }

    public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
    {
        ThrowIfNotWritable();
        return base.BeginWrite(buffer, offset, count, callback, state);
    }

    public override void CopyTo(Stream destination, int bufferSize)
    {
        ThrowIfNotReadable();
        base.CopyTo(destination, bufferSize);
    }

    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
    {
        ThrowIfNotReadable();
        return base.CopyToAsync(destination, bufferSize, cancellationToken);
    }

    public override int EndRead(IAsyncResult asyncResult)
    {
        ThrowIfNotReadable();
        return base.EndRead(asyncResult);
    }

    public override void EndWrite(IAsyncResult asyncResult)
    {
        ThrowIfNotWritable();
        base.EndWrite(asyncResult);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        ThrowIfNotReadable();
        return base.Read(buffer, offset, count);
    }

    public override int Read(Span<byte> buffer)
    {
        ThrowIfNotReadable();
        return base.Read(buffer);
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        ThrowIfNotReadable();
        return base.ReadAsync(buffer, offset, count, cancellationToken);
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        ThrowIfNotReadable();
        return base.ReadAsync(buffer, cancellationToken);
    }

    public override int ReadByte()
    {
        ThrowIfNotReadable();
        return base.ReadByte();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        ThrowIfNotSeekable();
        return base.Seek(offset, origin);
    }

    public override void SetLength(long value)
    {
        ThrowIfNotSeekable();
        ThrowIfNotWritable();
        base.SetLength(value);
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        ThrowIfNotWritable();
        base.Write(buffer, offset, count);
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        ThrowIfNotWritable();
        base.Write(buffer);
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        ThrowIfNotWritable();
        return base.WriteAsync(buffer, offset, count, cancellationToken);
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        ThrowIfNotWritable();
        return base.WriteAsync(buffer, cancellationToken);
    }

    public override void WriteByte(byte value)
    {
        ThrowIfNotWritable();
        base.WriteByte(value);
    }

    private void ThrowIfNotReadable()
    {
        if (!CanRead)
        {
            throw new NotSupportedException("Stream does not support reading.");
        }
    }

    private void ThrowIfNotSeekable()
    {
        if (!CanSeek)
        {
            throw new NotSupportedException("Stream does not support seeking.");
        }
    }

    private void ThrowIfNotWritable()
    {
        if (!CanWrite)
        {
            throw new NotSupportedException("Stream does not support writing.");
        }
    }
}
