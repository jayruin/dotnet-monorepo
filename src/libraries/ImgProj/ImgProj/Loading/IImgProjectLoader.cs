using FileStorage;
using System.Threading;
using System.Threading.Tasks;

namespace ImgProj.Loading;

public interface IImgProjectLoader
{
    Task<IImgProject> LoadFromDirectoryAsync(IDirectory projectDirectory, CancellationToken cancellationToken = default);
}
