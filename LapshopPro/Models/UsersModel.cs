using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LapshopPro.Models
{
    public class UsersModel
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string ReturnURL { get; set; }

    }
}
