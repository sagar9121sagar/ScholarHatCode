using System.ComponentModel.DataAnnotations;

namespace TodoProject.UI.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage ="Email address is not in correct format")]
        [StringLength(256)]
        public string Username { get; set; } = default!;

        [Required(ErrorMessage ="Password is requried")]
        
        public string Password { get; set; } = default!;
    }
}
