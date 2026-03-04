using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPID.Core.Interfaces;
using PPID.Web.ViewModels;

namespace PPID.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IPermohonanService _service;
    private readonly IPermohonanRepository _repo;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IPermohonanService service,
        IPermohonanRepository repo,
        ILogger<HomeController> logger)
    {
        _service = service;
        _repo = repo;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var statistik = await _service.GetDashboardStatistikAsync();
        var permohonanTerbaru = await _repo.GetFilteredAsync(null, null, null, null, 1, 5);
        var overdue = await _repo.GetOverdueAsync();

        var vm = new DashboardViewModel
        {
            TotalPermohonan = statistik.TotalPermohonan,
            Diterima = statistik.Diterima,
            DiProses = statistik.DiProses,
            Selesai = statistik.Selesai,
            Ditolak = statistik.Ditolak,
            Overdue = statistik.Overdue,
            PermohonanTerbaru = permohonanTerbaru.ToList(),
            PermohonanOverdue = overdue.ToList(),
            StatistikBulanan = statistik.StatistikBulanan
        };

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
