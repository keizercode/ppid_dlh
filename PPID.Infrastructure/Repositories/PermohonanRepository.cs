using Microsoft.EntityFrameworkCore;
using PPID.Core.Enums;
using PPID.Core.Interfaces;
using PPID.Core.Models;
using PPID.Infrastructure.Data;

namespace PPID.Infrastructure.Repositories;

public class PermohonanRepository : BaseRepository<Permohonan>, IPermohonanRepository
{
    public PermohonanRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Permohonan?> GetByNomorAsync(string nomorPermohonan)
        => await _dbSet
            .Include(x => x.Pemohon)
            .Include(x => x.Petugas)
            .FirstOrDefaultAsync(x => x.NomorPermohonan == nomorPermohonan);

    public async Task<Permohonan?> GetWithDetailsAsync(int id)
        => await _dbSet
            .Include(x => x.Pemohon)
            .Include(x => x.Petugas)
            .Include(x => x.RiwayatStatus.OrderByDescending(r => r.TanggalUpdate))
            .Include(x => x.Dokumen)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IEnumerable<Permohonan>> GetByStatusAsync(StatusPermohonan status)
        => await _dbSet
            .Include(x => x.Pemohon)
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.TanggalPermohonan)
            .ToListAsync();

    public async Task<IEnumerable<Permohonan>> GetByPemohonAsync(int pemohonId)
        => await _dbSet
            .Where(x => x.PemohonId == pemohonId)
            .OrderByDescending(x => x.TanggalPermohonan)
            .ToListAsync();

    public async Task<IEnumerable<Permohonan>> GetByPetugasAsync(string petugasId)
        => await _dbSet
            .Include(x => x.Pemohon)
            .Where(x => x.PetugasId == petugasId)
            .OrderByDescending(x => x.TanggalPermohonan)
            .ToListAsync();

    public async Task<IEnumerable<Permohonan>> GetOverdueAsync()
        => await _dbSet
            .Include(x => x.Pemohon)
            .Where(x => x.TanggalJatuhTempo < DateTime.UtcNow
                     && x.Status != StatusPermohonan.Selesai
                     && x.Status != StatusPermohonan.Ditolak)
            .OrderBy(x => x.TanggalJatuhTempo)
            .ToListAsync();

    public async Task<string> GenerateNomorPermohonanAsync()
    {
        var tahun = DateTime.Now.Year;
        var bulan = DateTime.Now.Month;

        var count = await _dbSet
            .Where(x => x.CreatedAt.Year == tahun && x.CreatedAt.Month == bulan)
            .CountAsync();

        return $"PPID-JKT-{tahun}{bulan:D2}-{(count + 1):D4}";
    }

    public async Task<Dictionary<StatusPermohonan, int>> GetStatistikStatusAsync()
    {
        return await _dbSet
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);
    }

    public async Task<IEnumerable<Permohonan>> GetFilteredAsync(
        StatusPermohonan? status, DateTime? dari, DateTime? sampai,
        string? keyword, int page, int pageSize)
    {
        var query = _dbSet
            .Include(x => x.Pemohon)
            .Include(x => x.Petugas)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        if (dari.HasValue)
            query = query.Where(x => x.TanggalPermohonan >= dari.Value);

        if (sampai.HasValue)
            query = query.Where(x => x.TanggalPermohonan <= sampai.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x =>
                x.NomorPermohonan.Contains(keyword) ||
                x.Pemohon.Nama.Contains(keyword) ||
                x.InformasiYangDiminta.Contains(keyword));

        return await query
            .OrderByDescending(x => x.TanggalPermohonan)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalFilteredAsync(
        StatusPermohonan? status, DateTime? dari, DateTime? sampai, string? keyword)
    {
        var query = _dbSet.AsQueryable();

        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        if (dari.HasValue) query = query.Where(x => x.TanggalPermohonan >= dari.Value);
        if (sampai.HasValue) query = query.Where(x => x.TanggalPermohonan <= sampai.Value);
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x =>
                x.NomorPermohonan.Contains(keyword) ||
                x.Pemohon.Nama.Contains(keyword) ||
                x.InformasiYangDiminta.Contains(keyword));

        return await query.CountAsync();
    }
}
