using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PPID.Core.Interfaces;
using PPID.Core.Models;
using PPID.Web.ViewModels;
using PPID.Web.Helpers;

namespace PPID.Web.Controllers;

[Authorize]
public class PermohonanController : Controller
{
    private readonly IPermohonanService _service;
    private readonly IPermohonanRepository _repo;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    private readonly ILogger<PermohonanController> _logger;

    public PermohonanController(
        IPermohonanService service,
        IPermohonanRepository repo,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env,
        IConfiguration config,
        ILogger<PermohonanController> logger)
    {
        _service = service;
        _repo = repo;
        _userManager = userManager;
        _env = env;
        _config = config;
        _logger = logger;
    }

    // GET: /Permohonan
    public async Task<IActionResult> Index(PermohonanFilterViewModel filter, int page = 1)
    {
        const int pageSize = 10;

        var data = await _repo.GetFilteredAsync(
            filter.Status, filter.DariTanggal, filter.SampaiTanggal, filter.Keyword, page, pageSize);

        var total = await _repo.GetTotalFilteredAsync(
            filter.Status, filter.DariTanggal, filter.SampaiTanggal, filter.Keyword);

        var vm = new PermohonanIndexViewModel
        {
            Data = data,
            Filter = filter,
            TotalData = total,
            Page = page,
            PageSize = pageSize
        };

        return View(vm);
    }

    // GET: /Permohonan/Detail/5
    public async Task<IActionResult> Detail(int id)
    {
        var permohonan = await _repo.GetWithDetailsAsync(id);
        if (permohonan is null) return NotFound();

        var petugas = await _userManager.GetUsersInRoleAsync("Operator");

        var vm = new DetailPermohonanViewModel
        {
            Permohonan = permohonan,
            UpdateStatusForm = new UpdateStatusViewModel { PermohonanId = id },
            DaftarPetugas = petugas.ToList()
        };

        return View(vm);
    }

    // GET: /Permohonan/Buat
    [Authorize(Roles = "SuperAdmin,AdminPPID,Operator")]
    public IActionResult Buat() => View(new BuatPermohonanViewModel());

    // POST: /Permohonan/Buat
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin,AdminPPID,Operator")]
    public async Task<IActionResult> Buat(BuatPermohonanViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null) return Unauthorized();

        // Upload dokumen
        var uploadPath = Path.Combine(_env.WebRootPath, _config["AppSettings:UploadPath"] ?? "uploads/dokumen");
        Directory.CreateDirectory(uploadPath);

        var dokumen = new List<DokumenPermohonan>();

        if (model.FileKTP is not null)
        {
            var file = await FileUploadHelper.SaveFileAsync(model.FileKTP, uploadPath, "KTP");
            if (file is not null) dokumen.Add(file);
        }

        if (model.SuratPermohonan is not null)
        {
            var file = await FileUploadHelper.SaveFileAsync(model.SuratPermohonan, uploadPath, "Surat_Permohonan");
            if (file is not null) dokumen.Add(file);
        }

        // Build domain entities
        var pemohon = new Pemohon
        {
            Nama = model.Nama,
            NIK = model.NIK,
            Email = model.Email,
            NoTelepon = model.NoTelepon,
            Alamat = model.Alamat,
            Pekerjaan = model.Pekerjaan,
            NamaOrganisasi = model.NamaOrganisasi,
            JenisPemohon = model.JenisPemohon,
            CreatedBy = currentUser.Id
        };

        var permohonan = new Permohonan
        {
            Pemohon = pemohon,
            InformasiYangDiminta = model.InformasiYangDiminta,
            TujuanPenggunaan = model.TujuanPenggunaan,
            JenisInformasi = model.JenisInformasi,
            MetodePengambilan = model.MetodePengambilan,
            FormatInformasi = model.FormatInformasi,
            Dokumen = dokumen,
            CreatedBy = currentUser.Id
        };

        var result = await _service.BuatPermohonanAsync(permohonan, currentUser.Id);

        _logger.LogInformation("Permohonan {Nomor} berhasil dibuat oleh {User}",
            result.NomorPermohonan, currentUser.Email);

        TempData["Success"] = $"Permohonan berhasil dibuat dengan nomor: {result.NomorPermohonan}";
        return RedirectToAction(nameof(Detail), new { id = result.Id });
    }

    // POST: /Permohonan/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin,AdminPPID,Operator,Verifikator")]
    public async Task<IActionResult> UpdateStatus(UpdateStatusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Data tidak valid.";
            return RedirectToAction(nameof(Detail), new { id = model.PermohonanId });
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null) return Unauthorized();

        await _service.UpdateStatusAsync(
            model.PermohonanId, model.StatusBaru,
            model.Keterangan, currentUser.Id, currentUser.NamaLengkap);

        TempData["Success"] = "Status permohonan berhasil diperbarui.";
        return RedirectToAction(nameof(Detail), new { id = model.PermohonanId });
    }

    // POST: /Permohonan/AssignPetugas
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin,AdminPPID")]
    public async Task<IActionResult> AssignPetugas(int permohonanId, string petugasId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is null) return Unauthorized();

        await _service.AssignPetugasAsync(permohonanId, petugasId, currentUser.Id, currentUser.NamaLengkap);

        TempData["Success"] = "Petugas berhasil di-assign.";
        return RedirectToAction(nameof(Detail), new { id = permohonanId });
    }

    // GET: /Permohonan/Cek?nomor=PPID-JKT-...  (public tracking)
    [AllowAnonymous]
    public async Task<IActionResult> Cek(string? nomor)
    {
        if (string.IsNullOrWhiteSpace(nomor))
            return View((Permohonan?)null);

        var permohonan = await _repo.GetByNomorAsync(nomor.Trim().ToUpper());
        return View(permohonan);
    }
}
