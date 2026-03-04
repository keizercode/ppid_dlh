using System.ComponentModel.DataAnnotations;

namespace PPID.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi")]
    [EmailAddress(ErrorMessage = "Format email tidak valid")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ingat saya")]
    public bool RememberMe { get; set; }
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password Lama")]
    public string OldPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password minimal 8 karakter")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Baru")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Konfirmasi Password Baru")]
    [Compare("NewPassword", ErrorMessage = "Password tidak cocok")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
