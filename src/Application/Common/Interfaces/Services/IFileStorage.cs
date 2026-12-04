namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task SaveAsync(string filePath, Stream content, CancellationToken cancellationToken = default);
}