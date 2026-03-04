namespace PPID.Core.Models;

public class DokumenPermohonan : BaseEntity
{
    public int PermohonanId { get; set; }
    public string NamaFile { get; set; } = string.Empty;
    public string NamaFileAsli { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long UkuranFile { get; set; }
    public string PathFile { get; set; } = string.Empty;
    public string JenisDokumen { get; set; } = string.Empty;  // "KTP", "Surat_Permohonan", "Balasan", etc.
    public bool IsFromAdmin { get; set; } = false;  // true jika dokumen dari admin (balasan/response)

    // Navigation
    public Permohonan Permohonan { get; set; } = null!;
}
