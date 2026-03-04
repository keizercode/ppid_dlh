using PPID.Core.Enums;
using PPID.Core.Models;

namespace PPID.Core.Interfaces;

public interface IPermohonanService
{
    Task<Permohonan> BuatPermohonanAsync(Permohonan permohonan, string userId);
    Task UpdateStatusAsync(int permohonanId, StatusPermohonan statusBaru, string keterangan, string updatedByUserId, string updatedByNama);
    Task AssignPetugasAsync(int permohonanId, string petugasId, string updatedByUserId, string updatedByNama);
    Task<DashboardStatistik> GetDashboardStatistikAsync();
}

public class DashboardStatistik
{
    public int TotalPermohonan { get; set; }
    public int Diterima { get; set; }
    public int DiProses { get; set; }
    public int Selesai { get; set; }
    public int Ditolak { get; set; }
    public int Overdue { get; set; }
    public List<StatistikBulanan> StatistikBulanan { get; set; } = new();
}

public class StatistikBulanan
{
    public int Bulan { get; set; }
    public int Tahun { get; set; }
    public string NamaBulan { get; set; } = string.Empty;
    public int Jumlah { get; set; }
}
