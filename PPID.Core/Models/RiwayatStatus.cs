using PPID.Core.Enums;

namespace PPID.Core.Models;

public class RiwayatStatus : BaseEntity
{
    public int PermohonanId { get; set; }
    public StatusPermohonan StatusSebelumnya { get; set; }
    public StatusPermohonan StatusBaru { get; set; }
    public string Keterangan { get; set; } = string.Empty;
    public DateTime TanggalUpdate { get; set; } = DateTime.UtcNow;
    public string UpdatedByUserId { get; set; } = string.Empty;
    public string UpdatedByNama { get; set; } = string.Empty;

    // Navigation
    public Permohonan Permohonan { get; set; } = null!;
}
