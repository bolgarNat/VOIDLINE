using System.ComponentModel.DataAnnotations;

namespace VOIDLINE.Models;

public class EmailModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Must be a valid email address")]
    [Display(Name = "Email")]
    public string fpEmail { get; set; } = "";
}
