using Gabriels.CRM.Domain.Entities.Files;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IFilesRepository
{
    Task<IReadOnlyList<CrmFile>> GetFilesAsync(int idAppUser, string? tag, CancellationToken ct = default);
    Task<IReadOnlyList<FileTag>> GetFileTagsAsync(int idAppUser, CancellationToken ct = default);
    Task<int> CreateFileAsync(CrmFile file, CancellationToken ct = default);
    Task UpdateFileAsync(CrmFile file, CancellationToken ct = default);
    Task DeleteFileAsync(int idFile, CancellationToken ct = default);
    Task<IReadOnlyList<ProtectedFile>> GetProtectedFilesAsync(int idAppUser, CancellationToken ct = default);
    Task UpdateProtectedFileAsync(int idFile, string? description, bool isVisible, CancellationToken ct = default);
    Task DeleteProtectedFileAsync(int idFile, CancellationToken ct = default);
    Task<FileShareOption?> GetFileShareOptionAsync(int idFile, CancellationToken ct = default);
    Task SetFileShareOptionAsync(int idFile, int shareOption, int[]? idTargets, CancellationToken ct = default);
}
