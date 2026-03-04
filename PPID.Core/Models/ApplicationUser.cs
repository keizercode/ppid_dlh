using Microsoft.AspNetCore.Identity;

namespace PPID.Core.Models;

public class ApplicationUser : IdentityUser
{
    public string NamaLengkap { get; set; } = string.Empty;
    public string? NIP { get; set; }
    public string? Jabatan { get; set; }
    public string? Bidang { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    // Navigation
    public ICollection<Permohonan> PermohonanDiproses { get; set; } = new List<Permohonan>();
}
