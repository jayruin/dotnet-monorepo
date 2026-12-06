using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FileStorage.Filesystem;

internal sealed class FilesystemFile : IFile
{
    private readonly FilesystemFileStorage _fileStorage;
    private readonly SyncToAsyncFileAdapter _asyncAdapter;

    public IFileStorage FileStorage => _fileStorage;

    public string FullPath { get; }

    public ImmutableArray<string> PathParts { get; }

    public FilesystemFile(FilesystemFileStorage fileStorage, string path)
    {
        _fileStorage = fileStorage;
        try
        {
            FullPath = Path.GetFullPath(path);
            PathParts = FilesystemFileStorage.SplitFullPath(FullPath).ToImmutableArray();
        }
        catch (Exception exception)
        {
            throw new FileStorageException(exception);
        }
        _asyncAdapter = new(this);
    }

    public bool Exists() => File.Exists(FullPath);

    public Task<bool> ExistsAsync(CancellationToken cancellationToken = default) => _asyncAdapter.ExistsAsync(cancellationToken);

    public Stream OpenRead() => Open(FileMode.Open, FileAccess.Read, FileShare.Read);

    public Task<Stream> OpenReadAsync(CancellationToken cancellationToken = default) => _asyncAdapter.OpenReadAsync(cancellationToken);

    public Stream OpenWrite()
    {
        Directory.GetParent(FullPath)?.Create();
        return Open(FileMode.Create, FileAccess.Write, FileShare.None);
    }

    public Task<Stream> OpenWriteAsync(CancellationToken cancellationToken = default) => _asyncAdapter.OpenWriteAsync(cancellationToken);

    public void Delete()
    {
        try
        {
            File.Delete(FullPath);
        }
        catch (Exception exception)
        {
            throw new FileStorageException(exception);
        }
    }

    public Task DeleteAsync(CancellationToken cancellationToken = default) => _asyncAdapter.DeleteAsync(cancellationToken);

    public void Move(IEnumerable<string> paths)
    {
        try
        {
            string destinationPath = _fileStorage.JoinPaths(paths);
            Directory.GetParent(destinationPath)?.Create();
            File.Move(FullPath, destinationPath);
        }
        catch (Exception exception)
        {
            throw new FileStorageException(exception);
        }
    }

    public Task MoveAsync(IEnumerable<string> paths, CancellationToken cancellationToken = default) => _asyncAdapter.MoveAsync(paths, cancellationToken);

    private FileStream Open(FileMode mode, FileAccess access, FileShare share)
    {
        try
        {
            return new FileStream(FullPath, mode, access, share);
        }
        catch (Exception exception)
        {
            throw new FileStorageException(exception);
        }
    }
}
