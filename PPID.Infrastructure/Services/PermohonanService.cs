using PPID.Core.Enums;
using PPID.Core.Interfaces;
using PPID.Core.Models;
using PPID.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PPID.Infrastructure.Services;

public class PermohonanService : IPermohonanService
{
    private readonly IPermohonanRepository _repo;
    private readonly ApplicationDbContext _context;

    // SLA: 10 hari kerja untuk merespons permohonan (UU KIP)
    private const int SLA_HARI_KERJA = 10;

    public PermohonanService(IPermohonanRepository repo, ApplicationDbContext context)
    {
        _repo = repo;
        _context = context;
    }

    public async Task<Permohonan> BuatPermohonanAsync(Permohonan permohonan, string userId)
    {
        permohonan.NomorPermohonan = await _repo.GenerateNomorPermohonanAsync();
        permohonan.TanggalPermohonan = DateTime.UtcNow;
        permohonan.Status = StatusPermohonan.Diterima;
        permohonan.TanggalJatuhTempo = HitungJatuhTempo(DateTime.Now, SLA_HARI_KERJA);
        permohonan.CreatedBy = userId;

        var result = await _repo.AddAsync(permohonan);

        // Catat riwayat awal
        await _context.RiwayatStatus.AddAsync(new RiwayatStatus
        {
            PermohonanId = result.Id,
            StatusSebelumnya = StatusPermohonan.Diterima,
            StatusBaru = StatusPermohonan.Diterima,
            Keterangan = "Permohonan berhasil diterima oleh sistem",
            TanggalUpdate = DateTime.UtcNow,
            UpdatedByUserId = userId,
            UpdatedByNama = "Sistem",
            CreatedBy = userId
        });

        await _context.SaveChangesAsync();
        return result;
    }

    public async Task UpdateStatusAsync(
        int permohonanId, StatusPermohonan statusBaru,
        string keterangan, string updatedByUserId, string updatedByNama)
    {
        var permohonan = await _repo.GetByIdAsync(permohonanId)
            ?? throw new KeyNotFoundException($"Permohonan ID {permohonanId} tidak ditemukan");

        var statusSebelumnya = permohonan.Status;
        permohonan.Status = statusBaru;
        permohonan.UpdatedBy = updatedByUserId;

        if (statusBaru == StatusPermohonan.Selesai)
            permohonan.TanggalSelesai = DateTime.UtcNow;

        await _repo.UpdateAsync(permohonan);

        // Catat riwayat
        await _context.RiwayatStatus.AddAsync(new RiwayatStatus
        {
            PermohonanId = permohonanId,
            StatusSebelumnya = statusSebelumnya,
            StatusBaru = statusBaru,
            Keterangan = keterangan,
            TanggalUpdate = DateTime.UtcNow,
            UpdatedByUserId = updatedByUserId,
            UpdatedByNama = updatedByNama,
            CreatedBy = updatedByUserId
        });

        await _context.SaveChangesAsync();
    }

    public async Task AssignPetugasAsync(
        int permohonanId, string petugasId,
        string updatedByUserId, string updatedByNama)
    {
        var permohonan = await _repo.GetByIdAsync(permohonanId)
            ?? throw new KeyNotFoundException($"Permohonan ID {permohonanId} tidak ditemukan");

        permohonan.PetugasId = petugasId;

        if (permohonan.Status == StatusPermohonan.Diterima)
            permohonan.Status = StatusPermohonan.DiProses;

        await _repo.UpdateAsync(permohonan);
        await _context.SaveChangesAsync();
    }

    public async Task<DashboardStatistik> GetDashboardStatistikAsync()
    {
        var statistik = await _repo.GetStatistikStatusAsync();
        var overdue = await _repo.GetOverdueAsync();

        var bulanIni = DateTime.Now;
        var statistikBulanan = await _context.Permohonan
            .Where(x => x.CreatedAt.Year == bulanIni.Year)
            .GroupBy(x => x.CreatedAt.Month)
            .Select(g => new { Bulan = g.Key, Jumlah = g.Count() })
            .ToListAsync();

        var namaBulan = new[] { "", "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Ags", "Sep", "Okt", "Nov", "Des" };

        return new DashboardStatistik
        {
            TotalPermohonan = statistik.Values.Sum(),
            Diterima = statistik.GetValueOrDefault(StatusPermohonan.Diterima),
            DiProses = statistik.GetValueOrDefault(StatusPermohonan.DiProses),
            Selesai = statistik.GetValueOrDefault(StatusPermohonan.Selesai),
            Ditolak = statistik.GetValueOrDefault(StatusPermohonan.Ditolak),
            Overdue = overdue.Count(),
            StatistikBulanan = statistikBulanan.Select(x => new StatistikBulanan
            {
                Bulan = x.Bulan,
                Tahun = bulanIni.Year,
                NamaBulan = namaBulan[x.Bulan],
                Jumlah = x.Jumlah
            }).ToList()
        };
    }

    private static DateTime HitungJatuhTempo(DateTime mulai, int hariKerja)
    {
        int count = 0;
        var current = mulai;
        while (count < hariKerja)
        {
            current = current.AddDays(1);
            if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                count++;
        }
        return current;
    }
}
