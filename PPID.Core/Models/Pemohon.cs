using PPID.Core.Enums;

namespace PPID.Core.Models;

public class Pemohon : BaseEntity
{
    public string Nama { get; set; } = string.Empty;
    public string NIK { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
    public string Alamat { get; set; } = string.Empty;
    public string? Pekerjaan { get; set; }
    public string? NamaOrganisasi { get; set; }
    public JenisPemohon JenisPemohon { get; set; }
    public string? UserId { get; set; }

    // Navigation
    public ICollection<Permohonan> Permohonan { get; set; } = new List<Permohonan>();
}
