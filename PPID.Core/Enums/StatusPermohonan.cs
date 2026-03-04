namespace PPID.Core.Enums;

public enum StatusPermohonan
{
    Diterima = 1,
    DiProses = 2,
    MenungguDokumen = 3,
    Selesai = 4,
    Ditolak = 5,
    Banding = 6
}

public enum JenisPemohon
{
    Perorangan = 1,
    BadanHukum = 2,
    BadanPublik = 3,
    OrganisasiMasyarakat = 4
}

public enum JenisInformasi
{
    InformasiBerkala = 1,
    InformasiSertaMerta = 2,
    InformasiSetiapSaat = 3,
    InformasiDikecualikan = 4
}

public enum MetodePengambilan
{
    MelihatDitempat = 1,
    MendapatSalinan = 2,
    Email = 3
}

public enum FormatInformasi
{
    Hardcopy = 1,
    Softcopy = 2,
    Keduanya = 3
}
