using System.ComponentModel.DataAnnotations;
using PPID.Core.Enums;
using PPID.Core.Interfaces;
using PPID.Core.Models;

namespace PPID.Web.ViewModels;

// ── Dashboard ─────────────────────────────────────────────────────────────────
public class DashboardViewModel
{
    public int TotalPermohonan { get; set; }
    public int Diterima { get; set; }
    public int DiProses { get; set; }
    public int Selesai { get; set; }
    public int Ditolak { get; set; }
    public int Overdue { get; set; }
    public List<Permohonan> PermohonanTerbaru { get; set; } = new();
    public List<Permohonan> PermohonanOverdue { get; set; } = new();
    public List<StatistikBulanan> StatistikBulanan { get; set; } = new();
}

// ── Index / List ──────────────────────────────────────────────────────────────
public class PermohonanIndexViewModel
{
    public IEnumerable<Permohonan> Data { get; set; } = new List<Permohonan>();
    public PermohonanFilterViewModel Filter { get; set; } = new();
    public int TotalData { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages => (int)Math.Ceiling((double)TotalData / PageSize);
}

public class PermohonanFilterViewModel
{
    public StatusPermohonan? Status { get; set; }
    public DateTime? DariTanggal { get; set; }
    public DateTime? SampaiTanggal { get; set; }
    public string? Keyword { get; set; }
}

// ── Create ────────────────────────────────────────────────────────────────────
public class BuatPermohonanViewModel
{
    // Data Pemohon
    [Required(ErrorMessage = "Nama wajib diisi")]
    [Display(Name = "Nama Lengkap")]
    public string Nama { get; set; } = string.Empty;

    [Required(ErrorMessage = "NIK wajib diisi")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "NIK harus 16 digit")]
    [Display(Name = "NIK")]
    public string NIK { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "No. Telepon wajib diisi")]
    [Display(Name = "No. Telepon")]
    public string NoTelepon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alamat wajib diisi")]
    [Display(Name = "Alamat")]
    public string Alamat { get; set; } = string.Empty;

    [Display(Name = "Pekerjaan")]
    public string? Pekerjaan { get; set; }

    [Required(ErrorMessage = "Jenis pemohon wajib dipilih")]
    [Display(Name = "Jenis Pemohon")]
    public JenisPemohon JenisPemohon { get; set; }

    [Display(Name = "Nama Organisasi / Badan Hukum")]
    public string? NamaOrganisasi { get; set; }

    // Data Permohonan
    [Required(ErrorMessage = "Informasi yang diminta wajib diisi")]
    [Display(Name = "Informasi yang Diminta")]
    public string InformasiYangDiminta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tujuan penggunaan wajib diisi")]
    [Display(Name = "Tujuan Penggunaan Informasi")]
    public string TujuanPenggunaan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jenis informasi wajib dipilih")]
    [Display(Name = "Jenis Informasi")]
    public JenisInformasi JenisInformasi { get; set; }

    [Required(ErrorMessage = "Metode pengambilan wajib dipilih")]
    [Display(Name = "Metode Pengambilan")]
    public MetodePengambilan MetodePengambilan { get; set; }

    [Required(ErrorMessage = "Format informasi wajib dipilih")]
    [Display(Name = "Format Informasi")]
    public FormatInformasi FormatInformasi { get; set; }

    // Dokumen
    [Display(Name = "KTP / Identitas")]
    public IFormFile? FileKTP { get; set; }

    [Display(Name = "Surat Permohonan")]
    public IFormFile? SuratPermohonan { get; set; }
}

// ── Detail ────────────────────────────────────────────────────────────────────
public class DetailPermohonanViewModel
{
    public Permohonan Permohonan { get; set; } = null!;
    public UpdateStatusViewModel UpdateStatusForm { get; set; } = new();
    public List<ApplicationUser> DaftarPetugas { get; set; } = new();
}

// ── Update Status ─────────────────────────────────────────────────────────────
public class UpdateStatusViewModel
{
    public int PermohonanId { get; set; }

    [Required(ErrorMessage = "Status baru wajib dipilih")]
    [Display(Name = "Status Baru")]
    public StatusPermohonan StatusBaru { get; set; }

    [Required(ErrorMessage = "Keterangan wajib diisi")]
    [Display(Name = "Keterangan")]
    public string Keterangan { get; set; } = string.Empty;
}
