using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PPID.Core.Models;

namespace PPID.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Pemohon> Pemohon => Set<Pemohon>();
    public DbSet<Permohonan> Permohonan => Set<Permohonan>();
    public DbSet<RiwayatStatus> RiwayatStatus => Set<RiwayatStatus>();
    public DbSet<DokumenPermohonan> DokumenPermohonan => Set<DokumenPermohonan>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables to Indonesian naming
        builder.Entity<ApplicationUser>().ToTable("pengguna");
        builder.HasDefaultSchema("ppid");

        // ── Pemohon ──────────────────────────────────────────────────
        builder.Entity<Pemohon>(e =>
        {
            e.ToTable("pemohon");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nama).IsRequired().HasMaxLength(200);
            e.Property(x => x.NIK).IsRequired().HasMaxLength(16);
            e.Property(x => x.Email).IsRequired().HasMaxLength(100);
            e.Property(x => x.NoTelepon).HasMaxLength(20);
            e.Property(x => x.Alamat).HasMaxLength(500);
            e.HasIndex(x => x.NIK);
            e.HasIndex(x => x.Email);

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // ── Permohonan ───────────────────────────────────────────────
        builder.Entity<Permohonan>(e =>
        {
            e.ToTable("permohonan");
            e.HasKey(x => x.Id);
            e.Property(x => x.NomorPermohonan).IsRequired().HasMaxLength(30);
            e.HasIndex(x => x.NomorPermohonan).IsUnique();
            e.Property(x => x.InformasiYangDiminta).IsRequired();
            e.Property(x => x.TujuanPenggunaan).IsRequired().HasMaxLength(500);

            e.HasOne(x => x.Pemohon)
             .WithMany(x => x.Permohonan)
             .HasForeignKey(x => x.PemohonId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Petugas)
             .WithMany(x => x.PermohonanDiproses)
             .HasForeignKey(x => x.PetugasId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // ── RiwayatStatus ────────────────────────────────────────────
        builder.Entity<RiwayatStatus>(e =>
        {
            e.ToTable("riwayat_status");
            e.HasKey(x => x.Id);
            e.Property(x => x.Keterangan).HasMaxLength(1000);
            e.Property(x => x.UpdatedByNama).HasMaxLength(200);

            e.HasOne(x => x.Permohonan)
             .WithMany(x => x.RiwayatStatus)
             .HasForeignKey(x => x.PermohonanId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // ── DokumenPermohonan ────────────────────────────────────────
        builder.Entity<DokumenPermohonan>(e =>
        {
            e.ToTable("dokumen_permohonan");
            e.HasKey(x => x.Id);
            e.Property(x => x.NamaFile).IsRequired().HasMaxLength(255);
            e.Property(x => x.NamaFileAsli).IsRequired().HasMaxLength(255);
            e.Property(x => x.ContentType).HasMaxLength(100);
            e.Property(x => x.PathFile).IsRequired().HasMaxLength(500);
            e.Property(x => x.JenisDokumen).HasMaxLength(50);

            e.HasOne(x => x.Permohonan)
             .WithMany(x => x.Dokumen)
             .HasForeignKey(x => x.PermohonanId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasQueryFilter(x => !x.IsDeleted);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-set UpdatedAt on modified entities
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is BaseEntity baseEntity)
            {
                if (entry.State == EntityState.Modified)
                    baseEntity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
