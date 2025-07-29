using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using api.Enums;
using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class User
    {
        public int Id { get; set; }
        public UserRole Role { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email address format!")]
        public string Email { get; set; } = string.Empty;

        public DateTime? LastLogin { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}