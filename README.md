# PPID Jakarta - Sistem Informasi Permohonan PPID

Sistem Informasi untuk pengelolaan permohonan informasi publik berbasis **UU KIP No. 14 Tahun 2008**, dibangun menggunakan **ASP.NET Core 8 MVC** dan **PostgreSQL**.

---

## 🏗️ Arsitektur Project

```
PPID.Jakarta/
├── PPID.Core/                  # Domain Layer (no dependencies)
│   ├── Models/                 # Domain entities
│   │   ├── BaseEntity.cs
│   │   ├── ApplicationUser.cs
│   │   ├── Pemohon.cs
│   │   ├── Permohonan.cs
│   │   ├── RiwayatStatus.cs
│   │   └── DokumenPermohonan.cs
│   ├── Interfaces/             # Contracts (repository & service)
│   │   ├── IRepository.cs
│   │   ├── IPermohonanRepository.cs
│   │   └── IPermohonanService.cs
│   └── Enums/
│       └── StatusPermohonan.cs
│
├── PPID.Infrastructure/        # Data Access Layer
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── DbSeeder.cs         # Seed roles & default admin
│   ├── Repositories/
│   │   ├── BaseRepository.cs
│   │   └── PermohonanRepository.cs
│   └── Services/
│       └── PermohonanService.cs
│
└── PPID.Web/                   # Presentation Layer (ASP.NET Core MVC)
    ├── Controllers/
    │   ├── HomeController.cs       # Dashboard
    │   ├── AccountController.cs    # Login / Logout / ChangePassword
    │   └── PermohonanController.cs # CRUD + Update Status + Assign
    ├── Views/
    │   ├── Home/Index.cshtml       # Dashboard dengan statistik
    │   ├── Permohonan/
    │   │   ├── Index.cshtml        # List + Filter + Pagination
    │   │   ├── Detail.cshtml       # Detail + Tracking Timeline
    │   │   ├── Buat.cshtml         # Form permohonan baru
    │   │   └── Cek.cshtml          # Public tracking (tanpa login)
    │   ├── Account/Login.cshtml
    │   └── Shared/
    │       ├── _Layout.cshtml
    │       └── _StatusBadge.cshtml
    ├── ViewModels/
    ├── Helpers/
    │   └── FileUploadHelper.cs
    ├── wwwroot/css/ppid.css
    └── Program.cs
```

---

## ⚡ Quick Start

### 1. Prasyarat
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 14+
- (Opsional) Visual Studio 2022 / JetBrains Rider

### 2. Setup Database
```sql
CREATE DATABASE ppid_jakarta;
```

### 3. Konfigurasi Connection String
Edit `PPID.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ppid_jakarta;Username=postgres;Password=YourPassword;"
  }
}
```

### 4. Jalankan Migration
```bash
cd PPID.Jakarta

# Install EF Core CLI jika belum ada
dotnet tool install --global dotnet-ef

# Buat migration awal
dotnet ef migrations add InitialCreate --project PPID.Infrastructure --startup-project PPID.Web

# Terapkan migration & seed data
dotnet ef database update --project PPID.Infrastructure --startup-project PPID.Web
```

### 5. Install Frontend Assets
Template menggunakan Sneat Admin Template (Bootstrap 5). Download dan letakkan di `PPID.Web/wwwroot/vendor/`:
- `vendor/css/core.css`
- `vendor/css/theme-default.css`
- `vendor/js/bootstrap.js`
- `vendor/libs/jquery/jquery.js`
- `vendor/libs/sweetalert2/`
- `vendor/fonts/tabler-icons.css`

### 6. Jalankan Aplikasi
```bash
dotnet run --project PPID.Web
```

### 7. Login Default
| Email | Password | Role |
|-------|----------|------|
| `superadmin@ppid.jakarta.go.id` | `Admin@PPID2024!` | SuperAdmin |

> ⚠️ **Wajib ganti password setelah login pertama!**

---

## 👥 Role & Hak Akses

| Role | Dashboard | Lihat | Buat | Update Status | Assign Petugas | Kelola User |
|------|-----------|-------|------|---------------|----------------|-------------|
| SuperAdmin | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| AdminPPID | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| Operator | ✅ | ✅ | ✅ | ✅ | ❌ | ❌ |
| Verifikator | ✅ | ✅ | ❌ | ✅ | ❌ | ❌ |

---

## 🔄 Alur Status Permohonan

```
Diterima → Di Proses → Menunggu Dokumen → Selesai
                  ↓
               Ditolak
                  ↓
               Banding → Di Proses (ulang)
```

**SLA:** 10 hari kerja (sesuai UU KIP), dihitung otomatis saat permohonan dibuat.

---

## 📁 Nomor Permohonan

Format otomatis: `PPID-JKT-YYYYMM-XXXX`

Contoh: `PPID-JKT-202501-0042`

---

## 🔧 Pengembangan Selanjutnya (Backlog)

- [ ] Manajemen Pengguna (CRUD user + assign role)
- [ ] Notifikasi Email (update status → email pemohon)
- [ ] Export laporan ke Excel / PDF
- [ ] API publik untuk integrasi PPID online
- [ ] Halaman portal publik (pengajuan mandiri oleh masyarakat)
- [ ] Dashboard statistik dengan Chart.js
- [ ] Background job untuk reminder SLA (Hangfire / Quartz)
- [ ] Audit log lengkap

---

## 🛡️ Security Checklist

- [x] Anti-Forgery Token pada semua form POST
- [x] Cookie HttpOnly + SameSite=Strict
- [x] Account lockout setelah 5x gagal login (15 menit)
- [x] Password policy: min 8 karakter, uppercase, angka, simbol
- [x] Soft delete (data tidak benar-benar dihapus)
- [x] Global query filter IsDeleted
- [x] File upload validation (ekstensi + ukuran)
- [ ] Rate limiting (tambahkan di production)
- [ ] HTTPS enforced

---

## 📞 Kontak

Sistem dikembangkan untuk kebutuhan **PPID Pemerintah Provinsi DKI Jakarta**.
