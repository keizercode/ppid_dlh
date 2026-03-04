using PPID.Core.Enums;

namespace PPID.Core.Models;

public class Permohonan : BaseEntity
{
    public string NomorPermohonan { get; set; } = string.Empty;  // Format: PPID-JKT-2024-0001
    public int PemohonId { get; set; }
    public string InformasiYangDiminta { get; set; } = string.Empty;
    public string TujuanPenggunaan { get; set; } = string.Empty;
    public JenisInformasi JenisInformasi { get; set; }
    public MetodePengambilan MetodePengambilan { get; set; }
    public FormatInformasi FormatInformasi { get; set; }
    public StatusPermohonan Status { get; set; } = StatusPermohonan.Diterima;
    public DateTime TanggalPermohonan { get; set; } = DateTime.UtcNow;
    public DateTime? TanggalSelesai { get; set; }
    public DateTime? TanggalJatuhTempo { get; set; }  // SLA 10 hari kerja
    public string? CatatanAdmin { get; set; }
    public string? AlasanPenolakan { get; set; }
    public string? PetugasId { get; set; }  // FK to ApplicationUser

    // Navigation
    public Pemohon Pemohon { get; set; } = null!;
    public ApplicationUser? Petugas { get; set; }
    public ICollection<RiwayatStatus> RiwayatStatus { get; set; } = new List<RiwayatStatus>();
    public ICollection<DokumenPermohonan> Dokumen { get; set; } = new List<DokumenPermohonan>();
}
