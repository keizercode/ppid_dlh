using PPID.Core.Enums;
using PPID.Core.Models;

namespace PPID.Core.Interfaces;

public interface IPermohonanRepository : IRepository<Permohonan>
{
    Task<Permohonan?> GetByNomorAsync(string nomorPermohonan);
    Task<Permohonan?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Permohonan>> GetByStatusAsync(StatusPermohonan status);
    Task<IEnumerable<Permohonan>> GetByPemohonAsync(int pemohonId);
    Task<IEnumerable<Permohonan>> GetByPetugasAsync(string petugasId);
    Task<IEnumerable<Permohonan>> GetOverdueAsync();
    Task<string> GenerateNomorPermohonanAsync();
    Task<Dictionary<StatusPermohonan, int>> GetStatistikStatusAsync();
    Task<IEnumerable<Permohonan>> GetFilteredAsync(
        StatusPermohonan? status,
        DateTime? dari,
        DateTime? sampai,
        string? keyword,
        int page,
        int pageSize);
    Task<int> GetTotalFilteredAsync(StatusPermohonan? status, DateTime? dari, DateTime? sampai, string? keyword);
}
