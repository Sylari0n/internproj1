using System;
using System.Collections.Generic;
using System.Linq;
using api.Enums;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace api.DTOs.User
{
    public class UserDto
    {
        public int Id { get; set; }
        public UserRole Role { get; set; }
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email address format!")]
        public string Email { get; set; } = string.Empty;
    }
}