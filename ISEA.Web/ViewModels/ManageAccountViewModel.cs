using System.ComponentModel.DataAnnotations;

namespace ISEA.Web.ViewModels;

public class ManageAccountViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "First Name")]
    [StringLength(100)]
    public string? FirstName { get; set; }

    [Display(Name = "Last Name")]
    [StringLength(100)]
    public string? LastName { get; set; }

    [Phone]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }
}
