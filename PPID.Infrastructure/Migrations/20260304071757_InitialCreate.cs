using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PPID.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ppid");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pemohon",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nama = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NIK = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NoTelepon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Alamat = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Pekerjaan = table.Column<string>(type: "text", nullable: true),
                    NamaOrganisasi = table.Column<string>(type: "text", nullable: true),
                    JenisPemohon = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pemohon", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pengguna",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    NamaLengkap = table.Column<string>(type: "text", nullable: false),
                    NIP = table.Column<string>(type: "text", nullable: true),
                    Jabatan = table.Column<string>(type: "text", nullable: true),
                    Bidang = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pengguna", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "ppid",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_pengguna_UserId",
                        column: x => x.UserId,
                        principalSchema: "ppid",
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "ppid",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_pengguna_UserId",
                        column: x => x.UserId,
                        principalSchema: "ppid",
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "ppid",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "ppid",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_pengguna_UserId",
                        column: x => x.UserId,
                        principalSchema: "ppid",
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "ppid",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_pengguna_UserId",
                        column: x => x.UserId,
                        principalSchema: "ppid",
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "permohonan",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomorPermohonan = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PemohonId = table.Column<int>(type: "integer", nullable: false),
                    InformasiYangDiminta = table.Column<string>(type: "text", nullable: false),
                    TujuanPenggunaan = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    JenisInformasi = table.Column<int>(type: "integer", nullable: false),
                    MetodePengambilan = table.Column<int>(type: "integer", nullable: false),
                    FormatInformasi = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TanggalPermohonan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TanggalSelesai = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TanggalJatuhTempo = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CatatanAdmin = table.Column<string>(type: "text", nullable: true),
                    AlasanPenolakan = table.Column<string>(type: "text", nullable: true),
                    PetugasId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permohonan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_permohonan_pemohon_PemohonId",
                        column: x => x.PemohonId,
                        principalSchema: "ppid",
                        principalTable: "pemohon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_permohonan_pengguna_PetugasId",
                        column: x => x.PetugasId,
                        principalSchema: "ppid",
                        principalTable: "pengguna",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "dokumen_permohonan",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PermohonanId = table.Column<int>(type: "integer", nullable: false),
                    NamaFile = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NamaFileAsli = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UkuranFile = table.Column<long>(type: "bigint", nullable: false),
                    PathFile = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    JenisDokumen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsFromAdmin = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dokumen_permohonan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dokumen_permohonan_permohonan_PermohonanId",
                        column: x => x.PermohonanId,
                        principalSchema: "ppid",
                        principalTable: "permohonan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "riwayat_status",
                schema: "ppid",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PermohonanId = table.Column<int>(type: "integer", nullable: false),
                    StatusSebelumnya = table.Column<int>(type: "integer", nullable: false),
                    StatusBaru = table.Column<int>(type: "integer", nullable: false),
                    Keterangan = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    TanggalUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedByUserId = table.Column<string>(type: "text", nullable: false),
                    UpdatedByNama = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_riwayat_status", x => x.Id);
                    table.ForeignKey(
                        name: "FK_riwayat_status_permohonan_PermohonanId",
                        column: x => x.PermohonanId,
                        principalSchema: "ppid",
                        principalTable: "permohonan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "ppid",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "ppid",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "ppid",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "ppid",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "ppid",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_dokumen_permohonan_PermohonanId",
                schema: "ppid",
                table: "dokumen_permohonan",
                column: "PermohonanId");

            migrationBuilder.CreateIndex(
                name: "IX_pemohon_Email",
                schema: "ppid",
                table: "pemohon",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_pemohon_NIK",
                schema: "ppid",
                table: "pemohon",
                column: "NIK");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "ppid",
                table: "pengguna",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "ppid",
                table: "pengguna",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permohonan_NomorPermohonan",
                schema: "ppid",
                table: "permohonan",
                column: "NomorPermohonan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permohonan_PemohonId",
                schema: "ppid",
                table: "permohonan",
                column: "PemohonId");

            migrationBuilder.CreateIndex(
                name: "IX_permohonan_PetugasId",
                schema: "ppid",
                table: "permohonan",
                column: "PetugasId");

            migrationBuilder.CreateIndex(
                name: "IX_riwayat_status_PermohonanId",
                schema: "ppid",
                table: "riwayat_status",
                column: "PermohonanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "dokumen_permohonan",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "riwayat_status",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "permohonan",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "pemohon",
                schema: "ppid");

            migrationBuilder.DropTable(
                name: "pengguna",
                schema: "ppid");
        }
    }
}
