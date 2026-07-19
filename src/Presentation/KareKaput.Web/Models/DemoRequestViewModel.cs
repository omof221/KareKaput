using System.ComponentModel.DataAnnotations;

namespace KareKaput.Web.Models;

public class DemoRequestViewModel
{
    [Required(ErrorMessage = "Ad Soyad zorunludur."), MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = default!;

    [Required(ErrorMessage = "Servis adı zorunludur."), MaxLength(150)]
    [Display(Name = "Servis Adı")]
    public string ServiceName { get; set; } = default!;

    [Required(ErrorMessage = "Telefon zorunludur."), MaxLength(20)]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = default!;

    [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), MaxLength(150)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = default!;

    [MaxLength(2000)]
    [Display(Name = "Mesajınız")]
    public string? Message { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "KVKK aydınlatma metnini onaylamanız gerekir.")]
    public bool KvkkApproved { get; set; }

    // Honeypot — botlar doldurur, insanlar görmez.
    public string? Website { get; set; }
}
